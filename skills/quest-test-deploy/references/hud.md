# HUD partagé des essais Quest

## Avant de compiler

Sur ce Mac le skill global et le [package Unity](../../../packages/com.ismael.quest-performance/) vivent dans le dépôt Git `/Users/ismael/projects/quest-tools`, à côté des jeux. Les projets utilisent directement le même dossier par [dépendance UPM locale](https://docs.unity.com/en-us/engine/6000.7/manual/packages-list/dependencies-lp/upm-localpath). Une modification prend effet à la prochaine compilation après actualisation Unity. Depuis la racine du jeu, vérifier la résolution et l’absence de copie embarquée.

```bash
python3 /Users/ismael/.codex/skills/quest-test-deploy/scripts/quest_hud.py check Unity
```

- Pour un nouveau projet voisin, vérifier Unity 6000.7, OpenXR 1.19, Meta XR Core (209 ou 210 vérifiés) et uGUI. Dans l’éditeur ouvert, utiliser la commande ci-dessous avec le chemin absolu du projet. Attendre la fin de `package status` et de la recompilation, puis lancer `check`. Conserver les deux fichiers générés `manifest.json` et `packages-lock.json`. Si une copie embarquée existe, la comparer et préserver les changements locaux avant de l’archiver hors de `Packages`. Pour une nouvelle version, aligner `package.json` et le marqueur de démarrage dans `QuestTestHud.cs`.
- Activer **Oculus Touch Controller Profile** pour Android. Vérifier que Y gauche reste disponible dans la scène. Si nécessaire, définir `QuestPerformance.HudSettings.ToggleHeld` et `ButtonLabel` avant la première scène, sous `#if QUEST_TEST_HUD`. Le délégué renvoie l’état maintenu. Vérifier la caméra du rig et la visibilité de la couche par défaut.
- Ajouter `QUEST_TEST_HUD` aux [symboles du profil d’essai](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityeditor/build/profile/buildprofile/scriptingdefines) ou aux [symboles supplémentaires du constructeur](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityeditor/buildplayeroptions/extrascriptingdefines), en conservant les autres symboles. Garder les réglages globaux sans ce symbole. Pour un test Release, la règle reste identique. Le démarrage automatique exige Android et ce symbole. Aucune modification de scène à effectuer.

```bash
/Users/ismael/.unity/bin/unity --proxy-disable command package add --project-path /CHEMIN/PROJET/Unity --caller plugin --skill unity-package-management -- --name file:../../../quest-tools/packages/com.ismael.quest-performance --confirm true
/Users/ismael/.unity/bin/unity --proxy-disable command package status --project-path /CHEMIN/PROJET/Unity --caller plugin --skill unity-package-management
```

## Copies temporaires

Pour les compilations isolées, choisir un dossier neuf et privé. La commande y crée `project/Unity` et un lien voisin vers le vrai dépôt. Utiliser le chemin affiché comme projet Unity. Seuls les fichiers du jeu sont isolés. Toute modification du package affecte aussi les autres jeux.

```bash
python3 /Users/ismael/.codex/skills/quest-test-deploy/scripts/quest_hud.py copy Unity /private/tmp/diving-marteaux-EXEMPLE
```

## Vérifier le fichier effectivement livré

Remplacer le chemin par celui de l’APK final. Exécuter uniquement la ligne correspondant à la cible. La première s’applique aux essais et la seconde à la distribution ou à un témoin sans HUD. Pour ce dernier, vérifier aussi le profil actif et les symboles globaux.

```bash
python3 /Users/ismael/.codex/skills/quest-test-deploy/scripts/quest_hud.py apk Builds/Essai.apk --expect test --provenance
python3 /Users/ismael/.codex/skills/quest-test-deploy/scripts/quest_hud.py apk Builds/Temoin.apk --expect absent --provenance
```

Pour chaque nouvel APK, archiver aussi `FICHIER.apk.quest-tools.json` créé par Unity. Le contrôle `--provenance` vérifie les empreintes de l’APK et du package courant et affiche la révision Git de quest-tools. Si `dirty` est vrai, la révision seule ne suffit pas à reproduire le module. Conserver les modifications exactes ou reconstruire après leur commit. Pour les APK antérieurs explicitement demandés, omettre `--provenance` et préciser cette limite.

Le contrôle hors ligne lit le marqueur de version et les classes IL2CPP, puis la déclaration unique de `StartHud` après chargement de scène dans `RuntimeInitializeOnLoads.json`. En cas de format inconnu, examiner les données de la version Unity installée avant de conclure. Une divergence sur un nouvel essai demande une correction avant transfert. Continuer les vérifications d’identité, de signature et d’empreinte du projet. Pour un ancien fichier expressément demandé, conserver son identité et sa version.

## Dans le casque

1. Vérifier le journal `QuestTestHud/1.0.0 ready` pour la version 1.0.0. Le HUD démarre masqué. Y gauche ouvre ou ferme. Maintenir une seconde pour alterner direct et bilan. Deux appuis rapprochés dans le bilan réinitialisent les mesures. Contrôler aussi les commandes de la scène, le retour de focus et la lisibilité dans les deux yeux.
2. Lire les FPS de l’application et le budget GPU. « Estimé Unity » indique le recours à l’horloge du moteur. « — » indique une donnée indisponible. En AppSW, distinguer la cible de l’application des Hz du casque. L’historique des intervalles Unity reste actif quand le panneau est fermé.
3. En cas d’accroc, consulter le pic et son âge sur les 30 dernières secondes actives. Un intervalle supérieur à 1,5 fois la période cible est compté comme lent. Contrôler les images réutilisées ou perdues avec [OVR Metrics Tool](https://developers.meta.com/vr/documentation/unity/ts-ovrmetricstool/). Comparer après chauffe le même passage sans module, avec le HUD fermé puis ouvert. Vérifier la couverture de la mesure et le coût du panneau avant toute conclusion.
