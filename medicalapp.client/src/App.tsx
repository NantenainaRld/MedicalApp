import React from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import { ThemeProvider, createTheme } from '@mui/material/styles';
import CssBaseline from '@mui/material/CssBaseline';
import { ToastContainer } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';

// Composants
import Layout from './components/Layout';
import Dashboard from './components/Dashboard';
import PatientsList from './components/PatientsList';
import PatientForm from './components/PatientForm';
import RendezVousList from './components/RendezVousList';
import RendezVousForm from './components/RendezVousForm';
import MedecinsList from './components/MedecinsList';
import DossierMedicalView from './components/DossierMedicalView';
import OrdonnancesList from './components/OrdonnancesList';

const theme = createTheme({
  palette: {
    primary: {
      main: '#1976d2',
    },
    secondary: {
      main: '#dc004e',
    },
  },
});

function App() {
  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <Router>
        <Layout>
          <Routes>
            <Route path="/" element={<Navigate to="/dashboard" />} />
            <Route path="/dashboard" element={<Dashboard />} />
            <Route path="/patients" element={<PatientsList />} />
            <Route path="/patients/new" element={<PatientForm />} />
            <Route path="/patients/:id" element={<PatientForm />} />
            <Route path="/patients/:id/dossier" element={<DossierMedicalView />} />
            <Route path="/rendezvous" element={<RendezVousList />} />
            <Route path="/rendezvous/new" element={<RendezVousForm />} />
            <Route path="/rendezvous/:id" element={<RendezVousForm />} />
            <Route path="/medecins" element={<MedecinsList />} />
            <Route path="/ordonnances" element={<OrdonnancesList />} />
          </Routes>
        </Layout>
      </Router>
      <ToastContainer />
    </ThemeProvider>
  );
}

export default App;