# Drops and recreates all tables, and loads seed data.
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true

Get-Content "$PSScriptRoot/../db/schema.sql", "$PSScriptRoot/../db/seed.sql" -Raw |
    kubectl --context bookrepo -n bookrepo exec -i postgres-0 -- psql -U bookrepo -v ON_ERROR_STOP=1 --single-transaction
