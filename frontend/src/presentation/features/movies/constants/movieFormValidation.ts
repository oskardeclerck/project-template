export const movieFormValidation = {
  maxTitleLength: 200,
  maxDescriptionLength: 1000,
  maxGenreLength: 50,
  minDuration: 1,
  maxDuration: 600,
  durationStep: 1,
  minReleaseDate: '0001-01-01',
  maxReleaseDate: '9999-12-31',
} as const
