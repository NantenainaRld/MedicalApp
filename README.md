# 🏥 MedicalApp - Système de Gestion Médicale

Application web complète de gestion médicale permettant la gestion des patients, médecins, rendez-vous, ordonnances et hospitalisations.

## 📋 Table des matières
- [Fonctionnalités](#-fonctionnalités)
- [Stack Technique](#-stack-technique)
- [Prérequis](#-prérequis)
- [Installation](#-installation)
- [Configuration](#-configuration)
- [Démarrage](#-démarrage)
- [Endpoints API](#-endpoints-api)
- [Comptes de test](#-comptes-de-test)
- [Structure du projet](#-structure-du-projet)
- [Déploiement](#-déploiement)
- [Licence](#-licence)

## ✨ Fonctionnalités

### Gestion des Patients
- ✅ Création, modification, suppression de patients
- ✅ Recherche de patients
- ✅ Dossiers médicaux associés

### Gestion des Médecins
- ✅ CRUD complet des médecins
- ✅ Gestion des spécialités
- ✅ Disponibilités

### Rendez-vous
- ✅ Planification de rendez-vous
- ✅ Confirmation et annulation
- ✅ Validation des conflits (max 10 par jour/médecin)
- ✅ Rendez-vous du jour

### Ordonnances
- ✅ Création d'ordonnances
- ✅ Suivi de validité (1 an)
- ✅ Génération PDF

### Hospitalisations
- ✅ Admission de patients
- ✅ Suivi des hospitalisations actives
- ✅ Sortie de patients

### Tableau de Bord
- ✅ Statistiques en temps réel
- ✅ Graphiques d'évolution
- ✅ Top médecins

### Authentification
- ✅ JWT sécurisé
- ✅ Rôles (Admin, Médecin, Patient)
- ✅ Hash des mots de passe (BCrypt)

## 🛠 Stack Technique

### Backend
- **Framework**: ASP.NET Core 10.0
- **Base de données**: SQLite
- **ORM**: Entity Framework Core
- **Authentification**: JWT (JSON Web Token)
- **Mapping**: AutoMapper
- **Logging**: Serilog
- **PDF**: DinkToPdf

### Frontend
- **Framework**: React 19 + TypeScript
- **Build Tool**: Vite
- **UI Library**: Material-UI (MUI)
- **Graphiques**: Recharts
- **HTTP Client**: Axios
- **Notifications**: React Toastify

## 📦 Prérequis

- **.NET SDK** 10.0 ou supérieur
- **Node.js** 18+ et npm
- **SQLite** (installé automatiquement via NuGet)

### Installation sur Arch Linux
```bash
sudo pacman -S dotnet-sdk dotnet-runtime aspnet-runtime nodejs npm
'
"
\
x
z
