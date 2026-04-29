-- SQL Server Database Script for GestionFormation
-- Database: GestionFormation
-- Created: 2026-04-28

IF EXISTS (SELECT * FROM sys.databases WHERE name = 'GestionFormation')
BEGIN
    ALTER DATABASE GestionFormation SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE GestionFormation;
END

CREATE DATABASE GestionFormation;
GO

USE GestionFormation;
GO

-- =============================================
-- TABLE: Utilisateur
-- =============================================
CREATE TABLE Utilisateur (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nom NVARCHAR(100) NOT NULL,
    Prenom NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Formateur', 'Apprenant')),
    DateCreation DATETIME DEFAULT GETDATE(),
    Actif BIT DEFAULT 1
);

-- =============================================
-- TABLE: Formation
-- =============================================
CREATE TABLE Formation (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Titre NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    DateDebut DATETIME NOT NULL,
    DateFin DATETIME NOT NULL,
    Status NVARCHAR(20) DEFAULT 'Planifiée' CHECK (Status IN ('Planifiée', 'En cours', 'Terminée')),
    DateCreation DATETIME DEFAULT GETDATE()
);

-- =============================================
-- TABLE: Module
-- =============================================
CREATE TABLE Module (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nom NVARCHAR(200) NOT NULL,
    FormationId INT NOT NULL,
    FormateurId INT NOT NULL,
    Description NVARCHAR(MAX),
    DateCreation DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (FormationId) REFERENCES Formation(Id),
    FOREIGN KEY (FormateurId) REFERENCES Utilisateur(Id)
);

-- =============================================
-- TABLE: Seance
-- =============================================
CREATE TABLE Seance (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ModuleId INT NOT NULL,
    Date DATE NOT NULL,
    HeureDebut TIME NOT NULL,
    HeureFin TIME NOT NULL,
    Salle NVARCHAR(100),
    Titre NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    DateCreation DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ModuleId) REFERENCES Module(Id)
);

-- =============================================
-- TABLE: Examen
-- =============================================
CREATE TABLE Examen (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ModuleId INT NOT NULL,
    Date DATETIME NOT NULL,
    Type NVARCHAR(20) NOT NULL CHECK (Type IN ('QCM', 'TP', 'Oral')),
    Titre NVARCHAR(200) NOT NULL,
    Duree INT DEFAULT 120,
    DateCreation DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ModuleId) REFERENCES Module(Id)
);

-- =============================================
-- TABLE: Note
-- =============================================
CREATE TABLE Note (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ExamenId INT NOT NULL,
    ApprenantId INT NOT NULL,
    Valeur DECIMAL(4,2) NOT NULL CHECK (Valeur >= 0 AND Valeur <= 20),
    Commentaire NVARCHAR(MAX),
    DateCreation DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ExamenId) REFERENCES Examen(Id),
    FOREIGN KEY (ApprenantId) REFERENCES Utilisateur(Id)
);

-- =============================================
-- TABLE: Inscription
-- =============================================
CREATE TABLE Inscription (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FormationId INT NOT NULL,
    ApprenantId INT NOT NULL,
    DateInscription DATETIME DEFAULT GETDATE(),
    Statut NVARCHAR(20) NOT NULL CHECK (Statut IN ('En attente', 'Validée', 'Rejetée', 'Annulée')),
    FOREIGN KEY (FormationId) REFERENCES Formation(Id),
    FOREIGN KEY (ApprenantId) REFERENCES Utilisateur(Id),
    UNIQUE(FormationId, ApprenantId)
);

-- =============================================
-- TABLE: Absence
-- =============================================
CREATE TABLE Absence (
    Id INT PRIMARY KEY IDENTITY(1,1),
    SeanceId INT NOT NULL,
    ApprenantId INT NOT NULL,
    Justifiee BIT DEFAULT 0,
    Motif NVARCHAR(500),
    DateCreation DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (SeanceId) REFERENCES Seance(Id),
    FOREIGN KEY (ApprenantId) REFERENCES Utilisateur(Id),
    UNIQUE(SeanceId, ApprenantId)
);

-- =============================================
-- INSERT TEST DATA
-- =============================================

-- 1. UTILISATEURS: 1 Admin, 2 Formateurs, 5 Apprenants
INSERT INTO Utilisateur (Nom, Prenom, Email, PasswordHash, Role) VALUES
-- Admin
('Admin', 'Système', 'admin@formation.fr', 'AQAAAAIAAYagAAAAEH8tZ+H+ZjQ4o3zI1H8+jKRVkZ5h8VQ0o5H+YjR4n3xI1I8+iKQVjZ4g8UQ1o4G+ZiS4o3yI2I9+jKRVkZ5h8VQ0=', 'Admin'),

-- Formateurs
('Dupont', 'Jean', 'jean.dupont@formation.fr', 'AQAAAAIAAYagAAAAEH8tZ+H+ZjQ4o3zI1H8+jKRVkZ5h8VQ0o5H+YjR4n3xI1I8+iKQVjZ4g8UQ1o4G+ZiS4o3yI2I9+jKRVkZ5h8VQ0=', 'Formateur'),
('Martin', 'Sophie', 'sophie.martin@formation.fr', 'AQAAAAIAAYagAAAAEH8tZ+H+ZjQ4o3zI1H8+jKRVkZ5h8VQ0o5H+YjR4n3xI1I8+iKQVjZ4g8UQ1o4G+ZiS4o3yI2I9+jKRVkZ5h8VQ0=', 'Formateur'),

