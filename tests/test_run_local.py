#!/usr/bin/env python3
"""Behavior tests for the local development launcher; no Docker or DB required."""

import os
import re
import shutil
import subprocess
import tempfile
import unittest
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]
SCRIPT = ROOT / "scripts" / "run-local.sh"
MSYS_DRIVE_PATH = re.compile(r"^/([a-zA-Z])(/.*)?$")


def _resolve_launcher_command():
    if os.name != "nt":
        return [str(SCRIPT)]

    candidates = []
    git_executable = shutil.which("git")
    if git_executable:
        git_path = Path(git_executable).resolve()
        candidates.extend(
            [
                git_path.parent.parent / "bin" / "bash.exe",
                git_path.parent / "bash.exe",
            ]
        )

    candidates.append(Path(r"C:\Program Files\Git\bin\bash.exe"))
    for candidate in candidates:
        if candidate.is_file():
            return [str(candidate), str(SCRIPT)]

    bash_executable = shutil.which("bash")
    if bash_executable:
        return [bash_executable, str(SCRIPT)]

    raise unittest.SkipTest("Bash is required to run launcher behavior tests on Windows.")


def _normalize_logged_path(raw_path):
    if os.name == "nt":
        match = MSYS_DRIVE_PATH.match(raw_path)
        if match:
            drive = match.group(1).upper()
            rest = (match.group(2) or "/").replace("/", "\\")
            raw_path = f"{drive}:{rest}"
    return str(Path(raw_path).resolve())


class RunLocalTests(unittest.TestCase):
    def setUp(self):
        self.temp_dir = tempfile.TemporaryDirectory()
        temp_path = Path(self.temp_dir.name)
        self.fake_bin = temp_path / "bin"
        self.fake_bin.mkdir()
        self.invocation_log = temp_path / "invocations.log"
        self.other_working_directory = temp_path / "elsewhere"
        self.other_working_directory.mkdir()
        self._write_fake_command("docker", "DOCKER_EXIT_CODE")
        self._write_fake_command("dotnet", "DOTNET_EXIT_CODE")

    def tearDown(self):
        self.temp_dir.cleanup()

    def _write_fake_command(self, command, exit_code_variable):
        path = self.fake_bin / command
        path.write_text(
            "#!/usr/bin/env bash\n"
            f"printf '{command}|%s|%s\\n' \"$*\" \"$PWD\" >> \"$RUN_LOCAL_LOG\"\n"
            f"exit \"${{{exit_code_variable}:-0}}\"\n",
            encoding="utf-8",
            newline="\n",
        )
        path.chmod(0o755)

    def _run_launcher(self, **overrides):
        self.assertTrue(SCRIPT.is_file(), "launcher script must exist")
        if os.name != "nt":
            self.assertTrue(os.access(SCRIPT, os.X_OK), "launcher script must be executable")

        environment = os.environ.copy()
        environment["PATH"] = f"{self.fake_bin}{os.pathsep}{environment['PATH']}"
        environment["RUN_LOCAL_LOG"] = str(self.invocation_log)
        environment.update(overrides)
        return subprocess.run(
            _resolve_launcher_command(),
            cwd=self.other_working_directory,
            env=environment,
            text=True,
            capture_output=True,
            timeout=10,
            check=False,
        )

    def _logged_invocations(self):
        if not self.invocation_log.exists():
            return []
        invocations = []
        for line in self.invocation_log.read_text(encoding="utf-8").splitlines():
            command, args, working_dir = line.split("|", 2)
            invocations.append(f"{command}|{args}|{_normalize_logged_path(working_dir)}")
        return invocations

    def test_starts_healthy_sql_then_launches_web_from_repository_root(self):
        result = self._run_launcher()

        self.assertEqual(0, result.returncode)
        self.assertEqual("", result.stdout)
        self.assertEqual("", result.stderr)
        self.assertEqual(
            [
                f"docker|compose up -d --wait sqlserver|{ROOT}",
                f"dotnet|run --project PuntoVenta.Web --launch-profile http|{ROOT}",
            ],
            self._logged_invocations(),
        )

    def test_stops_before_web_if_sql_start_fails(self):
        result = self._run_launcher(DOCKER_EXIT_CODE="42")

        self.assertEqual(42, result.returncode)
        self.assertEqual("", result.stdout)
        self.assertEqual("", result.stderr)
        self.assertEqual(
            [f"docker|compose up -d --wait sqlserver|{ROOT}"],
            self._logged_invocations(),
        )

    def test_propagates_web_exit_code(self):
        result = self._run_launcher(DOTNET_EXIT_CODE="23")

        self.assertEqual(23, result.returncode)
        self.assertEqual("", result.stdout)
        self.assertEqual("", result.stderr)
        self.assertEqual(
            [
                f"docker|compose up -d --wait sqlserver|{ROOT}",
                f"dotnet|run --project PuntoVenta.Web --launch-profile http|{ROOT}",
            ],
            self._logged_invocations(),
        )


if __name__ == "__main__":
    unittest.main()
