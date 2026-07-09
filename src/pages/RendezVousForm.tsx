import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import api from '../services/api';
import { TextField, Button, Box, Typography, Paper, MenuItem, Autocomplete } from '@mui/material';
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

const RendezVousForm: React.FC = () => {
  const navigate = useNavigate();
  const [patients, setPatients] = useState<Patient[]>([]);
  const [medecins, setMedecins] = useState<Medecin[]>([]);
  const [formData, setFormData] = useState({
    patientId: '',
    medecinId: '',
    dateHeure: '',
    motif: '',
    notes: ''
  });

  useEffect(() => {
    fetchPatients();
    fetchMedecins();
  }, []);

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

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.post('/rendezvous', {
        ...formData,
        patientId: parseInt(formData.patientId),
        medecinId: parseInt(formData.medecinId)
      });
      toast.success('Rendez-vous créé');
      navigate('/rendezvous');
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Erreur lors de la création');
    }
  };

  return (
    <Paper sx={{ p: 4, maxWidth: 600, mx: 'auto' }}>
      <Typography variant="h5" gutterBottom>
        Nouveau rendez-vous
      </Typography>
      <form onSubmit={handleSubmit}>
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

        <TextField
          fullWidth
          label="Date et heure"
          type="datetime-local"
          value={formData.dateHeure}
          onChange={(e) => setFormData({ ...formData, dateHeure: e.target.value })}
          margin="normal"
          slotProps={{ inputLabel: { shrink: true } }}
          required
        />

        <TextField
          fullWidth
          label="Motif"
          value={formData.motif}
          onChange={(e) => setFormData({ ...formData, motif: e.target.value })}
          margin="normal"
          required
          multiline
          rows={2}
        />

        <TextField
          fullWidth
          label="Notes"
          value={formData.notes}
          onChange={(e) => setFormData({ ...formData, notes: e.target.value })}
          margin="normal"
          multiline
          rows={2}
        />

        <Box sx={{ mt: 3, display: 'flex', gap: 2 }}>
          <Button type="submit" variant="contained">
            Créer
          </Button>
          <Button variant="outlined" onClick={() => navigate('/rendezvous')}>
            Annuler
          </Button>
        </Box>
      </form>
    </Paper>
  );
};

export default RendezVousForm;
