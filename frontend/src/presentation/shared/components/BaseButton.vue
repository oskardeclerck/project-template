<script setup lang="ts">
defineProps<
  {
    type: 'button' | 'submit'
  } & (
    | {
        disabled: true
        disabledLabel: string
      }
    | {
        disabled?: false
        disabledLabel?: string
      }
  )
>()

const emit = defineEmits<{ click: [event: MouseEvent] }>()
</script>

<template>
  <button class="button" :type="type" :disabled="disabled" @click="emit('click', $event)">
    <template v-if="disabled">{{ disabledLabel }}</template>
    <slot v-else />
  </button>
</template>
