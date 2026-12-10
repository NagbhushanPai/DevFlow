// Runtime config (overwritten at deploy time by scripts/inject-runtime-config.mjs).
// Default keeps same-origin behavior: nginx proxies /api and /hubs to the API (Docker Compose/local dev).
window.__DEVFLOW_CONFIG__ = {
  apiBaseUrl: '/api',
};
