# Décisions de conception

Ce qui a été décidé, par qui et pourquoi. Une entrée ajoutée ne se réécrit pas : une décision qui change en reçoit une
nouvelle.

## Demandé par le mainteneur (2027-01-01)

- Suivre la position des canards de World of Ducky par des marqueurs **et de vraies quêtes**, sur le modèle de
  Skyshards Quest Markers.
- **Plusieurs quêtes d'environ quatre canards, groupées par thème** : 44 canards dans une seule quête seraient
  illisibles.
- Un MCM pour **cocher les quêtes à afficher**, avec un **mode sans quête**.
- Reprendre les textes de la version de World of Ducky **installée**, comme pour Skyshards.
- Une **option, désactivée par défaut**, pour que les canards ne soient plus verrouillés dans l'inventaire.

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

## Alternatives écartées

- **Une quête par lieu ou par châtellerie** : plus simple à suivre sur la carte, mais la demande parle de thèmes.
- **Modifier les alias de la quête d'origine dans le plugin** pour lever le verrou : conflit avec tout autre patch, et
  sans effet sur une quête déjà lancée dans une sauvegarde.
- **Lire World of Ducky à la construction pour figer ses textes**, comme pour Skyshards : il aurait fallu une archive
  par traduction.

## Essais en jeu

Aucun à ce jour. Les contrôles de `docs/verification.md` portent sur les fichiers.
