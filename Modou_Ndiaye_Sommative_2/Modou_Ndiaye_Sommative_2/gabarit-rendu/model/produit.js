// Permet d'utiliser la connexion à la base de données exportée par db.js
import { db } from '../db/db.js';  

export async function addProduit(nom, categorie, prix, quantite) {
    const resultat = await db.run(
        `INSERT INTO produit (nom, categorie, prix, quantite, en_promotion)
        VALUES (?, ?, ?, ?, ?);`,
        [nom, categorie, prix, quantite, 0]
    );

    return resultat.lastID;
}
export async function getProduits() {
    const produits = await db.all(`SELECT * FROM produit`);

    return produits;
}

/**
 * Active ou désactive la promotion d'un produit.
 * @param {number} idProduit Identifiant du produit à modifier.
 */
export async function changePromotion(idProduit) {
    await db.run(
        `UPDATE produit
        SET en_promotion = NOT en_promotion
        WHERE id_produit = ?`,
        [idProduit]
    );
}
/**
 * Supprime un produit de la base de données.
 * @param {number} idProduit Identifiant du produit à supprimer.
 */
export async function deleteProduit(idProduit) {
    await db.run(
        `DELETE FROM produit
        WHERE id_produit = ?`,
        [idProduit]
    );
}