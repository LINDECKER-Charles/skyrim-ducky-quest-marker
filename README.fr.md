<p align="center"><img src="docs/images/banner.png" alt="Ducky Quest Markers : des quêtes et des marqueurs pour les 44 canards de World of Ducky" width="100%"></p>

# <img src="docs/images/logo.png" alt="" width="48" align="top"> Ducky Quest Markers

[English](README.md) | **Français**

[![Licence : GPL-3.0-or-later](https://img.shields.io/badge/licence-GPL--3.0--or--later-blue.svg)](LICENSE)

Des quêtes de journal pour [World of Ducky](https://www.nexusmods.com/skyrimspecialedition/mods/144138) de treboy, sur
Skyrim Special Edition. Les 44 canards à collectionner sont répartis en 11 quêtes de 4 canards, par thème. Cochez une
quête dans le menu : elle entre dans votre journal, avec un marqueur sur la carte et la boussole pour chaque canard
encore à trouver.

> **Version 0.1.0, pas encore testée en jeu.** Ses fichiers sont contrôlés, son comportement en partie ne l'est pas.
> Gardez une sauvegarde d'avant l'installation. La version 1.0.0 suivra ces essais.

## Fonctionnalités

- 11 quêtes de 4 canards, affichées ou masquées une par une.
- Un objectif et un marqueur par canard. Les deux partent dès que vous ramassez le canard.
- Mode sans quête : un interrupteur retire du journal les quêtes de ce mod encore en cours. Les canards restent
  comptés.
- Une page qui liste les 44 canards, chacun avec le lieu où il attend ou *Trouvé*.
- Option, désactivée par défaut : les canards collectés peuvent quitter l'inventaire.
- Option, désactivée par défaut : masquer les marqueurs de la quête de World of Ducky, qui montre tous les canards à la
  fois.
- Fonctionne sur une partie en cours : les canards déjà collectés sont reconnus.

<p align="center"><img src="docs/images/ducks-by-quest.png" alt="Les 11 quêtes et leurs quatre canards" width="100%"></p>

## Prérequis

- Skyrim Special Edition ou Anniversary Edition.
- [World of Ducky](https://www.nexusmods.com/skyrimspecialedition/mods/144138).
- [SKSE64](https://www.nexusmods.com/skyrimspecialedition/mods/30379) et
  [SkyUI](https://www.nexusmods.com/skyrimspecialedition/mods/12604).

Le plugin est léger (drapeau ESL) : il n'occupe pas d'emplacement de plugin ordinaire.

## Installation

1. Installez World of Ducky, puis l'archive de la [dernière version](https://github.com/LINDECKER-Charles/skyrim-ducky-quest-marker/releases/latest),
   avec MO2 ou Vortex.
2. Activez `DuckyQuestMarkers.esp` et chargez-le **après** `World of Ducky.esp`, son master. LOOT le place ainsi.
3. En jeu, ouvrez le menu de configuration des mods, **Ducky Quest Markers**, et cochez les quêtes voulues.

Aucune quête n'est cochée au départ. Quelques secondes après le premier chargement, ou dès que l'introduction d'une
nouvelle partie vous rend les commandes, un message renvoie au menu.

## Le menu

Les changements s'appliquent à la fermeture du menu. Ils sont enregistrés avec la partie.

| Page Quêtes | Effet |
|---|---|
| Quêtes et marqueurs | Activé par défaut. Désactivé : mode sans quête, les quêtes de ce mod encore en cours quittent le journal. Vos choix sont gardés. |
| Afficher toutes les quêtes, Masquer toutes les quêtes | Coche ou décoche les 11 quêtes. |
| Canards trouvés retirables | Désactivé par défaut. World of Ducky verrouille les canards dans l'inventaire tant qu'ils ne sont pas tous trouvés. Activé : posez, rangez ou exposez ceux que vous avez. Désactivé de nouveau : ceux que vous portez sont reverrouillés, les autres quand vous les ramassez. |
| Masquer les marqueurs d'origine | Désactivé par défaut. Retire du journal la quête de World of Ducky : seules les quêtes cochées ici affichent des marqueurs. |
| Quêtes affichées | Une case par quête, avec son compte. Une quête finie indique *Terminée*. |

La page **Canards** liste les 44 canards par quête. Un canard encore à trouver indique le lieu où il attend, ou un lieu
connu à proximité.

## Langues

- Les noms des canards viennent du World of Ducky installé, traduction comprise.
- Les noms des lieux viennent du jeu, dans sa langue.
- Les textes de ce mod sont en anglais et en français. Les autres langues du jeu reçoivent l'anglais.

Pour en ajouter une : [CONTRIBUTING](.github/CONTRIBUTING.md) (en anglais).

## Compatibilité

- **World of Ducky n'est pas modifié** : aucun de ses enregistrements, ni de ceux du jeu, n'est remplacé. Son compte et
  ses récompenses restent les siens.
- **Les traductions de World of Ducky** sont compatibles tant qu'elles gardent ses FormID.
- **Mods qui remplacent sa quête** (le patch « Remix » pour Legacy of the Dragonborn) : un canard compte alors comme
  trouvé une fois passé par votre inventaire. Non testé en jeu.

## Limites

- La boussole affiche au plus 16 marqueurs de quête à la fois, une limite du moteur ; la carte les montre tous. Quatre
  quêtes à la fois tiennent.
- Un canard collecté puis perdu avant l'installation de ce mod peut compter comme à trouver si un autre mod a désactivé
  les marqueurs de World of Ducky.
- Tant que *Masquer les marqueurs d'origine* est activé, la quête de World of Ducky n'est pas dans le journal. S'il l'est
  encore au dernier canard, elle n'apparaîtra pas parmi les quêtes terminées. La collection et ses récompenses ne
  changent pas.
- Comme pour tout mod à scripts, la désinstallation en cours de partie est déconseillée. Si vous le faites, désactivez
  d'abord *Canards trouvés retirables*.

## En cas de problème

1. Le menu dit qu'il compte les canards : fermez-le et revenez quelques secondes plus tard.
2. Une quête est cochée mais sans marqueur : ouvrez le journal et vérifiez que la quête est active.
3. Le menu n'apparaît pas : SkyUI ou SKSE ne tourne pas.
4. Sinon, [ouvrez un ticket](https://github.com/LINDECKER-Charles/skyrim-ducky-quest-marker/issues/new/choose) avec les
   lignes de votre journal Papyrus qui contiennent `DuckyQM`.

## Fonctionnement

Le plugin ajoute 13 quêtes et un message, générés par un programme C# bâti sur
[Mutagen](https://github.com/Mutagen-Modding/Mutagen) à partir de [`data/ducks.csv`](data/ducks.csv) et de
[`data/texts/`](data/texts), puis contrôlés contre le World of Ducky installé avant leur publication dans `dist/`. Les
quatre scripts Papyrus sont dans [`src/Papyrus`](src/Papyrus). Détails : [docs/TECHNICAL.md](docs/TECHNICAL.md) (en
anglais).

## Licence et crédits

[GPL-3.0-or-later](LICENSE) pour ce dépôt. World of Ducky est l'œuvre de treboy ; aucun de ses fichiers n'est ici. Les
images montrent du contenu de Skyrim, de World of Ducky et des auteurs de ses modèles : il reste le leur, voir
[docs/images/CREDITS.md](docs/images/CREDITS.md).
