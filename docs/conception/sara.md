# Conception — Sara

BF dont je suis responsable : [BF-11 — animation de vol](https://github.com/hindmn/420-250-Wanderbloom/issues/17), [BF-12 — particules à la collecte](https://github.com/hindmn/420-250-Wanderbloom/issues/18), [BF-13 — compteur de diamants](https://github.com/hindmn/420-250-Wanderbloom/issues/19), [BF-14 — son de collecte](https://github.com/hindmn/420-250-Wanderbloom/issues/20) et [BF-15 — poursuite du joueur](https://github.com/hindmn/420-250-Wanderbloom/issues/21).

## 1. Matrice CRUD de mes données

| Donnée | Persistante? | C · Créer | R · Lire | U · Modifier | D · Supprimer |
|---|---|---|---|---|---|
| Nombre de diamants collectés dans la mine | Non | BF-13 · `CompteurDiamants` (compteur initialisé à 0 au chargement de la scène) | BF-13 · `CompteurDiamants` (lit le total pour rafraîchir le texte) | BF-13 · `CompteurDiamants` (ajoute 1 à chaque diamant ramassé) | — Le compteur disparaît au déchargement de la scène et repart à 0 au chargement suivant. |
| Diamant disponible dans la mine | Non | BF-13 · `Diamant` (instance placée dans la scène, chargée avec la mine) | BF-13 · `Diamant` (vérifie que le collider entrant appartient au joueur avant de compter la collecte) | — Le diamant reste disponible jusqu’à la collecte. La collecte retire l’instance. | BF-13 · `Diamant` (retire l’instance après l’incrément). BF-12 et BF-14 · `Diamant` (déclenche les particules et le son avant le retrait). |
| Meilleur nombre de diamants collectés sur une partie | Oui, proposé | BF proposé · `SauvegardeRecordDiamants` (classe proposée) (enregistre le premier résultat en fin de partie) | BF proposé · `SauvegardeRecordDiamants` (classe proposée) (charge le record à l’entrée dans la mine) | BF proposé · `SauvegardeRecordDiamants` (classe proposée) (remplace le record si le résultat est supérieur) | — La proposition ne comprend aucune commande de suppression du record. |

Dans le diagramme du TP, les classes s’appellent `Diamant`, `CompteurDiamants` et `ChauveSouris`. Dans Unity, les scripts correspondants sont `DiamondCollectible`, `DiamondCounter` et `BatPatrol` pour la poursuite. Le compteur utilise l’objectif configuré dans la scène. Le BF-13 demande l’affichage de la progression et la mise à jour à chaque collecte.

## 2. Mes classes et leur couche

| Classe | Couche | Rôle en une phrase |
|---|---|---|
| `Diamant` | Logique | Traite la collecte d’un diamant et déclenche les effets visuel et sonore de cette collecte. |
| `CompteurDiamants` | Logique | Tient le total des diamants collectés et actualise le texte qui l’affiche dans l’implémentation Unity. |
| `ChauveSouris` | Logique | Détecte le joueur dans son rayon et le poursuit. |
| `Ennemi` | Logique | Fournit le déplacement commun aux ennemis. |
| `ControleurJoueur` | Logique | Gère le déplacement du joueur qui sert de cible à la chauve-souris. |
| `AnimationVolChauveSouris` (classe proposée) | Présentation | Piloterait l’animation de vol, configurée actuellement dans l’Animator du prefab. |
| `EffetsCollecteDiamant` (classe proposée) | Présentation | Jouerait les particules et le son lorsqu’une collecte est confirmée. |
| `SauvegardeRecordDiamants` (classe proposée) | Données | Stockerait le record de diamants entre les sessions. |

Les « et » dans les rôles de `Diamant` et de `CompteurDiamants` font ressortir des changements de nature différente. Pour le compteur, l’affichage est visible dans le script Unity. La boîte du diagramme original indique seulement `nombre : int` et `Incrementer()`.

## 3. Constats SOLID

### C1 — Diamant · SRP · Violé

- Ce que montre le diagramme : `Diamant` contient `Recuperer()`, `particules : ParticleSystem` et `son : AudioSource`. Dans Unity, `DiamondCollectible.OnTriggerEnter2D()` confirme la collecte, incrémente le compteur, lance le son et instancie l’effet.
- Pourquoi c’est violé : les règles de collecte et la façon de présenter une collecte changent pour des raisons différentes. Par exemple, remplacer la lecture du son par un lecteur audio partagé touche actuellement la méthode qui valide la collecte.
- Proposition : garder la validation du contact, l’appel à `CompteurDiamants.Incrementer()` et le retrait du diamant dans `Diamant.Recuperer()`. Déplacer `particules`, `son` et les appels de déclenchement dans `EffetsCollecteDiamant.Jouer(position)`. Appeler ce composant après l’incrément et avant le retrait. Le son et l’animation doivent pouvoir finir après le retrait du diamant.
- BF touchés : BF-12, BF-13, BF-14.
- Issue : #48

### C2 — ChauveSouris · OCP · Respecté pour les variantes de portée

- Ce que montre le diagramme : `ChauveSouris` possède `rayonDetection : float`, `DetecterJoueur(joueur)` et `Poursuivre(cible)`. Dans Unity, `BatPatrol.detectionRadius` est réglable sur chaque instance.
- Pourquoi c’est respecté : pour ajouter une chauve-souris qui détecte le joueur de plus loin, on peut configurer un rayon différent et réutiliser le même comportement de poursuite. Ce verdict concerne la portée. Un nouveau comportement d’ennemi demanderait sa propre analyse.
- BF touchés : BF-15.

### C3 — CompteurDiamants · DIP · Respecté pour la frontière avec la couche Données

- Ce que montre le diagramme : `CompteurDiamants` contient `nombre : int` et `Incrementer()`. Il représente un état de partie en mémoire. Le diagramme ne montre aucune dépendance de ce compteur vers un fichier ou vers `PlayerPrefs`.
- Pourquoi c’est respecté : le compteur peut tenir son total pendant la partie indépendamment du mécanisme de sauvegarde. Si l’équipe retient le record persistant, la logique de fin de partie recevrait une dépendance vers `IRecordDiamants`. `SauvegardeRecordDiamants` implémenterait cette interface et serait fournie par un composant de la scène assigné dans l’Inspector. Le choix de stockage resterait dans cette implémentation.
- BF touchés : BF-13 et BF proposé pour le record.

## Sources du projet

- [Diagramme de classes original du TP06-07-08](https://github.com/hindmn/420-250-Wanderbloom/blob/uml/classes/docs/uml/DiagrammeDesClassesJeuxVideos.vsdx)
- [Scripts de la mine, version 3b509dc](https://github.com/hindmn/420-250-Wanderbloom/tree/3b509dcd88f72f0edd9889ad0b5a7aa44750ab1c/Assets/Scripts/Level04_Mine)
- [Scène Level04_Mine, version 3b509dc](https://github.com/hindmn/420-250-Wanderbloom/blob/3b509dcd88f72f0edd9889ad0b5a7aa44750ab1c/Assets/Scenes/Level04_Mine.unity)
- [Microsoft Learn — Principes d’architecture et inversion des dépendances](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/architectural-principles)
