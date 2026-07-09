import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import api from '../services/api';
import { TextField, Button, Box, Typography, Paper, MenuItem } from '@mui/material';
import { toast } from 'react-toastify';

const PatientForm: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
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
    // eslint-disable-next-line react-hooks/exhaustive-deps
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

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (id) {
        await api.put(`/patients/${id}`, { ...formData, id: parseInt(id) });
        toast.success('Patient modifié');
      } else {
        await api.post('/patients', formData);
        toast.success('Patient créé');
      }
      navigate('/patients');
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Erreur lors de l\'enregistrement');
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
          value={formData.nom}
          onChange={(e) => setFormData({ ...formData, nom: e.target.value })}
          margin="normal"
          required
        />
        <TextField
          fullWidth
          label="Prénom"
          value={formData.prenom}
          onChange={(e) => setFormData({ ...formData, prenom: e.target.value })}
          margin="normal"
          required
        />
        <TextField
          fullWidth
          label="Date de naissance"
          type="date"
          value={formData.dateNaissance}
          onChange={(e) => setFormData({ ...formData, dateNaissance: e.target.value })}
          margin="normal"
          slotProps={{ inputLabel: { shrink: true } }}
          required
        />
        <TextField
          fullWidth
          select
          label="Genre"
          value={formData.genre}
          onChange={(e) => setFormData({ ...formData, genre: e.target.value })}
          margin="normal"
        >
          <MenuItem value="Masculin">Masculin</MenuItem>
          <MenuItem value="Féminin">Féminin</MenuItem>
        </TextField>
        <TextField
          fullWidth
          label="Adresse"
          value={formData.adresse}
          onChange={(e) => setFormData({ ...formData, adresse: e.target.value })}
          margin="normal"
        />
        <TextField
          fullWidth
          label="Téléphone"
          value={formData.telephone}
          onChange={(e) => setFormData({ ...formData, telephone: e.target.value })}
          margin="normal"
          required
        />
        <TextField
          fullWidth
          label="Email"
          type="email"
          value={formData.email}
          onChange={(e) => setFormData({ ...formData, email: e.target.value })}
          margin="normal"
        />
        <TextField
          fullWidth
          label="Groupe sanguin"
          value={formData.groupeSanguin}
          onChange={(e) => setFormData({ ...formData, groupeSanguin: e.target.value })}
          margin="normal"
        />
        <TextField
          fullWidth
          label="Allergies"
          value={formData.allergies}
          onChange={(e) => setFormData({ ...formData, allergies: e.target.value })}
          margin="normal"
          multiline
          rows={2}
        />
        <Box sx={{ mt: 3, display: 'flex', gap: 2 }}>
          <Button type="submit" variant="contained">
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
