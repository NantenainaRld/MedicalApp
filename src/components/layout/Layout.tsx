import React from 'react';
import { useAuth } from '../../context/AuthContext';
import { AppBar, Toolbar, Typography, Button, Container } from '@mui/material';
import { Link, useNavigate } from 'react-router-dom';

const Layout: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <>
      <AppBar position="static">
        <Toolbar>
          <Typography variant="h6" sx={{ flexGrow: 1 }}>
            🏥 MedicalApp
          </Typography>
          {user ? (
            <>
              <Button color="inherit" component={Link} to="/dashboard">Dashboard</Button>
              <Button color="inherit" component={Link} to="/patients">Patients</Button>
              <Button color="inherit" component={Link} to="/rendezvous">Rendez-vous</Button>
              <Typography variant="body2" sx={{ mx: 2 }}>
                {user.nom} {user.prenom} ({user.role})
              </Typography>
              <Button color="inherit" onClick={handleLogout}>Déconnexion</Button>
            </>
          ) : (
            <>
              <Button color="inherit" component={Link} to="/login">Connexion</Button>
              <Button color="inherit" component={Link} to="/register">Inscription</Button>
            </>
          )}
        </Toolbar>
      </AppBar>
      <Container maxWidth="lg" sx={{ mt: 4 }}>
        {children}
      </Container>
    </>
  );
};

export default Layout;
