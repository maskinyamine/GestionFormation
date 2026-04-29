-- MySQL Database Script for GestionFormation
-- Created: 2026-04-28

DROP DATABASE IF EXISTS GestionFormation;
CREATE DATABASE GestionFormation CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE GestionFormation;

-- =============================================
-- TABLE: Utilisateur
-- =============================================
CREATE TABLE Utilisateur (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nom VARCHAR(100) NOT NULL,
    Prenom VARCHAR(100) NOT NULL,
    Email VARCHAR(255) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Role VARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Formateur', 'Apprenant')),
    DateCreation DATETIME DEFAULT CURRENT_TIMESTAMP,
    Actif BOOLEAN DEFAULT 1
);

-- =============================================
-- TABLE: Formation
-- =============================================
CREATE TABLE Formation (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Titre VARCHAR(200) NOT NULL,
    Description TEXT,
    DateDebut DATETIME NOT NULL,
    DateFin DATETIME NOT NULL,
    Status VARCHAR(20) DEFAULT 'Planifiée' CHECK (Status IN ('Planifiée', 'En cours', 'Terminée')),
    DateCreation DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- =============================================
-- TABLE: Module
-- =============================================
CREATE TABLE Module (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nom VARCHAR(200) NOT NULL,
    FormationId INT NOT NULL,
    FormateurId INT NOT NULL,
    Description TEXT,
    DateCreation DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (FormationId) REFERENCES Formation(Id),
    FOREIGN KEY (FormateurId) REFERENCES Utilisateur(Id)
);

-- =============================================
-- TABLE: Seance
-- =============================================
CREATE TABLE Seance (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    ModuleId INT NOT NULL,
    Date DATE NOT NULL,
    HeureDebut TIME NOT NULL,
    HeureFin TIME NOT NULL,
    Salle VARCHAR(100),
    Titre VARCHAR(200) NOT NULL,
    Description TEXT,
    DateCreation DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (ModuleId) REFERENCES Module(Id)
);

-- =============================================
-- TABLE: Examen
-- =============================================
CREATE TABLE Examen (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    ModuleId INT NOT NULL,
    Date DATETIME NOT NULL,
    Type VARCHAR(20) NOT NULL CHECK (Type IN ('QCM', 'TP', 'Oral')),
    Titre VARCHAR(200) NOT NULL,
    Duree INT DEFAULT 120,
    DateCreation DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (ModuleId) REFERENCES Module(Id)
);

-- =============================================
-- TABLE: Note
-- =============================================
CREATE TABLE Note (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    ExamenId INT NOT NULL,
    ApprenantId INT NOT NULL,
    Valeur DECIMAL(4,2) NOT NULL CHECK (Valeur >= 0 AND Valeur <= 20),
    Commentaire TEXT,
    DateCreation DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (ExamenId) REFERENCES Examen(Id),
    FOREIGN KEY (ApprenantId) REFERENCES Utilisateur(Id)
);

-- =============================================
-- TABLE: Inscription
-- =============================================
CREATE TABLE Inscription (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FormationId INT NOT NULL,
    ApprenantId INT NOT NULL,
    DateInscription DATETIME DEFAULT CURRENT_TIMESTAMP,
    Statut VARCHAR(20) NOT NULL CHECK (Statut IN ('En attente', 'Validée', 'Rejetée', 'Annulée')),
    FOREIGN KEY (FormationId) REFERENCES Formation(Id),
    FOREIGN KEY (ApprenantId) REFERENCES Utilisateur(Id),
    UNIQUE(FormationId, ApprenantId)
);

-- =============================================
-- TABLE: Absence
-- =============================================
CREATE TABLE Absence (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    SeanceId INT NOT NULL,
    ApprenantId INT NOT NULL,
    Justifiee BOOLEAN DEFAULT 0,
    Motif VARCHAR(500),
    DateCreation DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (SeanceId) REFERENCES Seance(Id),
    FOREIGN KEY (ApprenantId) REFERENCES Utilisateur(Id),
    UNIQUE(SeanceId, ApprenantId)
);

-- =============================================
-- INSERT TEST DATA
-- =============================================

INSERT INTO Utilisateur (Nom, Prenom, Email, PasswordHash, Role) VALUES
('Admin', 'Système', 'admin@formation.fr', 'PrP+ZrMeO00Q+nC1ytSccRIpSvauTkdqHEBRVdRaoSE=', 'Admin'),
('Dupont', 'Jean', 'jean.dupont@formation.fr', 'PrP+ZrMeO00Q+nC1ytSccRIpSvauTkdqHEBRVdRaoSE=', 'Formateur'),
('Martin', 'Sophie', 'sophie.martin@formation.fr', 'PrP+ZrMeO00Q+nC1ytSccRIpSvauTkdqHEBRVdRaoSE=', 'Formateur'),
('Durand', 'Marc', 'marc.durand@formation.fr', 'PrP+ZrMeO00Q+nC1ytSccRIpSvauTkdqHEBRVdRaoSE=', 'Apprenant'),
('Leclerc', 'Véronique', 'veronique.leclerc@formation.fr', 'PrP+ZrMeO00Q+nC1ytSccRIpSvauTkdqHEBRVdRaoSE=', 'Apprenant'),
('Bernard', 'Pierre', 'pierre.bernard@formation.fr', 'PrP+ZrMeO00Q+nC1ytSccRIpSvauTkdqHEBRVdRaoSE=', 'Apprenant'),
('Fournier', 'Christine', 'christine.fournier@formation.fr', 'PrP+ZrMeO00Q+nC1ytSccRIpSvauTkdqHEBRVdRaoSE=', 'Apprenant'),
('Rousseau', 'Luc', 'luc.rousseau@formation.fr', 'PrP+ZrMeO00Q+nC1ytSccRIpSvauTkdqHEBRVdRaoSE=', 'Apprenant');

INSERT INTO Formation (Titre, Description, DateDebut, DateFin, Status) VALUES
('ASP.NET Core - Niveau Intermédiaire', 'Formation complète sur ASP.NET Core', '2026-05-01', '2026-06-30', 'En cours'),
('Base de données SQL Server', 'Maîtriser les concepts avancés', '2026-05-15', '2026-07-15', 'Planifiée');

INSERT INTO Module (Nom, FormationId, FormateurId, Description) VALUES
('MVC et Routing', 1, 2, 'Les fondamentaux du pattern MVC'),
('Entity Framework & ADO.NET', 1, 2, 'Accès aux données'),
('Conception de schémas', 2, 3, 'Conception optimale'),
('Optimisation et performances', 2, 3, 'Optimisation SQL');

INSERT INTO Seance (ModuleId, Date, HeureDebut, HeureFin, Salle, Titre) VALUES
(1, '2026-05-02', '09:00', '11:00', 'A101', 'Introduction au MVC'),
(1, '2026-05-09', '09:00', '11:00', 'A101', 'Routing avancé'),
(2, '2026-05-16', '14:00', '16:00', 'A102', 'Introduction ADO.NET'),
(2, '2026-05-23', '14:00', '16:00', 'A102', 'Pratique ADO.NET'),
(3, '2026-05-20', '09:00', '11:00', 'B201', 'Normalisation'),
(3, '2026-05-27', '09:00', '11:00', 'B201', 'Index et clés'),
(4, '2026-06-03', '14:00', '16:00', 'B202', 'Explications de requêtes'),
(4, '2026-06-10', '14:00', '16:00', 'B202', 'Optimisation des index'),
(1, '2026-06-06', '10:00', '12:00', 'A101', 'Cas pratique MVC'),
(2, '2026-06-13', '10:00', '12:00', 'A102', 'Intégration complète');

INSERT INTO Examen (ModuleId, Date, Type, Titre, Duree) VALUES
(1, '2026-06-15 14:00', 'QCM', 'QCM MVC', 60),
(1, '2026-06-17 15:00', 'TP', 'TP MVC - Application web', 120),
(2, '2026-06-20 14:00', 'QCM', 'QCM ADO.NET', 60),
(3, '2026-06-22 09:00', 'Oral', 'Oral - Conception', 30);

INSERT INTO Inscription (FormationId, ApprenantId, Statut) VALUES
(1, 4, 'Validée'), (1, 5, 'Validée'), (1, 6, 'Validée'), (1, 7, 'Validée'), (1, 8, 'Validée'),
(2, 4, 'Validée'), (2, 5, 'En attente'), (2, 6, 'Validée'), (2, 7, 'Validée'), (2, 8, 'Validée');

INSERT INTO Absence (SeanceId, ApprenantId, Justifiee, Motif) VALUES
(1, 4, 0, NULL),
(2, 5, 1, 'Maladie'),
(3, 6, 0, NULL),
(4, 4, 1, 'Raison personnelle'),
(5, 7, 0, NULL);

INSERT INTO Note (ExamenId, ApprenantId, Valeur, Commentaire) VALUES
(1, 4, 16.5, 'Très bon résultat'),
(1, 5, 14.0, 'Bon'),
(1, 6, 12.5, 'Satisfaisant'),
(1, 7, 13.0, 'Satisfaisant'),
(1, 8, 15.5, 'Très bon'),
(2, 4, 17.0, 'Excellente application'),
(2, 5, 15.0, 'Bonne pratique'),
(3, 6, 11.5, 'À améliorer'),
(3, 7, 14.5, 'Bon');

CREATE INDEX idx_Module_FormationId ON Module(FormationId);
CREATE INDEX idx_Module_FormateurId ON Module(FormateurId);
CREATE INDEX idx_Seance_ModuleId ON Seance(ModuleId);
CREATE INDEX idx_Examen_ModuleId ON Examen(ModuleId);
CREATE INDEX idx_Note_ExamenId ON Note(ExamenId);
CREATE INDEX idx_Note_ApprenantId ON Note(ApprenantId);
CREATE INDEX idx_Inscription_FormationId ON Inscription(FormationId);
CREATE INDEX idx_Inscription_ApprenantId ON Inscription(ApprenantId);
CREATE INDEX idx_Absence_SeanceId ON Absence(SeanceId);
CREATE INDEX idx_Absence_ApprenantId ON Absence(ApprenantId);
