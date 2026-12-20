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
  align-content: start;
  gap: 0.45rem;
  min-inline-size: 0;
}

label {
  color: var(--ink);
  font-weight: 700;
}

ul {
  padding-inline-start: 1.25rem;
  color: var(--danger);
  font-size: 0.875rem;
}
</style>
