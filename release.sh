#!/usr/bin/env bash
set -e

# Kullanım: ./release.sh v1.2.0 "Sürüm açıklaması"
VERSION="$1"
MESSAGE="$2"

if [ -z "$VERSION" ] || [ -z "$MESSAGE" ]; then
  echo "Kullanım: ./release.sh <sürüm_numarası> \"<sürüm_notu>\""
  echo "Örnek:    ./release.sh v1.2.0 \"Yeni arama filtresi eklendi\""
  exit 1
fi

git add .
git commit -m "$VERSION: $MESSAGE"
git tag -a "$VERSION" -m "$MESSAGE"
git push origin main --tags

echo "✓ $VERSION sürümü GitHub'a gönderildi ve Release tetiklendi."
