import React, { useEffect, useState } from 'react';
import api from '../services/api';
import { Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Paper, Button, Box, Typography, Chip, IconButton } from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { toast } from 'react-toastify';
import PictureAsPdfIcon from '@mui/icons-material/PictureAsPdf';

interface Ordonnance {
  id: number;
  patientId: number;
  patientNom: string;
  patientPrenom: string;
  medecinId: number;
  medecinNom: string;
  medecinPrenom: string;
  date: string;
  medicaments: string;
  posologie: string;
  duree: string;
  instructions: string;
  dateExpiration: string;
  estValide: boolean;
}

const OrdonnancesList: React.FC = () => {
  const [ordonnances, setOrdonnances] = useState<Ordonnance[]>([]);
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    fetchOrdonnances();
  }, []);

  const fetchOrdonnances = async () => {
    try {
      const response = await api.get('/ordonnances');
      setOrdonnances(response.data);
    } catch (error) {
      toast.error('Erreur lors du chargement des ordonnances');
    } finally {
      setLoading(false);
    }
  };

  const deleteOrdonnance = async (id: number) => {
    if (!window.confirm('Êtes-vous sûr de vouloir supprimer cette ordonnance ?')) return;
    try {
      await api.delete(`/ordonnances/${id}`);
      toast.success('Ordonnance supprimée');
      fetchOrdonnances();
    } catch (error) {
      toast.error('Erreur lors de la suppression');
    }
  };

  const generatePDF = async (id: number) => {
    try {
      const response = await api.get(`/pdf/ordonnance/${id}`, {
        responseType: 'blob'
      });
      const url = window.URL.createObjectURL(new Blob([response.data]));
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', `ordonnance_${id}.pdf`);
      document.body.appendChild(link);
      link.click();
      link.remove();
      toast.success('PDF téléchargé avec succès');
    } catch (error) {
      toast.error('Erreur lors de la génération du PDF');
    }
  };

  if (loading) return <Typography>Chargement...</Typography>;

  return (
    <Box>
      <Typography variant="h4" gutterBottom>Ordonnances</Typography>
      <Box sx={{ mb: 3 }}>
        <Button variant="contained" color="primary" onClick={() => navigate('/ordonnances/new')}>
          Nouvelle ordonnance
        </Button>
        <Button variant="outlined" sx={{ ml: 2 }} onClick={fetchOrdonnances}>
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
              <TableCell>Date</TableCell>
              <TableCell>Médicaments</TableCell>
              <TableCell>Validité</TableCell>
              <TableCell>Actions</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {ordonnances.map((ord) => (
              <TableRow key={ord.id}>
                <TableCell>{ord.id}</TableCell>
                <TableCell>{ord.patientNom} {ord.patientPrenom}</TableCell>
                <TableCell>Dr. {ord.medecinNom} {ord.medecinPrenom}</TableCell>
                <TableCell>{new Date(ord.date).toLocaleDateString()}</TableCell>
                <TableCell>{ord.medicaments}</TableCell>
                <TableCell>
                  <Chip 
                    label={ord.estValide ? 'Valide' : 'Expirée'} 
                    color={ord.estValide ? 'success' : 'error'} 
                    size="small" 
                  />
                </TableCell>
                <TableCell>
                  <Button size="small" onClick={() => navigate(`/ordonnances/${ord.id}`)}>Voir</Button>
                  <IconButton size="small" color="primary" onClick={() => generatePDF(ord.id)}>
                    <PictureAsPdfIcon />
                  </IconButton>
                  <Button size="small" color="error" onClick={() => deleteOrdonnance(ord.id)}>Supprimer</Button>
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>
    </Box>
  );
};

export default OrdonnancesList;
