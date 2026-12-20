<template>
  <p class="loading panel" role="status">Loading…</p>
</template>

<style scoped>
.loading {
  display: flex;
  align-items: center;
  gap: 0.85rem;
  min-block-size: 6rem;
  padding: var(--panel-inset);
  color: var(--ink-secondary);
  font-weight: 650;
}

.loading::before {
  flex: none;
  inline-size: 1.1rem;
  aspect-ratio: 1;
  border: 0.14rem solid var(--line);
  border-inline-start-color: var(--accent);
  border-radius: 50%;
  content: '';
}

@media (prefers-reduced-motion: no-preference) {
  .loading::before {
    animation: circulate 850ms linear infinite;
  }
}

@keyframes circulate {
  to {
    transform: rotate(1turn);
  }
}
</style>
