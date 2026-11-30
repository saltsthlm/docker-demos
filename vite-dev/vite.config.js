import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [react()],
  server: {
    // Some setups (for example Windows) don't send file change events into
    // containers. Polling makes hot reload work everywhere.
    watch: { usePolling: true },
  },
});
