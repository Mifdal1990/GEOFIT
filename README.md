\# GEOPILOT – Application de gestion RH et opérationnelle



\## Présentation



\*\*GEOPILOT\*\* est une application de bureau développée pour centraliser et faciliter la gestion des ressources humaines et des activités opérationnelles d'une entreprise.



Elle permet de gérer le pointage des employés, les congés, les projets, les activités et les opérations de facturation et de paie à travers une interface Windows Forms.



\## Fonctionnalités principales



\- \*\*Tableau de bord :\*\* suivi et consultation des informations principales.

\- \*\*Pointage :\*\* gestion du suivi des présences et des horaires.

\- \*\*Gestion des congés :\*\* demandes, validation et suivi des congés.

\- \*\*Ressources humaines :\*\* gestion des employés et des informations RH.

\- \*\*Projets :\*\* organisation et suivi des projets.

\- \*\*Activités :\*\* gestion et suivi des activités.

\- \*\*Facturation et paie :\*\* gestion des opérations de facturation et des éléments liés à la paie.



\## Technologies utilisées



\- VB.NET

\- .NET 10

\- Windows Forms

\- PostgreSQL

\- Npgsql

\- Newtonsoft.Json

\- MailKit

\- Visual Studio



\## Architecture



Application de bureau Windows Forms organisée autour de composants métier et d'une base de données PostgreSQL.



La connexion à la base de données est configurée à partir d'un fichier local `appsettings.json`, non inclus dans le dépôt pour protéger les informations sensibles.



\## Installation et configuration



\### Prérequis



\- Windows

\- .NET 10 SDK

\- PostgreSQL

\- Visual Studio avec la prise en charge de VB.NET et Windows Forms



\### Configuration



1\. Cloner le dépôt.

2\. Ouvrir `GEOFIT\_v5.slnx` dans Visual Studio.

3\. Créer un fichier `appsettings.json` dans le dossier `GEOFIT\_v5`, à partir de `GEOFIT\_v5/appsettings.example.json`.

4\. Renseigner les paramètres de connexion à PostgreSQL.

5\. Créer ou configurer la base de données `geofit`.

6\. Restaurer les packages NuGet et compiler le projet.



\## Configuration PostgreSQL



Le fichier local `appsettings.json` doit contenir une chaîne de connexion adaptée à votre environnement.



Ne publiez jamais vos mots de passe ou identifiants personnels.



\## Auteur



\*\*Mifdal Haytam\*\*



Développeur informatique junior



\## Licence



Projet à usage pédagogique et professionnel. Tous droits réservés, sauf indication contraire.



