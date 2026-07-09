import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import api from '../services/api';
import { TextField, Button, Box, Typography, Paper, MenuItem, Alert, Snackbar } from '@mui/material';
import { toast } from 'react-toastify';

const PatientForm: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [errors, setErrors] = useState<{ [key: string]: string }>({});
  const [formData, setFormData] = useState({
    nom: '',
    prenom: '',
    dateNaissance: '',
    genre: 'Masculin',
    adresse: '',
    telephone: '',
    email: '',
    groupeSanguin: '',
    allergies: ''
  });

  useEffect(() => {
    if (id) {
      fetchPatient();
    }
  }, [id]);

  const fetchPatient = async () => {
    try {
      const response = await api.get(`/patients/${id}`);
      const data = response.data;
      setFormData({
        ...data,
        dateNaissance: data.dateNaissance.split('T')[0]
      });
    } catch (error) {
      toast.error('Erreur lors du chargement du patient');
    }
  };

  const validateForm = () => {
    const newErrors: { [key: string]: string } = {};
    
    if (!formData.nom.trim()) {
      newErrors.nom = 'Le nom est obligatoire';
    }
    if (!formData.prenom.trim()) {
      newErrors.prenom = 'Le prénom est obligatoire';
    }
    if (!formData.telephone.trim()) {
      newErrors.telephone = 'Le téléphone est obligatoire';
    }
    if (!formData.email.trim()) {
      newErrors.email = 'L\'email est obligatoire';
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(formData.email)) {
      newErrors.email = 'Format d\'email invalide. Exemple: nom@domaine.com';
    }
    if (!formData.dateNaissance) {
      newErrors.dateNaissance = 'La date de naissance est obligatoire';
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!validateForm()) {
      toast.error('Veuillez corriger les erreurs dans le formulaire');
      return;
    }

    try {
      if (id) {
        await api.put(`/patients/${id}`, { ...formData, id: parseInt(id) });
        toast.success('✅ Patient modifié avec succès !');
      } else {
        await api.post('/patients', formData);
        toast.success('✅ Patient créé avec succès !');
      }
      navigate('/patients');
    } catch (error: any) {
      const message = error.response?.data?.message || error.response?.data || 'Erreur lors de l\'enregistrement';
      toast.error(`❌ ${message}`);
      
      // Si l'erreur contient des détails de validation
      if (error.response?.data?.errors) {
        const validationErrors = error.response.data.errors;
        const errorMessages: { [key: string]: string } = {};
        Object.keys(validationErrors).forEach(key => {
          errorMessages[key] = validationErrors[key].join(', ');
        });
        setErrors(errorMessages);
      }
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
    // Effacer l'erreur du champ quand l'utilisateur tape
    if (errors[e.target.name]) {
      setErrors({ ...errors, [e.target.name]: '' });
    }
  };

  return (
    <Paper sx={{ p: 4, maxWidth: 600, mx: 'auto' }}>
      <Typography variant="h5" gutterBottom>
        {id ? 'Modifier le patient' : 'Nouveau patient'}
      </Typography>
      
      <form onSubmit={handleSubmit}>
        <TextField
          fullWidth
          label="Nom"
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
          label="Prénom"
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
          label="Date de naissance"
          type="date"
          name="dateNaissance"
          value={formData.dateNaissance}
          onChange={handleChange}
          margin="normal"
          slotProps={{ inputLabel: { shrink: true } }}
          required
          error={!!errors.dateNaissance}
          helperText={errors.dateNaissance}
        />
        
        <TextField
          fullWidth
          select
          label="Genre"
          name="genre"
          value={formData.genre}
          onChange={handleChange}
          margin="normal"
        >
          <MenuItem value="Masculin">Masculin</MenuItem>
          <MenuItem value="Féminin">Féminin</MenuItem>
        </TextField>
        
        <TextField
          fullWidth
          label="Adresse"
          name="adresse"
          value={formData.adresse}
          onChange={handleChange}
          margin="normal"
        />
        
        <TextField
          fullWidth
          label="Téléphone"
          name="telephone"
          value={formData.telephone}
          onChange={handleChange}
          margin="normal"
          required
          error={!!errors.telephone}
          helperText={errors.telephone}
        />
        
        <TextField
          fullWidth
          label="Email"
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
          label="Groupe sanguin"
          name="groupeSanguin"
          value={formData.groupeSanguin}
          onChange={handleChange}
          margin="normal"
        />
        
        <TextField
          fullWidth
          label="Allergies"
          name="allergies"
          value={formData.allergies}
          onChange={handleChange}
          margin="normal"
          multiline
          rows={2}
        />
        
        <Box sx={{ mt: 3, display: 'flex', gap: 2 }}>
          <Button type="submit" variant="contained" color="primary">
            {id ? 'Modifier' : 'Créer'}
          </Button>
          <Button variant="outlined" onClick={() => navigate('/patients')}>
            Annuler
          </Button>
        </Box>
      </form>
    </Paper>
  );
};

export default PatientForm;
