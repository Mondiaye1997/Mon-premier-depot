import {
    isNomValide,
    isCategorieValide,
    isPrixValide,
    isQuantiteValide
} from './validation.js';

console.log('home.js chargé');
const formulaire = document.querySelector('#form-produit');
const nom = document.querySelector('#nom');
const categorie = document.querySelector('#categorie');
const prix = document.querySelector('#prix');
const quantite = document.querySelector('#quantite');



const listeProduits = document.querySelector('#liste-produits');
const champErreur = document.querySelector('#champ-erreur');
function addProduitClient(idProduit, nom, categorie, prix, quantite) {
    const li = document.createElement('li');

    const contenu = document.createTextNode(
        nom + ' — ' + categorie +
        ' — Prix : ' + prix +
        ' — Quantité : ' + quantite + ' '
    );

    li.append(contenu);

    const label = document.createElement('label');

    const checkbox = document.createElement('input');
    checkbox.type = 'checkbox';
    checkbox.checked = false;
    checkbox.dataset.idProduit = idProduit;
    checkbox.addEventListener('change', changePromotionServeur);

    label.append(checkbox);
    label.append(document.createTextNode(' En promotion'));

    li.append(label);
    const bouton = document.createElement('button');
bouton.type = 'button';
bouton.textContent = 'Supprimer';
bouton.dataset.idProduit = idProduit;
bouton.addEventListener('click', deleteProduitServeur);

li.append(bouton);
    listeProduits.append(li);
}
formulaire.addEventListener('submit', async (event) => {
    event.preventDefault();

    const data = {
        nom: nom.value,
        categorie: categorie.value,
        prix: Number(prix.value),
        quantite: Number(quantite.value)
    };
// Efface le précédent message d'erreur
champErreur.innerText = '';

if (!isNomValide(data.nom)) {
    champErreur.innerText = 'Le nom du produit est obligatoire.';
    return;
}

if (!isCategorieValide(data.categorie)) {
    champErreur.innerText = 'La catégorie est obligatoire.';
    return;
}

if (prix.value.trim() === '' || !isPrixValide(data.prix)) {
    champErreur.innerText = 'Le prix doit être un nombre supérieur ou égal à 0.';
    return;
}

if (quantite.value.trim() === '' || !isQuantiteValide(data.quantite)) {
    champErreur.innerText = 'La quantité doit être un entier supérieur ou égal à 0.';
    return;
}
    const response = await fetch('/api/produits', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });

    if (response.ok) {
        const produit = await response.json();
        console.log('Produit ajouté, identifiant :', produit.id_produit);
     addProduitClient(
    produit.id_produit,
    data.nom,
    data.categorie,
    data.prix,
    data.quantite
);
        formulaire.reset();
    }
    else {
        console.log("L'ajout du produit a échoué.");
    }
});
// Envoie le changement de promotion au serveur
async function changePromotionServeur(event) {
    const data = {
        idProduit:Number( event.currentTarget.dataset.idProduit)
    };

    const response = await fetch('/api/produits', {
        method: 'PATCH',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });
if (!response.ok) {
    console.log('La modification de la promotion a échoué.');
}
}
// Relie les cases de promotion à la fonction d'envoi
const casesPromotion = document.querySelectorAll('.promotion');

for (let i = 0; i < casesPromotion.length; i++) {
    casesPromotion[i].addEventListener('change', changePromotionServeur);
}
// Supprime le produit sur le serveur, puis dans la page
async function deleteProduitServeur(event) {
    const bouton = event.currentTarget;
    const li = bouton.parentElement;

    const data = {
        idProduit:Number( bouton.dataset.idProduit)
    };

    const response = await fetch('/api/produits', {
        method: 'DELETE',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });

    if (response.ok) {
        li.remove();
    }
    else {
        console.log('La suppression du produit a échoué.');
    }
}
// Relie les boutons Supprimer à la fonction d'envoi
const boutonsSupprimer = document.querySelectorAll('.supprimer');

for (let i = 0; i < boutonsSupprimer.length; i++) {
    boutonsSupprimer[i].addEventListener('click', deleteProduitServeur);
}