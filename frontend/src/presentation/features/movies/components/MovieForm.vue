<script setup lang="ts">
import type { MovieFormValues } from '@/presentation/features/movies/models/MovieFormValues'
import { movieFormValidation } from '@/presentation/features/movies/constants/movieFormValidation'
import BaseButton from '@/presentation/shared/components/BaseButton.vue'
import FormField from '@/presentation/shared/components/FormField.vue'

const movieFormValues = defineModel<MovieFormValues>({ required: true })

defineProps<{
  fieldErrors?: Readonly<Record<string, readonly string[]>>
  isSubmitting: boolean
  submitLabel: string
  isSubmittingLabel: string
}>()

const emit = defineEmits<{ submit: [] }>()
</script>

<template>
  <form class="movie-form panel" @submit.prevent="emit('submit')">
    <FormField
      class="wide-field"
      id="title"
      label="Title"
      :errors="fieldErrors?.title"
      v-slot="{ inputAttributes }"
    >
      <input
        v-bind="inputAttributes"
        v-model="movieFormValues.title"
        name="title"
        :disabled="isSubmitting"
        type="text"
        :maxlength="movieFormValidation.maxTitleLength"
        required
      />
    </FormField>

    <FormField
      class="wide-field"
      id="description"
      label="Description"
      :errors="fieldErrors?.description"
      v-slot="{ inputAttributes }"
    >
      <textarea
        v-bind="inputAttributes"
        v-model="movieFormValues.description"
        name="description"
        :disabled="isSubmitting"
        :maxlength="movieFormValidation.maxDescriptionLength"
        required
      ></textarea>
    </FormField>

    <FormField id="genre" label="Genre" :errors="fieldErrors?.genre" v-slot="{ inputAttributes }">
      <input
        v-bind="inputAttributes"
        v-model="movieFormValues.genre"
        name="genre"
        :disabled="isSubmitting"
        type="text"
        :maxlength="movieFormValidation.maxGenreLength"
        required
      />
    </FormField>

    <FormField
      id="duration"
      label="Duration (minutes)"
      :errors="fieldErrors?.duration"
      v-slot="{ inputAttributes }"
    >
      <input
        v-bind="inputAttributes"
        v-model.number="movieFormValues.duration"
        name="duration"
        :disabled="isSubmitting"
        type="number"
        :min="movieFormValidation.minDuration"
        :max="movieFormValidation.maxDuration"
        :step="movieFormValidation.durationStep"
        required
      />
    </FormField>

    <FormField
      id="release-date"
      label="Release date"
      :errors="fieldErrors?.releaseDate"
      v-slot="{ inputAttributes }"
    >
      <input
        v-bind="inputAttributes"
        v-model="movieFormValues.releaseDate"
        name="releaseDate"
        :disabled="isSubmitting"
        type="date"
        :min="movieFormValidation.minReleaseDate"
        :max="movieFormValidation.maxReleaseDate"
        required
      />
    </FormField>

    <BaseButton
      class="movie-form-submit"
      type="submit"
      :disabled="isSubmitting"
      :disabled-label="isSubmittingLabel"
    >
      {{ submitLabel }}
    </BaseButton>
  </form>
</template>

<style scoped>
.movie-form {
  display: grid;
  gap: clamp(1rem, 2vw, 1.5rem);
  padding: var(--panel-inset);
}

input,
textarea {
  inline-size: 100%;
}

textarea {
  min-block-size: 8rem;
  resize: vertical;
}

.movie-form-submit {
  justify-self: start;
  margin-block-start: 0.5rem;
}

@media (min-width: 45rem) {
  .movie-form {
    grid-template-columns: repeat(3, minmax(0, 1fr));
  }

  .wide-field,
  .movie-form-submit {
    grid-column: 1 / -1;
  }
}
</style>
