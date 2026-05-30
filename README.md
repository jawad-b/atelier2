# Projet MediaTek86

Projet de gestion du personnel et des absences pour le réseau de médiathèques MediaTek86.
Réalisé pour l'ESN InfoTech Services 86 dans le cadre de mon BTS SIO SLAM.

## C'est quoi ?
L'application permet de gérer les employés des médiathèques et leurs absences. 
Le but principal étant d'éviter que les dates d'absences se chevauchent pour une même personne. 
On peut ajouter, modifier ou supprimer du personnel et des absences.

## Modèle de données (MCD)
![mcd](mcd.jpg)

## Screenshots

L'authentification :
![login](auth.png)

La partie pour gérer le personnel :
![personnel](personnel.png)

La partie pour les absences :
![absences](absences.png)

## Structure
Le code est fait en C# avec Windows Forms, et j'ai utilisé l'architecture MVC pour la séparation.
- **vue** : les formulaires windows
- **controleur** : fait le lien entre la vue et la bdd, c'est où je vérifie les chevauchements
- **modele** : les classes métiers (Personnel, Absence...)
- **dal** : AccesDonnees pour faire les requêtes SQL
- **connexion** : la classe ConnexionBdd (en mode singleton) pour se connecter à mysql

## Etapes pour lancer le projet
1. Importer le fichier `sql/mediatek86_script.sql` dans phpMyAdmin par exemple.
2. Ouvrir la solution `MediaTek86.sln` dans Visual Studio.
3. Lancer l'application.
4. Pour se connecter -> user: `admin` pass: `admin123`.
