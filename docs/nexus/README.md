# Publication sur Nexus Mods

La page existe en brouillon, non publiée : <https://www.nexusmods.com/skyrimspecialedition/mods/207227>. Ce dossier
tient ce qui va dans chaque champ du formulaire.

| Fichier | Champ Nexus |
|---|---|
| `summary.txt` | *Brief overview* (350 caractères au plus) |
| `description.bbcode` | *Description*, éditeur en BBCode |
| `file-description.txt` | Description du fichier (255 caractères au plus) |
| `requirements.md` | Prérequis, catégorie, tags |
| `permissions.md` | *Permissions & credits* |
| `../../.github/CHANGELOG.md` | *Changelogs* |
| `../images/*.png` | *Images*, couverture `nexus-cover.png` |

Les `illustration-*.png` sont des maquettes, pas des captures : le dire en légende, et les remplacer par des captures
prises en jeu.

## Avant la première publication

La 0.1.0 et la 1.0.0 ne sont publiées que sur GitHub. La page Nexus reste à publier, avec la 1.0.0 ou une version
suivante.

1. Refaire `illustration-mcm.png`, dont la ligne « Version » affiche encore `0.1.0`.
2. Sur le brouillon, remplacer l'archive par celle **de la dernière release GitHub**, et remplir la déclaration de contenu
   du formulaire, exacte et complète. Publier.
3. Reporter l'adresse de la page et les identifiants dans `release/nexus.json`, poser le secret `NEXUS_API_KEY` dans
   l'environnement `nexus-mods`, puis la variable `NEXUS_PUBLISH=true` : les versions suivantes partent seules.

## Essai en jeu

Cochés : les points rapportés par le mainteneur ([DESIGN.md](../DESIGN.md)). Les autres n'ont pas de compte rendu.

- [ ] Partie sans canard : le message d'accueil s'affiche, le menu s'ouvre, les deux pages sont remplies.
- [ ] Cocher une quête : elle entre au journal, ses quatre noms de canards et de lieux s'affichent, quatre marqueurs.
- [ ] Ramasser un canard : objectif terminé, marqueur retiré, World of Ducky le compte aussi.
- [ ] Décocher la quête, puis la recocher : elle quitte le journal, revient, garde le canard trouvé.
- [ ] Mode sans quête, puis retour : mêmes quêtes qu'avant.
- [ ] Canards retirables : poser un canard, désactiver l'option, le ramasser : il est de nouveau verrouillé.
- [ ] Canards retirables, puis désactiver l'option avec des canards dans l'inventaire : impossible de les poser.
- [ ] Premier canard de la partie avec les deux options déjà cochées : elles s'appliquent en quelques secondes.
- [ ] « Afficher toutes les quêtes » : la file de messages à l'écran reste supportable.
- [ ] Nouvelle partie : le message d'accueil attend la fin de l'introduction.
- [ ] Marqueurs d'origine masqués, puis remis.
- [x] Sauvegarde qui a déjà des canards : le compte du menu est celui de World of Ducky.
- [ ] Finir une quête (console : `player.moveto <référence du canard>` pour aller vite) : elle passe dans les quêtes
  terminées.
- [ ] Jeu en français : textes, accents, noms.
