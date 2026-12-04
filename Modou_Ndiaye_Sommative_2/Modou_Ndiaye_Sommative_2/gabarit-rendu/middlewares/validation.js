import {
    isNomValide,
    isCategorieValide,
    isPrixValide,
    isQuantiteValide,
    isIdProduitValide
} from '../public/js/validation.js';

// Vérifie les données avant l'ajout d'un produit
export function produitValide(request, response, next) {
    if (
        isNomValide(request.body.nom) &&
        isCategorieValide(request.body.categorie) &&
        isPrixValide(request.body.prix) &&
        isQuantiteValide(request.body.quantite)
    ) {
        return next();
    }

    response.status(400).end();
}
// Vérifie l'identifiant avant une modification ou une suppression
export function idProduitValide(request, response, next) {
    if (isIdProduitValide(request.body.idProduit)) {
        return next();
    }

    response.status(400).end();
}