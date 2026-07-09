# 🏥 MedicalApp - Système de Gestion Médicale

Application web complète de gestion médicale permettant la gestion des patients, médecins, rendez-vous, ordonnances et hospitalisations.

## ✨ Fonctionnalités

### Gestion des Patients
- Création, modification, suppression de patients
- Recherche de patients
- Dossiers médicaux associés

### Gestion des Médecins
- CRUD complet des médecins
- Gestion des spécialités
- Disponibilités

### Rendez-vous
- Planification de rendez-vous
- Confirmation et annulation
- Validation des conflits (max 10 par jour/médecin)
- Rendez-vous du jour

### Ordonnances
- Création d'ordonnances
- Suivi de validité (1 an)
- Génération PDF

### Hospitalisations
- Admission de patients
- Suivi des hospitalisations actives
- Sortie de patients

### Tableau de Bord
- Statistiques en temps réel
- Graphiques d'évolution
- Top médecins

### Authentification
- JWT sécurisé
- Rôles (Admin, Médecin, Patient)
- Hash des mots de passe (BCrypt)

## 🛠 Stack Technique

### Backend
- **Framework**: ASP.NET Core 10.0
- **Base de données**: SQLite
- **ORM**: Entity Framework Core
- **Authentification**: JWT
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

### Sur Arch Linux
```bash
sudo pacman -S dotnet-sdk dotnet-runtime aspnet-runtime nodejs npm sqlite
Sur Ubuntu/Debian
bash
# Installer .NET SDK
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
sudo apt update
sudo apt install dotnet-sdk-10.0 aspnetcore-runtime-10.0

# Installer Node.js
curl -fsSL https://deb.nodesource.com/setup_20.x | sudo -E bash -
sudo apt install -y nodejs
Sur Windows
Télécharger .NET SDK: https://dotnet.microsoft.com/download

Télécharger Node.js: https://nodejs.org/

Installer SQLite: https://www.sqlite.org/download.html

Sur macOS
bash
# Installer Homebrew si pas fait
/bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"

# Installer .NET
brew install --cask dotnet-sdk

# Installer Node.js
brew install node

# Installer SQLite
brew install sqlite
🚀 Installation et Démarrage
1. Cloner le projet
bash
git clone https://github.com/nantenainarld/MedicalApp.git
cd MedicalApp
2. Démarrer le Backend
bash
cd MedicalApp.API
dotnet restore
dotnet build
dotnet run --urls="http://localhost:5000"
3. Démarrer le Frontend (dans un autre terminal)
bash
cd medicalapp.client
npm install
npm run dev
4. Accéder à l'application
Frontend: http://localhost:5173

API: http://localhost:5000

5. Script de démarrage unique (optionnel)
bash
chmod +x start.sh
./start.sh
🔑 Comptes de test
Rôle	Email	Mot de passe
Admin	admin@medicalapp.com	Admin123!
Médecin	medecin@medicalapp.com	Medecin123!
Patient	patient@medicalapp.com	Patient123!
📡 Endpoints API Principaux
Authentification
Méthode	Endpoint	Description
POST	/api/auth/register	Créer un compte
POST	/api/auth/login	Se connecter
Patients
Méthode	Endpoint	Description
GET	/api/patients	Liste des patients
POST	/api/patients	Créer un patient
GET	/api/patients/{id}	Détails d'un patient
PUT	/api/patients/{id}	Modifier un patient
DELETE	/api/patients/{id}	Supprimer un patient
GET	/api/patients/search	Rechercher des patients
Médecins
Méthode	Endpoint	Description
GET	/api/medecins	Liste des médecins
POST	/api/medecins	Créer un médecin
Rendez-vous
Méthode	Endpoint	Description
GET	/api/rendezvous	Liste des rendez-vous
POST	/api/rendezvous	Créer un rendez-vous
GET	/api/rendezvous/today	Rendez-vous du jour
PUT	/api/rendezvous/{id}/status	Changer le statut
Ordonnances
Méthode	Endpoint	Description
GET	/api/ordonnances	Liste des ordonnances
POST	/api/ordonnances	Créer une ordonnance
GET	/api/ordonnances/{id}	Détails d'une ordonnance
Hospitalisations
Méthode	Endpoint	Description
GET	/api/hospitalisations	Liste des hospitalisations
POST	/api/hospitalisations	Créer une hospitalisation
PUT	/api/hospitalisations/{id}/sortie	Sortir un patient
Dashboard
Méthode	Endpoint	Description
GET	/api/dashboard/stats	Statistiques globales
PDF
Méthode	Endpoint	Description
GET	/api/pdf/ordonnance/{id}	Générer PDF d'ordonnance
GET	/api/pdf/rendezvous/{id}	Générer PDF de rendez-vous
🧪 Tester l'API avec curl
bash
# 1. Se connecter
TOKEN=$(curl -s -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@medicalapp.com","password":"Admin123!"}' \
  | jq -r '.token')

# 2. Créer un patient
curl -X POST http://localhost:5000/api/patients \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "nom": "Dupont",
    "prenom": "Jean",
    "dateNaissance": "1990-01-01",
    "genre": "Masculin",
    "adresse": "123 rue de Paris",
    "telephone": "0612345678",
    "email": "jean.dupont@email.com",
    "groupeSanguin": "A+",
    "allergies": "Aucune"
  }'

# 3. Créer un médecin
curl -X POST http://localhost:5000/api/medecins \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "nom": "Martin",
    "prenom": "Sophie",
    "specialite": "Cardiologie",
    "telephone": "0698765432",
    "email": "sophie.martin@email.com",
    "disponibilite": "Lun-Ven 9h-17h"
  }'

# 4. Créer un rendez-vous
curl -X POST http://localhost:5000/api/rendezvous \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "patientId": 1,
    "medecinId": 1,
    "dateHeure": "2026-07-10T10:00:00",
    "motif": "Consultation",
    "notes": "Première visite"
  }'

# 5. Voir le dashboard
curl http://localhost:5000/api/dashboard/stats \
  -H "Authorization: Bearer $TOKEN"
📁 Structure du projet
text
MedicalApp/
├── MedicalApp.API/                 # Backend ASP.NET Core
│   ├── Controllers/                # Contrôleurs API
│   ├── Models/                     # Modèles de données
│   ├── DTOs/                       # Data Transfer Objects
│   ├── Services/                   # Services métier
│   ├── Data/                       # DbContext
│   ├── Mappings/                   # AutoMapper
│   ├── Middleware/                 # Middleware JWT
│   ├── Program.cs                  # Point d'entrée
│   └── medicalapp.db              # Base de données SQLite
│
└── medicalapp.client/              # Frontend React + Vite
    ├── src/
    │   ├── components/            # Composants UI
    │   ├── pages/                 # Pages
    │   ├── services/              # Services API
    │   ├── context/               # Contextes React
    │   ├── App.tsx               # App principal
    │   └── main.tsx              # Point d'entrée
    ├── package.json
    └── vite.config.ts
🤝 Contribution
Forker le projet

Créer une branche (git checkout -b feature/AmazingFeature)

Commiter les changements (git commit -m 'Add some AmazingFeature')

Pusher (git push origin feature/AmazingFeature)

Ouvrir une Pull Request

📄 Licence
Ce projet est sous licence MIT.

👨‍💻 Auteur
Nantenaina Ral

GitHub: @nantenainarld

⭐️ N'hésitez pas à mettre une étoile si ce projet vous a été utile !
