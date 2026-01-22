#!/bin/bash
set -e

psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<-EOSQL
    CREATE DATABASE identitydb;
    CREATE DATABASE propertydb;
    CREATE DATABASE telemetrydb;
    CREATE DATABASE analysisdb;
EOSQL

echo "Multiple databases created successfully!"
