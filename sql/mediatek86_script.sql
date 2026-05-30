CREATE DATABASE mediatek86;
USE mediatek86;

-- creation du compte
CREATE USER 'mediatek86user'@'localhost' IDENTIFIED BY 'Mediatek86!';
GRANT ALL PRIVILEGES ON mediatek86.* TO 'mediatek86user'@'localhost';
FLUSH PRIVILEGES;


-- table service
CREATE TABLE service (
  idservice int(11) NOT NULL AUTO_INCREMENT,
  nom varchar(50) NOT NULL,
  PRIMARY KEY (idservice)
) ENGINE=InnoDB;

-- table motif
CREATE TABLE motif (
  idmotif int(11) NOT NULL AUTO_INCREMENT,
  libelle varchar(100) NOT NULL,
  PRIMARY KEY (idmotif)
) ENGINE=InnoDB;

-- table personnel avec la cle etrangere
CREATE TABLE personnel (
  idpersonnel int(11) NOT NULL AUTO_INCREMENT,
  nom varchar(50) NOT NULL,
  prenom varchar(50) NOT NULL,
  tel varchar(15) DEFAULT NULL,
  mail varchar(100) DEFAULT NULL,
  idservice int(11) NOT NULL,
  PRIMARY KEY (idpersonnel),
  FOREIGN KEY (idservice) REFERENCES service (idservice)
) ENGINE=InnoDB;

-- table absence
CREATE TABLE absence (
  idabsence int(11) NOT NULL AUTO_INCREMENT,
  datedebut datetime NOT NULL,
  datefin datetime NOT NULL,
  idpersonnel int(11) NOT NULL,
  idmotif int(11) NOT NULL,
  PRIMARY KEY (idabsence),
  FOREIGN KEY (idmotif) REFERENCES motif (idmotif),
  FOREIGN KEY (idpersonnel) REFERENCES personnel (idpersonnel) ON DELETE CASCADE
) ENGINE=InnoDB;

-- table responsable (pour se connecter à l'application)
CREATE TABLE responsable (
  login varchar(64) NOT NULL,
  pwd varchar(64) NOT NULL
) ENGINE=InnoDB;


-- donnees de test --

-- admin
INSERT INTO responsable (login, pwd) VALUES
('admin', SHA2('admin123', 256));

-- services
INSERT INTO service (idservice, nom) VALUES
(1, 'Administratif'),
(2, 'Médiation culturelle'),
(3, 'Prêt');

-- motifs
INSERT INTO motif (idmotif, libelle) VALUES
(1, 'Vacances'),
(2, 'Maladie'),
(3, 'Motif familial'),
(4, 'Congé parental');

-- on ajoute quelques personnes
INSERT INTO personnel (idpersonnel, nom, prenom, tel, mail, idservice) VALUES
(1, 'Martin', 'Paul', '0601020304', 'pmartin@mediatek86.fr', 1),
(2, 'Dubois', 'Marie', '0612345678', 'mdubois@mediatek86.fr', 2),
(3, 'Leroux', 'Jean', '0698765432', 'jleroux@mediatek86.fr', 3),
(4, 'Blanc', 'Sophie', '0711223344', 'sblanc@mediatek86.fr', 3),
(5, 'Petit', 'Luc', '0755667788', 'lpetit@mediatek86.fr', 2),
(6, 'Roux', 'Emma', '0611121314', 'eroux@mediatek86.fr', 1),
(7, 'Garnier', 'Thomas', '0688997766', 'tgarnier@mediatek86.fr', 3),
(8, 'Dupont', 'Alice', '0722334455', 'adupont@mediatek86.fr', 2),
(9, 'Moreau', 'Lucas', '0633445566', 'lmoreau@mediatek86.fr', 3),
(10, 'Lefevre', 'Julie', '0744556677', 'jlefevre@mediatek86.fr', 1);

-- on ajoute quelques absences
INSERT INTO absence (idabsence, datedebut, datefin, idpersonnel, idmotif) VALUES
(1, '2025-07-01 08:00:00', '2025-07-15 18:00:00', 1, 1),
(2, '2025-08-01 08:00:00', '2025-08-20 18:00:00', 2, 1),
(3, '2025-09-10 08:00:00', '2025-09-12 18:00:00', 3, 2),
(4, '2025-10-05 08:00:00', '2025-10-06 18:00:00', 4, 3),
(5, '2025-12-20 08:00:00', '2026-01-02 18:00:00', 5, 1),
(6, '2025-06-15 08:00:00', '2025-06-16 18:00:00', 6, 2),
(7, '2025-11-01 08:00:00', '2026-05-01 18:00:00', 7, 4),
(8, '2025-05-10 08:00:00', '2025-05-15 18:00:00', 8, 1),
(9, '2025-04-20 08:00:00', '2025-04-22 18:00:00', 9, 2),
(10, '2025-03-01 08:00:00', '2025-03-05 18:00:00', 10, 1),
(11, '2025-07-16 08:00:00', '2025-07-30 18:00:00', 3, 1),
(12, '2025-08-21 08:00:00', '2025-09-05 18:00:00', 4, 1),
(13, '2025-01-15 08:00:00', '2025-01-16 18:00:00', 5, 2),
(14, '2025-02-10 08:00:00', '2025-02-12 18:00:00', 1, 3),
(15, '2025-12-24 08:00:00', '2025-12-31 18:00:00', 2, 1);
