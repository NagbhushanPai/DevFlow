// Stamps API_BASE_URL into the built assets/runtime-config.js (Vercel production).
// No-op locally/CI when the env var is unset, keeping the same-origin /api default.
// Usage: API_BASE_URL=https://devflow-api.onrender.com npm run build
//        (run via `npm run build:vercel`, or as Vercel's build command wrapper)
import { readFileSync, writeFileSync, existsSync } from 'node:fs';
import { join, dirname } from 'node:path';
import { fileURLToPath } from 'node:url';

const apiBaseUrl = (process.env.API_BASE_URL ?? '').trim().replace(/\/+$/, '');

if (!apiBaseUrl) {
  console.log('inject-runtime-config: API_BASE_URL unset, keeping same-origin /api default.');
  process.exit(0);
}

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const candidates = [
  join(root, 'dist/devflow/browser/assets/runtime-config.js'),
  join(root, 'dist/devflow/assets/runtime-config.js'),
];
const target = candidates.find(existsSync);

if (!target) {
  console.error(`inject-runtime-config: runtime-config.js not found in: ${candidates.join(', ')}`);
  process.exit(1);
}

const content = `// Generated at build time by scripts/inject-runtime-config.mjs — do not edit by hand.
window.__DEVFLOW_CONFIG__ = {
  apiBaseUrl: '${apiBaseUrl.replace(/'/g, "\\'")}',
};
`;
writeFileSync(target, content);
console.log(`inject-runtime-config: apiBaseUrl=${apiBaseUrl} -> ${target}`);
