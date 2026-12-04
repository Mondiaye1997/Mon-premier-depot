import { open } from 'sqlite';
import sqlite3 from 'sqlite3';
import { existsSync } from 'node:fs';

// Vérifie si le fichier de base de données est 
// nouveau (n'existe pas encore)
const IS_NEW = !existsSync(process.env.DB_FILE);

// Connexion à la base de données. Vous devez 
// spécifier le nom du fichier de base de données 
// dans le fichier .env
let db = await open({
    filename: process.env.DB_FILE,
    driver: sqlite3.Database
});

// Création de la table si elle n'existe pas, on 
// peut écrire du code SQL pour initialiser les 
// tables et données dans la fonction exec()
if(IS_NEW) {
    await db.exec(`
        PRAGMA foreign_keys = ON;

        CREATE TABLE produit(
            id_produit INTEGER PRIMARY KEY,
            nom TEXT NOT NULL,
            categorie TEXT NOT NULL,
            prix REAL NOT NULL,
            quantite INTEGER NOT NULL,
            en_promotion INTEGER NOT NULL
        );
    `);
        // Ajout de trois produits de départ avec des valeurs d'exemple
    await db.run(
        `INSERT INTO produit (nom, categorie, prix, quantite, en_promotion)
        VALUES (?, ?, ?, ?, ?)`,
        ['Oignon', 'Légumes', 13500, 1200, 0]
    );

    await db.run(
        `INSERT INTO produit (nom, categorie, prix, quantite, en_promotion)
        VALUES (?, ?, ?, ?, ?)`,
        ['Ail', 'Légumes', 8500, 1000, 0]
    );

    await db.run(
        `INSERT INTO produit (nom, categorie, prix, quantite, en_promotion)
        VALUES (?, ?, ?, ?, ?)`,
        ['Petits pois', 'Légumes', 8500, 1500, 0]
    );
}

export { db }