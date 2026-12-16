# Frontend

## Quick start

1. Install Node.js 24.12 or later in the Node 24 series to match CI. Start the [backend](../backend/README.md#quick-start) and check that `http://localhost:5024/api/movies` returns the catalog.
2. Run `npm ci` in the `frontend/` directory.
3. In the same directory, run `npm run dev` and open `http://localhost:5173/movies`.

## Configuration

| Setting | Value |
| --- | --- |
| `VITE_API_BASE_URL` | `http://localhost:5024/api` in [development](.env.development) and `/api` in the [production build](.env.production). |
| Node.js | [package.json](package.json) accepts Node.js 22.18 or later in the Node 22 series, or Node.js 24.12 and later. GitHub Actions uses Node.js 24. |

Vite exposes the API URL in the browser bundle. [Vite environment variables and modes](https://vite.dev/guide/env-and-mode).

## Checks

Run `npm run lint` and `npm run build` from `frontend/`. The build runs Vue type checking before Vite generates `dist/`.

## Troubleshooting

- **The movie list shows a load error.** Open `http://localhost:5024/api/movies` directly. Once the API responds, choose **Try loading movies again**.
- **The browser reports a CORS error.** Check the URL printed by Vite. If it moved to a different port, free port 5173 or configure the development API to allow the new origin.
- **The build reports a missing API URL.** Run the command from `frontend/` and check that the environment file for the selected Vite mode defines `VITE_API_BASE_URL`.
