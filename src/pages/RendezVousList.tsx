import React, { useEffect, useState } from 'react';
import api from '../services/api';
import { Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Paper, Button, Box, Typography, Chip } from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { toast } from 'react-toastify';

interface RendezVous {
  id: number;
  patientId: number;
  patientNom: string;
  patientPrenom: string;
  medecinId: number;
  medecinNom: string;
  medecinPrenom: string;
  dateHeure: string;
  motif: string;
  statut: string;
  notes: string;
}

const RendezVousList: React.FC = () => {
  const [rendezVous, setRendezVous] = useState<RendezVous[]>([]);
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    fetchRendezVous();
  }, []);

  const fetchRendezVous = async () => {
    try {
      const response = await api.get('/rendezvous');
      setRendezVous(response.data);
    } catch (error) {
      toast.error('Erreur lors du chargement des rendez-vous');
    } finally {
      setLoading(false);
    }
  };

  const updateStatus = async (id: number, status: string) => {
    try {
      await api.put(`/rendezvous/${id}/status`, `"${status}"`, {
        headers: { 'Content-Type': 'application/json' }
      });
      toast.success('Statut mis à jour');
      fetchRendezVous();
    } catch (error) {
      toast.error('Erreur lors de la mise à jour');
    }
  };

  const cancelRendezVous = async (id: number) => {
    if (!window.confirm('Annuler ce rendez-vous ?')) return;
    try {
      await api.delete(`/rendezvous/${id}`);
      toast.success('Rendez-vous annulé');
      fetchRendezVous();
    } catch (error) {
      toast.error('Erreur lors de l\'annulation');
    }
  };

  const getStatusColor = (status: string) => {
    switch(status) {
      case 'Planifié': return 'info';
      case 'Confirmé': return 'success';
      case 'Annulé': return 'error';
      case 'Terminé': return 'default';
      default: return 'default';
    }
  };

  if (loading) return <Typography>Chargement...</Typography>;

  return (
    <Box>
      <Typography variant="h4" gutterBottom>Rendez-vous</Typography>
      <Box sx={{ mb: 3 }}>
        <Button variant="contained" color="primary" onClick={() => navigate('/rendezvous/new')}>
          Nouveau rendez-vous
        </Button>
        <Button variant="outlined" sx={{ ml: 2 }} onClick={fetchRendezVous}>
          Rafraîchir
        </Button>
      </Box>
      <TableContainer component={Paper}>
        <Table>
          <TableHead>
            <TableRow>
              <TableCell>ID</TableCell>
              <TableCell>Patient</TableCell>
              <TableCell>Médecin</TableCell>
              <TableCell>Date/Heure</TableCell>
              <TableCell>Motif</TableCell>
              <TableCell>Statut</TableCell>
              <TableCell>Actions</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {rendezVous.map((rdv) => (
              <TableRow key={rdv.id}>
                <TableCell>{rdv.id}</TableCell>
                <TableCell>{rdv.patientNom} {rdv.patientPrenom}</TableCell>
                <TableCell>Dr. {rdv.medecinNom} {rdv.medecinPrenom}</TableCell>
                <TableCell>{new Date(rdv.dateHeure).toLocaleString()}</TableCell>
                <TableCell>{rdv.motif}</TableCell>
                <TableCell>
                  <Chip label={rdv.statut} color={getStatusColor(rdv.statut) as any} size="small" />
                </TableCell>
                <TableCell>
                  {rdv.statut !== 'Annulé' && rdv.statut !== 'Terminé' && (
                    <>
                      <Button size="small" onClick={() => updateStatus(rdv.id, 'Confirmé')}>
                        Confirmer
                      </Button>
                      <Button size="small" color="error" onClick={() => cancelRendezVous(rdv.id)}>
                        Annuler
                      </Button>
                      <Button size="small" onClick={() => updateStatus(rdv.id, 'Terminé')}>
                        Terminer
                      </Button>
                    </>
                  )}
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>
    </Box>
  );
};

export default RendezVousList;
