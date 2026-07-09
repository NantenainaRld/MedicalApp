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

const HospitalisationForm: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [patients, setPatients] = useState<Patient[]>([]);
  const [formData, setFormData] = useState({
    patientId: '',
    dateEntree: '',
    motif: '',
    service: '',
    medecinTraitant: '',
    observations: ''
  });

  useEffect(() => {
    fetchPatients();
    if (id) {
      fetchHospitalisation();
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

  const fetchHospitalisation = async () => {
    try {
      const response = await api.get(`/hospitalisations/${id}`);
      const data = response.data;
      setFormData({
        patientId: data.patientId,
        dateEntree: data.dateEntree.split('T')[0],
        motif: data.motif,
        service: data.service,
        medecinTraitant: data.medecinTraitant || '',
        observations: data.observations || ''
      });
    } catch (error) {
      toast.error('Erreur lors du chargement de l\'hospitalisation');
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (id) {
        await api.put(`/hospitalisations/${id}`, { ...formData, id: parseInt(id) });
        toast.success('Hospitalisation modifiée');
      } else {
        await api.post('/hospitalisations', formData);
        toast.success('Hospitalisation créée');
      }
      navigate('/hospitalisations');
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Erreur lors de l\'enregistrement');
    }
  };

  return (
    <Paper sx={{ p: 4, maxWidth: 800, mx: 'auto' }}>
      <Typography variant="h5" gutterBottom>
        {id ? 'Modifier l\'hospitalisation' : 'Nouvelle hospitalisation'}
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
              label="Date d'entrée"
              type="date"
              value={formData.dateEntree}
              onChange={(e) => setFormData({ ...formData, dateEntree: e.target.value })}
              margin="normal"
              slotProps={{ inputLabel: { shrink: true } }}
              required
            />
          </Grid>
          <Grid item xs={12} sm={6}>
            <TextField
              fullWidth
              label="Motif"
              value={formData.motif}
              onChange={(e) => setFormData({ ...formData, motif: e.target.value })}
              margin="normal"
              required
            />
          </Grid>
          <Grid item xs={12} sm={6}>
            <TextField
              fullWidth
              label="Service"
              value={formData.service}
              onChange={(e) => setFormData({ ...formData, service: e.target.value })}
              margin="normal"
              required
              placeholder="Ex: Cardiologie, Dermatologie..."
            />
          </Grid>
          <Grid item xs={12} sm={6}>
            <TextField
              fullWidth
              label="Médecin traitant"
              value={formData.medecinTraitant}
              onChange={(e) => setFormData({ ...formData, medecinTraitant: e.target.value })}
              margin="normal"
            />
          </Grid>
          <Grid item xs={12}>
            <TextField
              fullWidth
              label="Observations"
              value={formData.observations}
              onChange={(e) => setFormData({ ...formData, observations: e.target.value })}
              margin="normal"
              multiline
              rows={3}
            />
          </Grid>
        </Grid>
        <Box sx={{ mt: 3, display: 'flex', gap: 2 }}>
          <Button type="submit" variant="contained" color="primary">
            {id ? 'Modifier' : 'Créer'}
          </Button>
          <Button variant="outlined" onClick={() => navigate('/hospitalisations')}>
            Annuler
          </Button>
        </Box>
      </form>
    </Paper>
  );
};

export default HospitalisationForm;
