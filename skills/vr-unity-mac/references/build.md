# Reconstruction isolée sur Mac

Créer une destination neuve. La copie du script HUD de Quest Tools préserve la dépendance UPM relative. Utiliser `project/Unity` dans cette copie. Copier séparément les données externes nécessaires si le constructeur les modifie. Vérifier les chemins de sortie fixes avant exécution. Le 13 décembre 2026, la préparation de Mazarin a réécrit dix aperçus dans le dossier passé à `-faceData`.

```bash
python3 ../quest-tools/tools/quest_hud.py check Unity
python3 ../quest-tools/tools/quest_hud.py copy Unity /private/tmp/vr-test
python3 ../quest-tools/tools/quest_hud.py check /private/tmp/vr-test/project/Unity
```

Pour une méthode statique, `unity run` sélectionne la version de `ProjectSettings/ProjectVersion.txt`. Remplacer `EditorCheck.Validate` par une méthode présente dans la copie. Le 13 décembre 2026, la CLI 1.1.0 a refusé `-quit` après `--` et géré elle-même la fermeture. Les deux reconstructions Android ont réussi avec Unity 6000.7.0f1. Attendre la fin, lire le journal, contrôler le code de sortie et l’APK réellement produit. [Référence Unity CLI](https://docs.unity.com/en-us/unity-cli/reference/editor-project-commands#projects-builds-and-templates)

```bash
/Users/ismael/.unity/bin/unity run /private/tmp/vr-test/project/Unity --log-file /private/tmp/vr-test/Editor.log -- -buildTarget Android -executeMethod EditorCheck.Validate
```

Pour une session pilotée, garder `open --wait` actif pendant la vérification depuis un autre appel. Fermer ensuite la copie et vérifier `closed: true`. Parcours testé sur ce Mac avec Unity 6000.3.29f1.

```bash
/Users/ismael/.unity/bin/unity open /private/tmp/vr-test/project/Unity --batchmode --wait --format json --args "-logFile /private/tmp/vr-test/Editor.log"
/Users/ismael/.unity/bin/unity --proxy-disable status --until-ready --project-path /private/tmp/vr-test/project/Unity --format json
/Users/ismael/.unity/bin/unity close /private/tmp/vr-test/project/Unity --if-saved --format json
```
