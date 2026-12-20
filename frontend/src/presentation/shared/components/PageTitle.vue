<template>
  <h1><slot /></h1>
</template>

<style scoped>
h1 {
  font-family: var(--type-display), system-ui, sans-serif;
  font-size: var(--title-size, clamp(2.5rem, 2rem + 3vw, 5.25rem));
  font-weight: 750;
  letter-spacing: -0.065em;
  line-height: 0.99;
}
</style>
