#!/usr/bin/env bash
set -e
echo "AkademiTakip baslatiliyor: http://localhost:5050"
(sleep 2 && (xdg-open http://localhost:5050 2>/dev/null || open http://localhost:5050 2>/dev/null || true)) &
dotnet run --urls http://localhost:5050
