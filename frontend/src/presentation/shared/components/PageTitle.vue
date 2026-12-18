<template>
  <h1><slot /></h1>
</template>

<style scoped>
h1 {
  font-family: var(--font-display), sans-serif;
  font-size: var(--page-title-size, clamp(2.5rem, 1.5rem + 4vw, 5.75rem));
  font-weight: 900;
  letter-spacing: -0.035em;
  line-height: 1;
  overflow-wrap: anywhere;
}
</style>
