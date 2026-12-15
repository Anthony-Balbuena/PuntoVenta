#!/usr/bin/env bash
set -euo pipefail

root_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$root_dir"
env_file="${PUNTO_DB_ENV_FILE:-$root_dir/.env}"

if [[ ! -f "$env_file" ]]; then
  printf 'Falta el archivo local de variables. Copia el contenido de local-config/sqlserver-variables.example y agrega tus secretos locales.\n' >&2
  exit 1
fi

# Parse only recognized KEY=VALUE entries; never execute the contents of the local env file.
mapfile -t config_values < <(python3 - "$env_file" <<'PY'
import pathlib
import sys

allowed = {"ACCEPT_EULA", "MSSQL_PID", "SQLSERVER_PORT", "MSSQL_SA_PASSWORD", "PUNTO_DB_PASSWORD"}
required = ("ACCEPT_EULA", "MSSQL_SA_PASSWORD", "PUNTO_DB_PASSWORD")
try:
    lines = pathlib.Path(sys.argv[1]).read_text(encoding="utf-8").splitlines()
except UnicodeDecodeError:
    raise SystemExit("El archivo local de variables debe estar codificado en UTF-8.") from None

values = {}
for number, raw_line in enumerate(lines, 1):
    line = raw_line.strip()
    if not line or line.startswith("#"):
        continue
    if "=" not in line:
        raise SystemExit(f"Entrada inválida en el archivo local, línea {number}.")
    key, value = line.split("=", 1)
    key, value = key.strip(), value.strip()
    if key not in allowed:
        raise SystemExit(f"Variable desconocida en el archivo local: {key}.")
    if key in values:
        raise SystemExit(f"Variable duplicada en el archivo local: {key}.")
    if value.startswith(('"', "'")):
        if len(value) < 2 or value[-1] != value[0]:
            raise SystemExit(f"Valor entre comillas sin cerrar en línea {number}.")
        value = value[1:-1]
    values[key] = value

missing = [key for key in required if not values.get(key)]
if missing:
    raise SystemExit("Faltan variables requeridas: " + ", ".join(missing))
for key in required:
    print(values[key])
PY
)
if [[ "${#config_values[@]}" -ne 3 ]]; then
  printf 'No se pudieron leer las tres variables requeridas.\n' >&2
  exit 1
fi
ACCEPT_EULA="${config_values[0]}"
MSSQL_SA_PASSWORD="${config_values[1]}"
PUNTO_DB_PASSWORD="${config_values[2]}"

if [[ "$ACCEPT_EULA" != "Y" ]]; then
  printf 'Antes de iniciar SQL Server, revisa la EULA y configura ACCEPT_EULA=Y en el archivo local.\n' >&2
  exit 1
fi

# El prefijo satisface las clases de complejidad; el sufijo aleatorio evita caracteres que rompan el literal SQL.
password_re='^Aa1![a-f0-9]{48}$'
if [[ ! "$MSSQL_SA_PASSWORD" =~ $password_re || ! "$PUNTO_DB_PASSWORD" =~ $password_re ]]; then
  printf 'Cada contraseña debe ser Aa1! seguido de 48 caracteres hexadecimales de openssl rand -hex 24.\n' >&2
  exit 1
fi

sql_file="$(mktemp)"
trap 'rm -f "$sql_file"' EXIT
chmod 600 "$sql_file"
PUNTO_DB_PASSWORD="$PUNTO_DB_PASSWORD" python3 - docker/sql/bootstrap.sql.template "$sql_file" <<'PY'
import os
import pathlib
import re
import sys

source = pathlib.Path(sys.argv[1]).read_text(encoding="utf-8")
target = pathlib.Path(sys.argv[2])
password = os.environ["PUNTO_DB_PASSWORD"]
if not re.fullmatch(r"Aa1![a-f0-9]{48}", password):
    raise SystemExit("La contraseña local no tiene el formato esperado.")
if source.count("__APP_PASSWORD__") != 2:
    raise SystemExit("La plantilla SQL no tiene exactamente los dos marcadores esperados.")
target.write_text(source.replace("__APP_PASSWORD__", password), encoding="utf-8")
PY

# SQLCMDPASSWORD evita incluir la contraseña administrativa en los argumentos del proceso.
SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" docker compose exec -T -e SQLCMDPASSWORD sqlserver \
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -i /dev/stdin < "$sql_file"
printf 'Base PuntoVentaDb y usuario local puntoventa_app preparados.\n'
