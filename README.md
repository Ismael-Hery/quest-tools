# Quest Tools

[Consignes communes aux projets VR](AGENTS.md) · [Stockage Lexar](docs/stockage-lexar.md) · [Chaîne Unity et XR](docs/unity-build.md)

[Abaques Quest 3 · triangles et temps GPU](skills/quest-test-deploy/references/abaques-quest-3.md) · Budgets de modélisation, mesures à 72 et 90 Hz et comparaison des variantes de Vincennes.

[Mesurer les performances sur batterie via ADB Wi-Fi](skills/quest-test-deploy/references/quest-wifi.md) · Connexion du Quest, collecte, diagnostic macOS et retour à l’USB.

Dépôt Git local commun aux projets Unity Quest. Conserver `quest-tools`, `diving-vr` et `historic-vr` dans le même dossier. Le lien `~/.codex/skills/quest-test-deploy` cible [le skill](skills/quest-test-deploy/SKILL.md). Voir la [fiche HUD](skills/quest-test-deploy/references/hud.md) pour raccorder un jeu, compiler une copie et contrôler un APK.

- Modifier le [HUD](packages/com.ismael.quest-performance/Runtime) ici. Unity charge le dossier via `file:../../../quest-tools/packages/com.ismael.quest-performance` depuis `Unity/Packages`. Les scripts et profils de chaque jeu activent `QUEST_TEST_HUD` uniquement en test.
- Les lanceurs `tools/verify_quest_apk.sh` des jeux passent leur registre d’identités au [contrôle commun](tools/verify_quest_apk.sh). Les profils supplémentaires de réalité mixte et le choix des scènes restent propres à chaque projet.
- [BuildRevision](packages/com.ismael.quest-performance/Editor/BuildRevision.cs) écrit la révision Git locale, l’état des modifications du package, son empreinte et celle de l’APK dans `<sortie>.apk.quest-tools.json`. Git doit être disponible pour l’éditeur. Un changement de révision ou de sources pendant la compilation invalide le relevé. Garder les fichiers de provenance avec l’APK. Aucun appareil ni réseau requis pour les contrôles.
- Pour rejouer une compilation, utiliser des copies locales des dépôts à leurs révisions respectives, côte à côte. Un changement local non commité doit être préservé séparément. Éviter de changer la révision partagée pendant les builds.

## Skills partagés

Les dossiers sous `skills/` sont les sources. Les liens relatifs de `.agents/skills/` dans les trois dépôts permettent la [découverte par Codex](https://learn.chatgpt.com/docs/build-skills). Garder les dépôts voisins. Le skill historique `quest-test-deploy` reste découvert par son lien utilisateur sur ce Mac. Ne pas le déclarer deux fois.

Le [socle](AGENTS.md) indique quel skill sélectionner. Les fiches spécialisées sont chargées selon la tâche. Pour ajouter un skill partagé, créer son dossier ici, le valider puis relier ce dossier depuis les trois dépôts. Vérifier la détection dans une nouvelle session. Les chemins relatifs des commandes partent du jeu actif.

## Tests sans casque

```bash
python3 -B -m unittest discover -s tools
/Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge/bin/mono /Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge/lib/mono/4.5/csc.exe -nologo -out:/private/tmp/QuestHudTests.exe -define:QUEST_TEST_HUD,UNITY_ANDROID packages/com.ismael.quest-performance/Runtime/FrameWindow.cs tools/QuestHudTests.cs
/Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge/bin/mono /private/tmp/QuestHudTests.exe
```

Pour les aperçus simulés, utiliser [le script silencieux](tools/preview_quest_hud.cs) via Unity Pipeline en mode édition. Vérifier également les tests propres à chaque jeu.
