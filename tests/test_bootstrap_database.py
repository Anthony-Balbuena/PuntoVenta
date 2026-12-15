"""Regression tests for local SQL Server bootstrap input validation."""

import os
import subprocess
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
BOOTSTRAP = ROOT / "scripts" / "bootstrap-database.sh"
TEST_PASSWORD = "Aa1!" + ("0123456789abcdef" * 3)


class BootstrapDatabaseTests(unittest.TestCase):
    def run_bootstrap(
        self, contents: bytes
    ) -> tuple[subprocess.CompletedProcess[bytes], Path, Path]:
        temporary_directory = tempfile.TemporaryDirectory(prefix="puntoventa-bootstrap-")
        self.addCleanup(temporary_directory.cleanup)
        directory = Path(temporary_directory.name)
        config_file = directory / "settings.test"
        shell_command_marker = directory / "shell-command-executed"
        config_file.write_bytes(
            contents.replace(b"__PAYLOAD_MARKER__", os.fsencode(shell_command_marker))
        )

        fake_bin = directory / "bin"
        fake_bin.mkdir()
        docker_called = directory / "docker-called"
        fake_docker = fake_bin / "docker"
        fake_docker.write_text(
            "#!/usr/bin/env bash\n"
            'printf called > "$TEST_DOCKER_MARKER"\n'
            "exit 99\n",
            encoding="utf-8",
        )
        fake_docker.chmod(0o755)

        environment = os.environ.copy()
        environment["PUNTO_DB_ENV_FILE"] = str(config_file)
        environment["TEST_DOCKER_MARKER"] = str(docker_called)
        environment["PATH"] = f"{fake_bin}{os.pathsep}{environment.get('PATH', '')}"
        result = subprocess.run(
            ["bash", str(BOOTSTRAP)],
            cwd=ROOT,
            env=environment,
            capture_output=True,
            check=False,
        )
        return result, docker_called, shell_command_marker

    def base_config(self, accept_eula: str = "N") -> bytes:
        return (
            f"ACCEPT_EULA={accept_eula}\n"
            "MSSQL_PID=Developer\n"
            "SQLSERVER_PORT=14333\n"
            f"MSSQL_SA_PASSWORD={TEST_PASSWORD}\n"
            f"PUNTO_DB_PASSWORD={TEST_PASSWORD}\n"
        ).encode("ascii")

    def assert_rejected_before_docker(
        self,
        result: subprocess.CompletedProcess[bytes],
        docker_called: Path,
        expected_message: bytes,
    ) -> None:
        self.assertEqual(result.returncode, 1)
        self.assertEqual(result.stdout, b"")
        self.assertIn(expected_message, result.stderr)
        self.assertFalse(docker_called.exists())

    def test_unknown_variable_is_reported_and_not_executed(self) -> None:
        config = self.base_config() + b"UNKNOWN_LOCAL=$(touch __PAYLOAD_MARKER__)\n"
        result, docker_called, shell_command_marker = self.run_bootstrap(config)
        self.assert_rejected_before_docker(
            result,
            docker_called,
            b"Variable desconocida en el archivo local: UNKNOWN_LOCAL.",
        )
        self.assertNotIn(b"Traceback", result.stderr)
        self.assertFalse(shell_command_marker.exists())

    def test_malformed_utf8_is_reported_without_traceback(self) -> None:
        result, docker_called, _ = self.run_bootstrap(b"ACCEPT_EULA=N\n\xff\n")
        self.assert_rejected_before_docker(
            result,
            docker_called,
            b"El archivo local de variables debe estar codificado en UTF-8.",
        )
        self.assertNotIn(b"Traceback", result.stderr)

    def test_unaccepted_eula_stops_before_docker(self) -> None:
        result, docker_called, _ = self.run_bootstrap(self.base_config("N"))
        self.assert_rejected_before_docker(
            result,
            docker_called,
            b"Antes de iniciar SQL Server, revisa la EULA y configura ACCEPT_EULA=Y en .env.\n",
        )


if __name__ == "__main__":
    unittest.main()
