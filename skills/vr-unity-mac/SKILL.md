---
name: vr-unity-mac
description: Configurer Unity pour les jeux VR sur ce Mac, piloter l’éditeur, tester OpenXR avec Simulator ou reconstruire un projet Android isolé.
---

# Unity sur Mac et Quest

Depuis le jeu, vérifier `Unity/ProjectSettings/ProjectVersion.txt` et les paquets. Pour piloter Unity, consulter `unity:using-unity` puis `unity-cli`. Sélectionner la fiche utile.

- Pour l’éditeur ou le simulateur, lire [configuration et sondes XR](references/simulateur.md). Respecter les consignes audio avant le Play Mode.
- Pour compiler, lire [reconstruction isolée](references/build.md). Avant chaque compilation, exécuter `python3 ../quest-tools/tools/quest_hud.py check Unity` et contrôler aussi toute copie isolée. Garder la révision partagée stable.
- Pour une sortie de test, appliquer `quest-test-deploy` et sa fiche du jeu avant compilation. Pour la distribution, utiliser un profil indépendant sans `QUEST_TEST_HUD` et contrôler l’APK avec `--expect absent`.
- Pour les sorties externes, vérifier le Lexar. Une copie Unity isolée ne protège pas les données externes que le constructeur réécrit.
