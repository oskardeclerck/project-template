import { createRouter, createWebHistory } from 'vue-router'
import { routeNames } from '@/router/routeNames'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      redirect: { name: routeNames.movies },
    },
    {
      path: '/movies',
      name: routeNames.movies,
      component: () => import('@/presentation/features/movies/views/MoviesView.vue'),
    },
    {
      path: '/movies/create',
      name: routeNames.createMovie,
      component: () => import('@/presentation/features/movies/views/CreateMovieView.vue'),
    },
    {
      path: '/movies/:id/update',
      name: routeNames.updateMovie,
      component: () => import('@/presentation/features/movies/views/UpdateMovieView.vue'),
      props: true,
    },
    {
      path: '/movies/:id',
      name: routeNames.movieDetails,
      component: () => import('@/presentation/features/movies/views/MovieDetailsView.vue'),
      props: true,
    },
    {
      path: '/:pathMatch(.*)*',
      name: routeNames.notFound,
      component: () => import('@/presentation/website/views/NotFoundView.vue'),
    },
  ],
})

export default router
