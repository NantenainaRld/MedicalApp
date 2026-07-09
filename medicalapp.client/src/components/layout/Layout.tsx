import React from 'react';
import { useAuth } from '../../context/AuthContext';
import { AppBar, Toolbar, Typography, Button, Container, Menu, MenuItem } from '@mui/material';
import { Link, useNavigate } from 'react-router-dom';
import MenuIcon from '@mui/icons-material/Menu';
import { useState } from 'react';

const Layout: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const [anchorEl, setAnchorEl] = useState<null | HTMLElement>(null);

  const handleMenuOpen = (event: React.MouseEvent<HTMLElement>) => {
    setAnchorEl(event.currentTarget);
  };

  const handleMenuClose = () => {
    setAnchorEl(null);
  };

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
              
              <Button color="inherit" onClick={handleMenuOpen}>
                <MenuIcon />
              </Button>
              <Menu
                anchorEl={anchorEl}
                open={Boolean(anchorEl)}
                onClose={handleMenuClose}
              >
                <MenuItem component={Link} to="/patients" onClick={handleMenuClose}>Patients</MenuItem>
                <MenuItem component={Link} to="/rendezvous" onClick={handleMenuClose}>Rendez-vous</MenuItem>
                <MenuItem component={Link} to="/ordonnances" onClick={handleMenuClose}>Ordonnances</MenuItem>
                <MenuItem component={Link} to="/hospitalisations" onClick={handleMenuClose}>Hospitalisations</MenuItem>
              </Menu>
              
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
