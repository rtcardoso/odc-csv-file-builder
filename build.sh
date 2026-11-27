#!/usr/bin/env bash
# Gera o zip da External Library (dll + deps.json na raiz do zip).
set -euo pipefail
cd "$(dirname "$0")"
rm -rf out CsvFileBuilder.zip
dotnet publish -c Release -o out
(cd out && zip -r ../CsvFileBuilder.zip . -x "*.pdb")
echo; echo "Criado: $(pwd)/CsvFileBuilder.zip"
unzip -l CsvFileBuilder.zip | grep -E "CsvFileBuilder\.(dll|deps\.json)"
