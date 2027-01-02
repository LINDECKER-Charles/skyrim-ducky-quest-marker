# Décisions de conception

Ce qui a été décidé, par qui et pourquoi. Une entrée ajoutée ne se réécrit pas : une décision qui change en reçoit une
nouvelle.

## Demandé par le mainteneur (2027-01-01)

- Suivre la position des canards de World of Ducky par des marqueurs **et de vraies quêtes**, sur le modèle de
  Skyshards Quest Markers.
- **Plusieurs quêtes de quatre canards, groupées par thème**, parce qu'il y en a beaucoup. Le nombre est donné en
  exemple.
- Un MCM pour **cocher les quêtes à afficher**, avec un **mode sans quête**.
- Reprendre les textes de la version de World of Ducky **installée**, comme pour Skyshards.
- Une **option, désactivée par défaut**, pour que les canards ne soient plus verrouillés dans l'inventaire.

### Publication (2027-01-01)

- Publier d'abord une **0.1.0 sur GitHub**. Elle deviendra la **1.0.0 une fois testée en jeu et validée**.
- La page Nexus attendra, beaucoup plus tard.

### Passage en 1.0.0 (2027-01-02)

- Mod validé en jeu : il peut passer en **1.0.0**.

## Choix de réalisation

Faits pendant le développement pour répondre à ces demandes. Ils n'ont pas été arbitrés par le mainteneur et restent
ouverts.

| Choix | Raison |
|---|---|
| Les 11 thèmes, la répartition et les textes des quêtes | 44 = 11 × 4. Les thèmes suivent le nom et l'apparence des canards, pas leur position. |
| Aucune quête cochée au départ, un message renvoie au menu | 44 marqueurs d'un coup est ce que fait déjà World of Ducky. Le choix revient au joueur. |
| Le mode sans quête est un interrupteur général qui garde les cases cochées | Le remettre rend l'affichage précédent. Le compte continue. |
| Option en plus : masquer les marqueurs de la quête d'origine | Elle marque les 44 canards à la fois : sans cette option, cocher une seule de nos quêtes ne change rien à la carte. |
| Page listant les canards et leurs lieux | Sert au mode sans quête. |
| Les noms des canards et des lieux passent par des alias, pas par du texte | Ils suivent la traduction installée sans reconstruire le mod. |
| Aucun enregistrement de World of Ducky remplacé | Compatible avec ses mises à jour, ses traductions et ses patchs. Contrepartie : le verrou se lève par script. |
| SKSE et SkyUI obligatoires | Le choix des quêtes est le cœur du mod. `GetName`, de SKSE, donne au menu les noms installés. |
| Un canard laissé quelque part n'est reverrouillé qu'une fois ramassé | Remplir son alias sur place lui rendrait le marqueur d'origine. Trouvé à la relecture des scripts. |
| Masquer les marqueurs d'origine retire la quête de World of Ducky du journal | Le journal ne liste que les quêtes qui ont un objectif affiché. Si l'option est encore active au dernier canard, cette quête n'apparaît jamais parmi les terminées. Le menu le signale. |
| Aides du menu tenues en deux lignes | La zone d'aide de SkyUI fait 630 px de large. |
| Ducky est annoncé près de Rivebois | Il est aux pierres gardiennes, pour lesquelles le jeu n'a aucun lieu utilisable. De même, les canards des quais de Vendeaume sont annoncés près de la ville, pas de la ferme voisine. Le marqueur, lui, suit le canard. |

Les lieux sont dans les propriétés d'un script, donc figés dans les sauvegardes à partir de la première version publiée.

## Alternatives écartées

- **Une quête par lieu ou par châtellerie** : plus simple à suivre sur la carte, mais la demande parle de thèmes.
- **Modifier les alias de la quête d'origine dans le plugin** pour lever le verrou : conflit avec tout autre patch, et
  sans effet sur une quête déjà lancée dans une sauvegarde.
- **Lire World of Ducky à la construction pour figer ses textes**, comme pour Skyshards : il aurait fallu une archive
  par traduction.

## Essais en jeu

La liste complète est dans [nexus/README.md](nexus/README.md) ; seuls les points rapportés ci-dessous y sont cochés. Les
contrôles de `docs/verification.md` portent sur les fichiers.

### 0.1.0, partie en cours (rapporté le 2027-01-02)

- Constaté par le mainteneur : les quêtes s'affichent ; le menu annonce trois canards trouvés, et ce sont les bons. Il
  voulait vérifier que les canards déjà ramassés comptent même sortis de l'inventaire.
- Relevé dans sa dernière sauvegarde, du 2027-01-01 à 17:22, antérieure à l'installation : le compteur de World of Ducky
  vaut 3, et les trois repères modifiés sont ceux de Ducky (Rivebois), Richy (Palais bleu) et Helsy (Hall of the
  Vigilant). Le compte suit donc l'état de World of Ducky, pas seulement l'inventaire.
