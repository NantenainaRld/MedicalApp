import React, { useEffect, useState } from 'react';
import api from '../services/api';
import { Table, TableBody, TableCell, TableContainer, TableHead, TableRow, Paper, Button, Box, Typography, Chip } from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { toast } from 'react-toastify';

interface Hospitalisation {
  id: number;
  patientId: number;
  patientNom: string;
  patientPrenom: string;
  dateEntree: string;
  dateSortie: string | null;
  motif: string;
  service: string;
  medecinTraitant: string;
  observations: string;
  estActif: boolean;
  estSorti: boolean;
}

const HospitalisationsList: React.FC = () => {
  const [hospitalisations, setHospitalisations] = useState<Hospitalisation[]>([]);
  const [loading, setLoading] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    fetchHospitalisations();
  }, []);

  const fetchHospitalisations = async () => {
    try {
      const response = await api.get('/hospitalisations');
      setHospitalisations(response.data);
    } catch (error) {
      toast.error('Erreur lors du chargement des hospitalisations');
    } finally {
      setLoading(false);
    }
  };

  const deleteHospitalisation = async (id: number) => {
    if (!window.confirm('Êtes-vous sûr de vouloir supprimer cette hospitalisation ?')) return;
    try {
      await api.delete(`/hospitalisations/${id}`);
      toast.success('Hospitalisation supprimée');
      fetchHospitalisations();
    } catch (error) {
      toast.error('Erreur lors de la suppression');
    }
  };

  const sortirPatient = async (id: number) => {
    try {
      await api.put(`/hospitalisations/${id}/sortie`);
      toast.success('Patient sorti avec succès');
      fetchHospitalisations();
    } catch (error) {
      toast.error('Erreur lors de la sortie du patient');
    }
  };

  if (loading) return <Typography>Chargement...</Typography>;

  return (
    <Box>
      <Typography variant="h4" gutterBottom>Hospitalisations</Typography>
      <Box sx={{ mb: 3 }}>
        <Button variant="contained" color="primary" onClick={() => navigate('/hospitalisations/new')}>
          Nouvelle hospitalisation
        </Button>
        <Button variant="outlined" sx={{ ml: 2 }} onClick={fetchHospitalisations}>
          Rafraîchir
        </Button>
      </Box>
      <TableContainer component={Paper}>
        <Table>
          <TableHead>
            <TableRow>
              <TableCell>ID</TableCell>
              <TableCell>Patient</TableCell>
              <TableCell>Service</TableCell>
              <TableCell>Date entrée</TableCell>
              <TableCell>Date sortie</TableCell>
              <TableCell>Statut</TableCell>
              <TableCell>Actions</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {hospitalisations.map((hosp) => (
              <TableRow key={hosp.id}>
                <TableCell>{hosp.id}</TableCell>
                <TableCell>{hosp.patientNom} {hosp.patientPrenom}</TableCell>
                <TableCell>{hosp.service}</TableCell>
                <TableCell>{new Date(hosp.dateEntree).toLocaleDateString()}</TableCell>
                <TableCell>{hosp.dateSortie ? new Date(hosp.dateSortie).toLocaleDateString() : '-'}</TableCell>
                <TableCell>
                  <Chip 
                    label={hosp.estSorti ? 'Sorti' : 'Hospitalisé'} 
                    color={hosp.estSorti ? 'success' : 'warning'} 
                    size="small" 
                  />
                </TableCell>
                <TableCell>
                  <Button size="small" onClick={() => navigate(`/hospitalisations/${hosp.id}`)}>Voir</Button>
                  {!hosp.estSorti && (
                    <Button size="small" color="success" onClick={() => sortirPatient(hosp.id)}>
                      Sortir
                    </Button>
                  )}
                  <Button size="small" color="error" onClick={() => deleteHospitalisation(hosp.id)}>Supprimer</Button>
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>
    </Box>
  );
};

export default HospitalisationsList;
