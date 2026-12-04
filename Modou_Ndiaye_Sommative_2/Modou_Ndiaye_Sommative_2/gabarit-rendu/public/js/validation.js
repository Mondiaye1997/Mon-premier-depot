// Vérifie que le nom est un texte non vide
export function isNomValide(nom) {
    return typeof nom === 'string' &&
        nom.trim().length > 0;
}

// Vérifie que la catégorie est un texte non vide
export function isCategorieValide(categorie) {
    return typeof categorie === 'string' &&
        categorie.trim().length > 0;
}
// Vérifie que le prix est un nombre supérieur ou égal à 0
export function isPrixValide(prix) {
    return typeof prix === 'number' &&
        prix >= 0;
}

// Vérifie que la quantité est un entier supérieur ou égal à 0
export function isQuantiteValide(quantite) {
    return typeof quantite === 'number' &&
        Number.isInteger(quantite) &&
        quantite >= 0;
}
// Vérifie que l'identifiant est un entier strictement positif
export function isIdProduitValide(idProduit) {
    return typeof idProduit === 'number' &&
        Number.isInteger(idProduit) &&
        idProduit > 0;
}