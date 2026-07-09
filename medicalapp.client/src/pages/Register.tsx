import React, { useState } from 'react';
import { useAuth } from '../context/AuthContext';
import { TextField, Button, Box, Typography, Alert, Paper, MenuItem } from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { toast } from 'react-toastify';

const Register: React.FC = () => {
  const [formData, setFormData] = useState({
    email: '',
    password: '',
    nom: '',
    prenom: '',
    role: 'Patient'
  });
  const [errors, setErrors] = useState<{ [key: string]: string }>({});
  const [loading, setLoading] = useState(false);
  const { register } = useAuth();
  const navigate = useNavigate();

  const validateForm = () => {
    const newErrors: { [key: string]: string } = {};
    
    if (!formData.email.trim()) {
      newErrors.email = 'L\'email est obligatoire';
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(formData.email)) {
      newErrors.email = 'Format d\'email invalide';
    }
    
    if (!formData.password.trim()) {
      newErrors.password = 'Le mot de passe est obligatoire';
    } else if (formData.password.length < 6) {
      newErrors.password = 'Le mot de passe doit contenir au moins 6 caractères';
    }
    
    if (!formData.nom.trim()) {
      newErrors.nom = 'Le nom est obligatoire';
    }
    
    if (!formData.prenom.trim()) {
      newErrors.prenom = 'Le prénom est obligatoire';
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!validateForm()) {
      toast.error('❌ Veuillez corriger les erreurs dans le formulaire');
      return;
    }

    setLoading(true);
    try {
      await register(formData);
      toast.success('✅ Inscription réussie ! Redirection vers la page de connexion...');
      setTimeout(() => navigate('/login'), 2000);
    } catch (err: any) {
      console.error('Erreur d\'inscription:', err);
      
      // Gérer les erreurs de validation du backend
      if (err.response?.data?.errors) {
        const validationErrors = err.response.data.errors;
        const errorMessages: { [key: string]: string } = {};
        Object.keys(validationErrors).forEach(key => {
          errorMessages[key.toLowerCase()] = validationErrors[key].join(', ');
        });
        setErrors(errorMessages);
        toast.error('❌ Veuillez corriger les erreurs dans le formulaire');
      } else if (err.response?.data?.message) {
        toast.error(`❌ ${err.response.data.message}`);
      } else {
        toast.error('❌ Erreur lors de l\'inscription');
      }
    } finally {
      setLoading(false);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
    if (errors[e.target.name]) {
      setErrors({ ...errors, [e.target.name]: '' });
    }
  };

  return (
    <Box sx={{ display: 'flex', justifyContent: 'center', mt: 4 }}>
      <Paper sx={{ p: 4, maxWidth: 500, width: '100%' }}>
        <Typography variant="h5" gutterBottom align="center">
          Inscription
        </Typography>
        
        <form onSubmit={handleSubmit}>
          <TextField
            fullWidth
            label="Email *"
            name="email"
            type="email"
            value={formData.email}
            onChange={handleChange}
            margin="normal"
            required
            error={!!errors.email}
            helperText={errors.email}
          />
          
          <TextField
            fullWidth
            label="Mot de passe * (6 caractères minimum)"
            name="password"
            type="password"
            value={formData.password}
            onChange={handleChange}
            margin="normal"
            required
            error={!!errors.password}
            helperText={errors.password}
          />
          
          <TextField
            fullWidth
            label="Nom *"
            name="nom"
            value={formData.nom}
            onChange={handleChange}
            margin="normal"
            required
            error={!!errors.nom}
            helperText={errors.nom}
          />
          
          <TextField
            fullWidth
            label="Prénom *"
            name="prenom"
            value={formData.prenom}
            onChange={handleChange}
            margin="normal"
            required
            error={!!errors.prenom}
            helperText={errors.prenom}
          />
          
          <TextField
            fullWidth
            select
            label="Rôle"
            name="role"
            value={formData.role}
            onChange={handleChange}
            margin="normal"
            required
          >
            <MenuItem value="Admin">Admin</MenuItem>
            <MenuItem value="Medecin">Médecin</MenuItem>
            <MenuItem value="Patient">Patient</MenuItem>
          </TextField>
          
          <Button 
            type="submit" 
            fullWidth 
            variant="contained" 
            sx={{ mt: 3 }}
            disabled={loading}
          >
            {loading ? 'Inscription en cours...' : 'S\'inscrire'}
          </Button>
        </form>
        
        <Typography variant="body2" sx={{ mt: 2, textAlign: 'center' }}>
          Déjà un compte ? <a href="/login">Se connecter</a>
        </Typography>
        
        <Typography variant="caption" sx={{ mt: 2, display: 'block', textAlign: 'center', color: 'text.secondary' }}>
          * Champs obligatoires
        </Typography>
      </Paper>
    </Box>
  );
};

export default Register;
