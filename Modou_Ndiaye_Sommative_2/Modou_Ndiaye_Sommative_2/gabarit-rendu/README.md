# Inventaire de l’entrepôt

## Sujet choisi

Sujet B : Inventaire de boutique.

L’application permet d’afficher, d’ajouter et de supprimer des produits,
ainsi que d’activer ou de désactiver leur promotion.

## Démarrage

1. Ouvrir un terminal dans le dossier contenant package.json.
2. Installer les dépendances : npm i
3. Démarrer le serveur : npm run dev
4. Ouvrir http://localhost:5000 dans le navigateur.

## Configuration

Le fichier .env contient :

PORT=5000
DB_FILE=./db/entrepot.db

Si la base de données n’existe pas, elle est créée automatiquement
avec trois produits de départ.