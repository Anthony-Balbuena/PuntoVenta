#!/usr/bin/env bash
set -euo pipefail

root_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$root_dir"

if [[ ! -f .env ]]; then
  printf 'Falta el archivo local de variables. Copia el contenido de local-config/sqlserver-variables.example y agrega tus secretos locales.\n' >&2
  exit 1
fi

# .env es un archivo local propio, no una entrada versionada.
set -a
# shellcheck disable=SC1091
. ./.env
set +a

if [[ "${ACCEPT_EULA:-}" != "Y" ]]; then
  printf 'Antes de iniciar SQL Server, revisa la EULA y configura ACCEPT_EULA=Y en .env.\n' >&2
  exit 1
fi

# El formato alfanumérico generado evita que la contraseña rompa el literal SQL.
password_re='^Aa1![a-f0-9]{48}$'
if [[ ! "${MSSQL_SA_PASSWORD:-}" =~ $password_re || ! "${PUNTO_DB_PASSWORD:-}" =~ $password_re ]]; then
  printf 'Genera ambas contraseñas con: printf "Aa1!%%s\\n" "$(openssl rand -hex 24)"\n' >&2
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
