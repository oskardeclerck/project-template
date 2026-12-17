# Frontend

The Vue web application is the part of Movie App that visitors use in the browser. It sends requests to the backend API rather than connecting directly to the database.

## Quick start

1. Install Node.js 24.12 or later in the Node 24 series to match CI (npm is included). Start the [backend](../backend/README.md#quick-start) and check that `http://localhost:5024/api/movies` returns the catalog.
2. Open a second terminal from the repository root and install the frontend dependencies from the lockfile. Using `npm ci` installs the recorded dependency versions, so developers and CI start from the same dependency tree:

   ```sh
   cd frontend
   npm ci
   ```

3. In that same terminal, start the development server and open `http://localhost:5173/movies`:

   ```sh
   npm run dev
   ```

## Configuration

| Setting | Value |
| --- | --- |
| `VITE_API_BASE_URL` | `http://localhost:5024/api` in [development](.env.development) and `/api` in the [production build](.env.production). |
| Node.js | [package.json](package.json) accepts Node.js 22.18 or later in the Node 22 series, or Node.js 24.12 and later versions. GitHub Actions uses Node.js 24. |

Vite exposes the API URL in code delivered to the browser. It is not secret; never put passwords or tokens in `VITE_` variables. [Vite environment variables and modes](https://vite.dev/guide/env-and-mode).

## Checks

From `frontend/`, run the same code checks as [Frontend Check](../.github/workflows/frontend-check.yml):

```sh
npm ci
npm run lint
npm run build
```

Linting checks the source code. The build checks TypeScript types to catch invalid assumptions about data before runtime and then generates the deployable files in `dist/`.

## Troubleshooting

- **The movie list shows a load error.** Open `http://localhost:5024/api/movies` directly. Once the API responds, choose **Try loading movies again**.
- **The browser reports a CORS error.** Check the URL printed by Vite. If it moved to a different port, free port 5173 or configure the development API to allow the new origin.
- **The build reports a missing API URL.** Run the command from `frontend/` and check that the environment file for the selected Vite mode defines `VITE_API_BASE_URL`.
