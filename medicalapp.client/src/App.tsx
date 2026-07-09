import React from 'react';
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { ThemeProvider, createTheme } from '@mui/material/styles';
import CssBaseline from '@mui/material/CssBaseline';
import { ToastContainer } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';

import { AuthProvider } from './context/AuthContext';
import Layout from './components/layout/Layout';
import PrivateRoute from './components/PrivateRoute';
import Login from './pages/Login';
import Register from './pages/Register';
import Dashboard from './pages/Dashboard';
import PatientsList from './pages/PatientsList';
import PatientForm from './pages/PatientForm';
import RendezVousList from './pages/RendezVousList';
import RendezVousForm from './pages/RendezVousForm';
import OrdonnancesList from './pages/OrdonnancesList';
import OrdonnanceForm from './pages/OrdonnanceForm';
import HospitalisationsList from './pages/HospitalisationsList';
import HospitalisationForm from './pages/HospitalisationForm';

const theme = createTheme({
  palette: {
    primary: { main: '#1976d2' },
    secondary: { main: '#dc004e' },
  },
});

function App() {
  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <AuthProvider>
        <BrowserRouter>
          <Layout>
            <Routes>
              <Route path="/login" element={<Login />} />
              <Route path="/register" element={<Register />} />
              <Route path="/" element={<Navigate to="/dashboard" />} />
              <Route path="/dashboard" element={<PrivateRoute><Dashboard /></PrivateRoute>} />
              <Route path="/patients" element={<PrivateRoute><PatientsList /></PrivateRoute>} />
              <Route path="/patients/new" element={<PrivateRoute><PatientForm /></PrivateRoute>} />
              <Route path="/patients/:id" element={<PrivateRoute><PatientForm /></PrivateRoute>} />
              <Route path="/rendezvous" element={<PrivateRoute><RendezVousList /></PrivateRoute>} />
              <Route path="/rendezvous/new" element={<PrivateRoute><RendezVousForm /></PrivateRoute>} />
              <Route path="/ordonnances" element={<PrivateRoute><OrdonnancesList /></PrivateRoute>} />
              <Route path="/ordonnances/new" element={<PrivateRoute><OrdonnanceForm /></PrivateRoute>} />
              <Route path="/ordonnances/:id" element={<PrivateRoute><OrdonnanceForm /></PrivateRoute>} />
              <Route path="/hospitalisations" element={<PrivateRoute><HospitalisationsList /></PrivateRoute>} />
              <Route path="/hospitalisations/new" element={<PrivateRoute><HospitalisationForm /></PrivateRoute>} />
              <Route path="/hospitalisations/:id" element={<PrivateRoute><HospitalisationForm /></PrivateRoute>} />
            </Routes>
          </Layout>
        </BrowserRouter>
      </AuthProvider>
      <ToastContainer position="bottom-right" />
    </ThemeProvider>
  );
}

export default App;
