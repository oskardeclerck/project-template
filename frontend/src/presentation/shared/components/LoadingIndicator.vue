<template>
  <p class="loading" role="status">Loading…</p>
</template>

<style scoped>
.loading {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding-block: 1rem;
  color: var(--color-muted);
  font-family: var(--font-label), monospace;
}

.loading::before {
  content: '';
  flex: none;
  inline-size: 1rem;
  aspect-ratio: 1;
  border: 0.1875rem solid var(--color-accent);
  border-inline-end-color: var(--color-border);
  border-radius: 50%;
}

@media (prefers-reduced-motion: no-preference) {
  .loading::before {
    animation: loading-reel 700ms steps(8) infinite;
  }

  @keyframes loading-reel {
    to {
      transform: rotate(1turn);
    }
  }
}
</style>
