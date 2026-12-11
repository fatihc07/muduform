#!/usr/bin/env bash
set -e

# Kullanım: ./release.sh v1.2.0 [isteğe_bağlı_kısa_başlık]
VERSION="$1"
TITLE="${2:-Yeni sürüm}"

if [ -z "$VERSION" ]; then
  echo "Kullanım: ./release.sh <sürüm_numarası> [kısa_başlık]"
  echo "Örnek:    ./release.sh v1.2.0"
  exit 1
fi

# CHANGELOG.md içinden ilgili sürümün notlarını otomatik çek (yoksa son commit özetini kullan)
NOTES=$(awk "/^## \[$VERSION\]/{flag=1; next} /^## \[/{flag=0} flag" CHANGELOG.md)
if [ -z "$NOTES" ]; then
  NOTES=$(git log -1 --pretty=%B 2>/dev/null || echo "$TITLE")
fi

git add .
git commit -m "$VERSION: $TITLE" -m "$NOTES" || true
git tag -a "$VERSION" -m "$TITLE"$'\n\n'"$NOTES"
git push origin main --tags

echo "✓ $VERSION sürümü otomatik sürüm notlarıyla GitHub'a gönderildi ve Release tetiklendi."
