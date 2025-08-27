# Projet de Tests Unitaires - C# / MSTest / Moq
Ce dépôt contient une suite de tests unitaires développée en **C#** à l’aide du framework **MSTest** et de la bibliothèque de moquage **Moq**.
Il est conçu pour valider le bon fonctionnement des composants d’un projet principal externe, en vérifiant leur comportement dans différents scénarios.
## Stack technique
 - **Langage** : C#
 - **Framework de test** : [MSTest](https://learn.microsoft.com/fr-fr/dotnet/core/testing/unit-testing-mstest-intro)
- **Bibliothèque de moquage**  :  [Moq](https://github.com/devlooped/moq)
## Prérequis
Avant de commencer, assurez-vous d’avoir les éléments suivants installés sur votre machine :
 - [.NET SDK](https://dotnet.microsoft.com/download)
 - Accès au projet principal à tester (le projet de test nécessite une référence vers `https://github.com/MickaelGP/Projet_Back_OnWay`)

## Installation
Suivez les étapes ci-dessous pour installer et exécuter l’application localement :

1.  Cloner le dépôt :
```bash
git clone https://github.com/MickaelGP/Projet_Back_OnWay_Test_Unitaire
cd Projet_Back_OnWay_Test_Unitaire
```
2. Ajout de la référence au projet principal.
```bash
   dotnet add reference ../Chemin/vers/ProjetPrincipal/ProjetPrincipal.csproj
```
3. Lancer les tests
```bash
dotnet test
```
## Structure des tests
- **Tests unitaires** : Tests  vérifiant des fonctionnalités isolées.
- **Utilisation de Moq** : Permet de simuler les dépendances pour tester les composants en isolation.

## Auteur
- MickaelGP - https://github.com/MickaelGP

