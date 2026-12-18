<script setup lang="ts">
const props = defineProps<{
  id: string
  label: string
  errors?: readonly string[]
}>()
</script>

<template>
  <div class="form-field">
    <label :for="props.id">{{ label }}</label>
    <slot
      :input-attributes="{
        id: props.id,
        'aria-invalid': errors?.length ? true : undefined,
        'aria-describedby': errors?.length ? `${props.id}-errors` : undefined,
      }"
    />
    <ul v-if="errors?.length" :id="`${props.id}-errors`">
      <li v-for="(error, index) in errors" :key="index">
        {{ error }}
      </li>
    </ul>
  </div>
</template>

<style scoped>
.form-field {
  display: grid;
  gap: 0.4rem;
  min-inline-size: 0;
}

label {
  color: var(--color-text);
  font-family: var(--font-label), monospace;
  font-size: 0.875rem;
  font-weight: 700;
}

ul {
  padding-inline-start: 1.15rem;
  color: var(--color-danger);
  font-size: 0.875rem;
}
</style>
