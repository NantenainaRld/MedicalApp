import axios from 'axios';

const API_BASE_URL = 'http://localhost:5000/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Intercepteur pour gérer les erreurs
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response) {
      // Erreur de réponse du serveur
      console.error('Erreur API:', error.response.data);
      if (error.response.status === 401) {
        // Rediriger vers la page de connexion
        window.location.href = '/login';
      }
    } else if (error.request) {
      // Erreur de réseau
      console.error('Erreur réseau:', error.request);
    } else {
      // Erreur de configuration
      console.error('Erreur:', error.message);
    }
    return Promise.reject(error);
  }
);

export default api;