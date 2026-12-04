// Chargement du fichier de configuration
import 'dotenv/config'

// Importations générales du projet
import express, { json } from 'express'
import cors from 'cors'
import helmet from 'helmet'
import compression from 'compression';
import { engine } from 'express-handlebars';
import { addProduit, getProduits, changePromotion, deleteProduit } from './model/produit.js';
import { produitValide, idProduitValide} from './middlewares/validation.js';
// Création du serveur
const app = express();

// Initialisation des engins
app.engine('handlebars', engine());
app.set('view engine', 'handlebars');

// Ajout des middlewares
app.use(helmet());
app.use(cors());
app.use(compression());
app.use(json());
app.use(express.static('public'));

// Programmation des routes de rendu

app.get('/', async (request, response) => {
    const produits = await getProduits();

    response.status(200).render('home', {
        title: 'Inventaire de l’entrepôt',
        styles: [],
        scripts: ['/js/home.js'],
        produits: produits
    });
});
// Active ou désactive la promotion d'un produit
// Programmation des routes
app.patch('/api/produits',idProduitValide, async (request, response) => {
    await changePromotion(request.body.idProduit);

    response.status(200).end();
});


app.post('/api/produits', produitValide, async (request, response) => {
    const idProduit = await addProduit(
        request.body.nom,
        request.body.categorie,
        request.body.prix,
        request.body.quantite
    );

    response.status(201).json({ id_produit: idProduit });
});
// Supprime un produit
app.delete('/api/produits',idProduitValide, async (request, response) => {
    await deleteProduit(request.body.idProduit);

    response.status(200).end();
});


// Démarrage du serveur
app.listen(process.env.PORT);
console.log('Serveur démarré:');
console.log('http://localhost:' + process.env.PORT);