-- Apprenants
('Durand', 'Marc', 'marc.durand@formation.fr', 'AQAAAAIAAYagAAAAEH8tZ+H+ZjQ4o3zI1H8+jKRVkZ5h8VQ0o5H+YjR4n3xI1I8+iKQVjZ4g8UQ1o4G+ZiS4o3yI2I9+jKRVkZ5h8VQ0=', 'Apprenant'),
('Leclerc', 'Véronique', 'veronique.leclerc@formation.fr', 'AQAAAAIAAYagAAAAEH8tZ+H+ZjQ4o3zI1H8+jKRVkZ5h8VQ0o5H+YjR4n3xI1I8+iKQVjZ4g8UQ1o4G+ZiS4o3yI2I9+jKRVkZ5h8VQ0=', 'Apprenant'),
('Bernard', 'Pierre', 'pierre.bernard@formation.fr', 'AQAAAAIAAYagAAAAEH8tZ+H+ZjQ4o3zI1H8+jKRVkZ5h8VQ0o5H+YjR4n3xI1I8+iKQVjZ4g8UQ1o4G+ZiS4o3yI2I9+jKRVkZ5h8VQ0=', 'Apprenant'),
('Fournier', 'Christine', 'christine.fournier@formation.fr', 'AQAAAAIAAYagAAAAEH8tZ+H+ZjQ4o3zI1H8+jKRVkZ5h8VQ0o5H+YjR4n3xI1I8+iKQVjZ4g8UQ1o4G+ZiS4o3yI2I9+jKRVkZ5h8VQ0=', 'Apprenant'),
('Rousseau', 'Luc', 'luc.rousseau@formation.fr', 'AQAAAAIAAYagAAAAEH8tZ+H+ZjQ4o3zI1H8+jKRVkZ5h8VQ0o5H+YjR4n3xI1I8+iKQVjZ4g8UQ1o4G+ZiS4o3yI2I9+jKRVkZ5h8VQ0=', 'Apprenant');

-- 2. FORMATIONS: 2 formations
INSERT INTO Formation (Titre, Description, DateDebut, DateFin, Status) VALUES
('ASP.NET Core - Niveau Intermédiaire', 'Formation complète sur ASP.NET Core avec bonnes pratiques', '2026-05-01', '2026-06-30', 'En cours'),
('Base de données SQL Server', 'Maîtriser les concepts avancés de SQL Server', '2026-05-15', '2026-07-15', 'Planifiée');

-- 3. MODULES: 4 modules (2 par formation)
INSERT INTO Module (Nom, FormationId, FormateurId, Description) VALUES
('MVC et Routing', 1, 2, 'Les fondamentaux du pattern MVC'),
('Entity Framework & ADO.NET', 1, 2, 'Accès aux données avec EF et ADO.NET'),
('Conception de schémas', 2, 3, 'Conception optimale des bases de données'),
('Optimisation et performances', 2, 3, 'Techniques d''optimisation SQL');

-- 4. SEANCES: 10 sessions spread over May/June 2026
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

-- 5. EXAMENS: 4 exams
INSERT INTO Examen (ModuleId, Date, Type, Titre, Duree) VALUES
(1, '2026-06-15 14:00', 'QCM', 'QCM MVC', 60),
(1, '2026-06-17 15:00', 'TP', 'TP MVC - Application web', 120),
(2, '2026-06-20 14:00', 'QCM', 'QCM ADO.NET', 60),
(3, '2026-06-22 09:00', 'Oral', 'Oral - Conception base de données', 30);

-- 6. INSCRIPTIONS: 5 students in both formations
INSERT INTO Inscription (FormationId, ApprenantId, Statut) VALUES
(1, 4, 'Validée'), (1, 5, 'Validée'), (1, 6, 'Validée'), (1, 7, 'Validée'), (1, 8, 'Validée'),
(2, 4, 'Validée'), (2, 5, 'En attente'), (2, 6, 'Validée'), (2, 7, 'Validée'), (2, 8, 'Validée');

-- 7. ABSENCES: Sample absences
INSERT INTO Absence (SeanceId, ApprenantId, Justifiee, Motif) VALUES
(1, 4, 0, NULL),
(2, 5, 1, 'Maladie'),
(3, 6, 0, NULL),
(4, 4, 1, 'Raison personnelle'),
(5, 7, 0, NULL);

-- 8. NOTES: Sample grades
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

-- Create indexes for better performance
CREATE INDEX idx_Module_FormationId ON Module(FormationId);
CREATE INDEX idx_Module_FormateurId ON Module(FormateurId);
CREATE INDEX idx_Seance_ModuleId ON Seance(ModuleId);
CREATE INDEX idx_Seance_Date ON Seance(Date);
CREATE INDEX idx_Examen_ModuleId ON Examen(ModuleId);
CREATE INDEX idx_Note_ExamenId ON Note(ExamenId);
CREATE INDEX idx_Note_ApprenantId ON Note(ApprenantId);
CREATE INDEX idx_Inscription_FormationId ON Inscription(FormationId);
CREATE INDEX idx_Inscription_ApprenantId ON Inscription(ApprenantId);
CREATE INDEX idx_Absence_SeanceId ON Absence(SeanceId);
CREATE INDEX idx_Absence_ApprenantId ON Absence(ApprenantId);

GO

-- Verification: List all tables and data counts
SELECT 
    'Utilisateur' AS TableName, COUNT(*) AS RecordCount FROM Utilisateur
UNION ALL
SELECT 'Formation', COUNT(*) FROM Formation
UNION ALL
SELECT 'Module', COUNT(*) FROM Module
UNION ALL
SELECT 'Seance', COUNT(*) FROM Seance
UNION ALL
SELECT 'Examen', COUNT(*) FROM Examen
UNION ALL
SELECT 'Inscription', COUNT(*) FROM Inscription
UNION ALL
SELECT 'Absence', COUNT(*) FROM Absence
UNION ALL
SELECT 'Note', COUNT(*) FROM Note
ORDER BY TableName;
