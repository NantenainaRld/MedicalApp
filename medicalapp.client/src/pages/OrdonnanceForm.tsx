import React, { useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import api from '../services/api';
import { TextField, Button, Box, Typography, Paper, MenuItem, Grid } from '@mui/material';
import { toast } from 'react-toastify';

interface Patient {
  id: number;
  nom: string;
  prenom: string;
}

interface Medecin {
  id: number;
  nom: string;
  prenom: string;
  specialite: string;
}

const OrdonnanceForm: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [patients, setPatients] = useState<Patient[]>([]);
  const [medecins, setMedecins] = useState<Medecin[]>([]);
  const [formData, setFormData] = useState({
    patientId: '',
    medecinId: '',
    medicaments: '',
    posologie: '',
    duree: '',
    instructions: ''
  });

  useEffect(() => {
    fetchPatients();
    fetchMedecins();
    if (id) {
      fetchOrdonnance();
    }
  }, [id]);

  const fetchPatients = async () => {
    try {
      const response = await api.get('/patients');
      setPatients(response.data);
    } catch (error) {
      toast.error('Erreur lors du chargement des patients');
    }
  };

  const fetchMedecins = async () => {
    try {
      const response = await api.get('/medecins');
      setMedecins(response.data);
    } catch (error) {
      toast.error('Erreur lors du chargement des médecins');
    }
  };

  const fetchOrdonnance = async () => {
    try {
      const response = await api.get(`/ordonnances/${id}`);
      const data = response.data;
      setFormData({
        patientId: data.patientId,
        medecinId: data.medecinId,
        medicaments: data.medicaments,
        posologie: data.posologie,
        duree: data.duree,
        instructions: data.instructions || ''
      });
    } catch (error) {
      toast.error('Erreur lors du chargement de l\'ordonnance');
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (id) {
        await api.put(`/ordonnances/${id}`, { ...formData, id: parseInt(id) });
        toast.success('Ordonnance modifiée');
      } else {
        await api.post('/ordonnances', formData);
        toast.success('Ordonnance créée');
      }
      navigate('/ordonnances');
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Erreur lors de l\'enregistrement');
    }
  };

  return (
    <Paper sx={{ p: 4, maxWidth: 800, mx: 'auto' }}>
      <Typography variant="h5" gutterBottom>
        {id ? 'Modifier l\'ordonnance' : 'Nouvelle ordonnance'}
      </Typography>
      <form onSubmit={handleSubmit}>
        <Grid container spacing={2}>
          <Grid item xs={12} sm={6}>
            <TextField
              fullWidth
              select
              label="Patient"
              value={formData.patientId}
              onChange={(e) => setFormData({ ...formData, patientId: e.target.value })}
              margin="normal"
              required
            >
              {patients.map((p) => (
                <MenuItem key={p.id} value={p.id}>
                  {p.nom} {p.prenom}
                </MenuItem>
              ))}
            </TextField>
          </Grid>
          <Grid item xs={12} sm={6}>
            <TextField
              fullWidth
              select
              label="Médecin"
              value={formData.medecinId}
              onChange={(e) => setFormData({ ...formData, medecinId: e.target.value })}
              margin="normal"
              required
            >
              {medecins.map((m) => (
                <MenuItem key={m.id} value={m.id}>
                  Dr. {m.nom} {m.prenom} - {m.specialite}
                </MenuItem>
              ))}
            </TextField>
          </Grid>
          <Grid item xs={12}>
            <TextField
              fullWidth
              label="Médicaments"
              value={formData.medicaments}
              onChange={(e) => setFormData({ ...formData, medicaments: e.target.value })}
              margin="normal"
              required
              multiline
              rows={2}
              placeholder="Ex: Amoxicilline 500mg, Paracétamol 1000mg"
            />
          </Grid>
          <Grid item xs={12} sm={6}>
            <TextField
              fullWidth
              label="Posologie"
              value={formData.posologie}
              onChange={(e) => setFormData({ ...formData, posologie: e.target.value })}
              margin="normal"
              required
              placeholder="Ex: 2 comprimés par jour"
            />
          </Grid>
          <Grid item xs={12} sm={6}>
            <TextField
              fullWidth
              label="Durée"
              value={formData.duree}
              onChange={(e) => setFormData({ ...formData, duree: e.target.value })}
              margin="normal"
              required
              placeholder="Ex: 7 jours"
            />
          </Grid>
          <Grid item xs={12}>
            <TextField
              fullWidth
              label="Instructions"
              value={formData.instructions}
              onChange={(e) => setFormData({ ...formData, instructions: e.target.value })}
              margin="normal"
              multiline
              rows={2}
              placeholder="Instructions supplémentaires..."
            />
          </Grid>
        </Grid>
        <Box sx={{ mt: 3, display: 'flex', gap: 2 }}>
          <Button type="submit" variant="contained" color="primary">
            {id ? 'Modifier' : 'Créer'}
          </Button>
          <Button variant="outlined" onClick={() => navigate('/ordonnances')}>
            Annuler
          </Button>
        </Box>
      </form>
    </Paper>
  );
};

export default OrdonnanceForm;
