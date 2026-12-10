#!/bin/sh
# Substitutes ${API_UPSTREAM} in the nginx config when deployed outside Docker Compose
# (e.g. Azure Container Apps, where the API is reached at its ingress FQDN).
# Local Compose leaves API_UPSTREAM unset, so nginx.conf defaults to http://api:8080.
set -eu

CONF=/etc/nginx/conf.d/default.conf

if [ -n "${API_UPSTREAM:-}" ]; then
  # Escape & and | for sed; value is a URL like https://devflowfree-api.<region>.azurecontainerapps.io
  ESCAPED=$(printf '%s' "$API_UPSTREAM" | sed 's/[&|]/\\&/g')
  sed -i "s|proxy_pass http://api:8080;|proxy_pass ${ESCAPED};|g" "$CONF"
  echo "nginx: API_UPSTREAM=$API_UPSTREAM"
else
  echo "nginx: API_UPSTREAM unset, using default http://api:8080"
fi
