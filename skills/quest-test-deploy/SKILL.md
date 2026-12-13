---
name: quest-test-deploy
description: Préparer, contrôler, installer ou mettre à jour un APK Unity de test sur un casque Meta Quest physique. Intégrer et vérifier le HUD commun de performance Quest (FPS, GPU, pics). Utiliser aussi pour diagnostiquer un déploiement USB ou ADB, un mauvais libellé, une version incertaine ou des commandes Touch inactives sur Quest. Hors publication Store et essais uniquement dans le simulateur.
---

# Déployer un essai sur Quest

Respecter la portée de la demande. Pour un contrôle local, s’arrêter à l’APK. Pour une installation, vérifier aussi ce qui est présent sur le casque. Un lancement peut interrompre l’expérience en cours ou produire du son. Appliquer les consignes du projet avant de lancer, capturer ou simuler des entrées.

## Identifier l’essai

1. Partir de la racine du projet demandé, lire ses consignes et identifier la scène, le titre dans **Bibliothèque → Sources inconnues**, le paquet Android, le mode de compilation et les interactions à vérifier. Déduire ces attentes du projet avant de lire l’APK. Si plusieurs variantes restent plausibles, clarifier la cible avant tout remplacement.
2. Lire uniquement la fiche pertinente pour les commandes, les incidents observés et les exceptions locales.
   - [Diving VR](references/diving-vr.md) pour le tombant, les six ou sept baleines.
   - [Historic VR](references/historic-vr.md) pour Vincennes, Louis XIV, Fontainebleau, Saint-Malo et DevelopmentTest.
   - Ailleurs, consulter le constructeur Android et les scripts de vérification du projet. Les chemins relatifs des fiches désignent le projet actif. Résoudre les ressources du skill depuis le dossier contenant ce fichier.
3. Vérifier la version dans `Unity/ProjectSettings/ProjectVersion.txt`, les paquets et l’aide de la CLI installée. Pour intervenir dans l’éditeur, suivre `unity:using-unity` puis `unity-cli`. Pour le casque, utiliser `metavr-cli` et les [commandes Meta](https://developers.meta.com/vr/essentials/metavr-devices-and-apps/) ou les fonctions équivalentes du MCP.

## Contrôler le fichier avant transfert

- Pour tout nouvel essai Unity Quest, suivre la [fiche du HUD commun](references/hud.md) avant de compiler. Vérifier le paquet partagé, la commande Y et le symbole de test même en Release. Sur le fichier final, lancer [quest_hud.py](scripts/quest_hud.py) avec `apk FICHIER --expect test --provenance` en plus du contrôle du projet. Si l’utilisateur demande un ancien APK précis ou une mesure sans module, respecter cette cible et signaler l’absence du HUD.
- Pour une nouvelle application, choisir un nom explicite. Pour une mise à jour, garder le paquet et la clé de signature, et augmenter le code de version à la reconstruction. Pour deux essais à conserver côte à côte, vérifier deux paquets distincts. Contrôler le profil actif, les réglages Android et la première scène effectivement embarquée.
- Si un APK précis est demandé, vérifier cet artefact. Si une compilation est nécessaire, préserver l’ancienne sortie et les fichiers de provenance associés, vérifier l’espace disponible et attendre le résultat final du build demandé. Repérer un chemin fixé dans le code ou un fichier résiduel. Un retour de commande « Queued » ne garantit aucune mise à jour. Restaurer les réglages temporaires et vérifier les différences.
- Vérifier la [signature](https://developer.android.com/tools/apksigner), le mode débogable attendu, les versions, la cible du casque, ARM64, IL2CPP et OpenXR pour ces projets. Vérifier séparément la catégorie VR et le suivi de tête. Contrôler le titre de l’application et de l’activité, puis les profils Android et les fonctionnalités exigées par la scène. Arrêter avant transfert en cas d’écart. Un réglage Standalone ou une pose suivie ne prouve pas qu’un bouton fonctionne.
- Employer le vérificateur du projet. Si celui-ci ne contrôle pas l’identité, compléter avec [check_identity.py](scripts/check_identity.py) et les valeurs attendues. Exemple avec Python 3.12 et [AAPT2](https://developer.android.com/tools/aapt2), en remplaçant les paramètres par les chemins et valeurs réels.

```bash
python3 CHEMIN_SKILL/scripts/check_identity.py APK --package PAQUET --label "TITRE" --aapt2 CHEMIN_AAPT2
```

## Vérifier le transfert

Suivre [la procédure USB et installation](references/quest-usb.md) pour cibler le casque, diagnostiquer la connexion, installer avec conservation des données et relire le résultat. Sur le Mac M2 d’Ismaël, démarrer le serveur ADB hors du bac à sable via le binaire autorisé. Garder les contrôles locaux dans le bac. Après une coupure, relire l’état installé avant toute nouvelle tentative.

## Rendre compte du test

Si le HUD est inclus, rappeler **Y gauche** pour ouvrir ou fermer et **Y maintenu une seconde** pour le bilan. Distinguer sa présence dans le fichier de son utilisation effective sur le casque.

Donner le nom à ouvrir dans **Bibliothèque → Sources inconnues** et la première action utile. Distinguer les étapes réellement observées, du fichier vérifié à l’installation, au lancement, au focus XR maintenu puis à l’interaction physique. Pour les deux projets, laisser à l’utilisateur le déclenchement du son. Si le test inclut la performance, conserver un passage reproductible après chauffe et vérifier que les mesures couvrent bien ce passage. Une fréquence demandée ou une trace courte ne mesure pas la cadence soutenue.

Consigner selon le projet la date, le modèle, Horizon OS, le paquet, la version et son code, le SHA-256 local et sa comparaison éventuelle, les symptômes et les limites. Éviter les numéros de série dans les documents partagés. Une installation de test ne valide pas la publication sur le Store.
