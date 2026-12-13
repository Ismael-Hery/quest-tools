# Historic VR

Le [HUD commun](hud.md) est activé dans le profil de DevelopmentTest et les trois constructeurs ci-dessous, y compris les variantes escorte et quartier. Le code de version initial de cette révision est au moins 2. Vérifier et augmenter selon la version installée. Les APK antérieurs ne gagnent pas le HUD sans reconstruction.

Travailler depuis la racine de Historic VR. Lire `AGENTS.md`, `docs/developpement-macos.md` et le constructeur de la variante. Contrôles locaux du 13 décembre 2026, projet Unity 6000.7.0f1, Core 209 et OpenXR 1.19. Vérifier les versions actuelles et la date de chaque APK.

| Scène | Titre Android attendu | Paquet |
|---|---|---|
| MazarinFaceTrial | Mazarin A+ | `com.historicvr.mazarinaplus` |
| DevelopmentTest | Historic VR | `com.historicvr.development` |
| VincennesRoom | Chambre de Vincennes | `com.historicvr.vincennesroom` |
| LouisXIVMountedPassthrough | Louis XIV à cheval – Réalité mixte | `com.historicvr.louisxivmountedmr` |
| FontainebleauEscort | Fontainebleau - Escorte de Louis XIV | `com.historicvr.fontainebleauescort` |
| SaintMaloAsfeld | Saint-Malo 1733 – Asfeld | `com.historicvr.saintmaloasfeld` |
| SaintMaloAsfeldQuarter | Saint-Malo 1733 – Quartier d’Asfeld | `com.historicvr.saintmaloasfeldquarter` |

## Choisir la construction

- **Mazarin A+** utilise `tools/face_dna/stage_quest.py` et `BuildFaceTrial` dans une copie isolée, en Development. Lire `docs/mazarin-aplus-quest.md` et copier les données avant `Prepare`, qui réécrit les aperçus sous `portrait/`. Vérifier Touch et Touch Plus.
- **DevelopmentTest** utilise le profil Meta Quest Development et sa propre liste de scènes. L’APK 6000.7.0f1 est Release, celui de 6000.6.11f1 était débogable. Voir `docs/avancement.md` et le profil dans `Unity/Assets/Settings/Build Profiles/`. Laisser l’utilisateur démarrer le son de la Timeline. Si le journal annonce deux rigs, compter les rigs, caméras et écouteurs réellement actifs.
- **Vincennes** utilise `tools/build_vincennes_room_apk.cs`. Voir `docs/mazarin-chambre-volumes.md` et `Unity/Assets/VincennesRoom/VincennesLocomotion.cs`. Après mise à jour, vérifier le déplacement relatif au regard, les collisions et la rotation continue au stick droit, puis l’arrêt au neutre.
- **Solo et escorte** partagent `tools/build_mounted_passthrough_apk.cs`. Par défaut, le script construit le solo. Pour l’escorte, exécuter `UnityEditor.SessionState.SetBool("HistoricVR.BuildMountedEscort", true);` via Unity CLI juste avant le script dans la même session. Le script consomme le choix dès sa lecture, même si la suite échoue. Pour une nouvelle tentative, réarmer cette option. Vérifier le paquet renvoyé. Contrôler le passthrough du manifeste final, l’alpha préservé et les profils. Le constructeur peut aussi modifier durablement la configuration OVR et le manifeste. Voir `docs/fontainebleau-escorte.md` et `docs/louis-xiv-a-cheval-20s.md`.
- **Asfeld** utilise `tools/build_saint_malo_asfeld_apk.cs`. Seule la scène active `SaintMaloAsfeldQuarter` sélectionne le quartier. Toute autre scène sélectionne Asfeld simple. Vérifier la scène enregistrée avant l’appel, Vulkan et l’état de SpaceWarp prévu pour la mesure. Voir `docs/saint-malo-1733.md`.

Les trois scripts C# se lancent via Unity Pipeline en mode édition avec Android actif. Ils utilisent `BuildOptions.Development` et `EditorApplication.delayCall`. Attendre dans le nouveau `Builds/*-build.txt` la ligne `Succeeded` avec zéro erreur et vérifier la sortie actualisée. Vérifier ensuite les réglages partagés restaurés. Un résultat immédiat de `script eval` peut précéder la compilation.

## Contrôler l’APK

Le vérificateur commun utilise les identités locales de `tools/check_quest_app.py`. Préciser `--app` avec la scène attendue. Pour l’APK 6000.7.0f1 de DevelopmentTest, ajouter `--release`. Pour les cinq autres essais ci-dessus, utiliser le mode débogable. Exemple pour l’escorte, avec le chemin du skill installé sur ce Mac.

```bash
bash tools/verify_quest_apk.sh /Applications/Unity/Hub/Editor/6000.7.0f1/PlaybackEngines/AndroidPlayer Builds/FontainebleauEscort-Quest3.apk --app FontainebleauEscort
python3 /Users/ismael/.codex/skills/quest-test-deploy/scripts/check_identity.py Builds/FontainebleauEscort-Quest3.apk --package com.historicvr.fontainebleauescort --label "Fontainebleau - Escorte de Louis XIV" --aapt2 /Applications/Unity/Hub/Editor/6000.7.0f1/PlaybackEngines/AndroidPlayer/SDK/build-tools/36.0.0/aapt2 --scene FontainebleauEscort --passthrough --touch-pro
python3 tools/check_mounted_quest_profiles.py Builds/FontainebleauEscort-Quest3.apk
```

Adapter les deux premiers contrôles à chaque essai. Pour les cinq APK débogables, `--scene` vérifie la présence d’un seul chemin de scène dans les données Unity accessibles. Pour DevelopmentTest 6000.7, omettre cette option et vérifier la scène dans le rapport de build. Réserver `--passthrough --touch-pro` aux deux versions montées. Le constructeur impose aussi Touch Pro, absent du troisième contrôle. Ajouter `--installed-sha256 EMPREINTE` au second contrôle pour la relecture.

Le troisième contrôle vérifie Oculus Touch, Touch Plus et Meta Quest dans les données Android des versions montées. Il fonctionnait aussi sur les APK débogables de Vincennes et d’Asfeld conservés. Une erreur de lecture peut indiquer une autre sérialisation.

L’ouverture Android générique a désactivé des profils lors du premier build de l’escorte. Le constructeur corrigé les impose avant la compilation. L’APK de l’escorte du 12 décembre passe le contrôle. Le fichier solo du 7 décembre a encore les indicateurs Touch Plus, Touch Pro et Meta Quest à zéro. Pour un nouvel essai solo, reconstruire avec le constructeur corrigé et recontrôler. Ce constat sur fichier ne prouve pas une panne de la manette physique. En réalité mixte, vérifier au casque les deux visées du sol avec A, espacées d’au moins 1 m. Le second point indique la direction de l’escorte et la destination du solo.

## Mesures Asfeld

Pour le parcours instrumenté demandé, suivre `docs/saint-malo-1733.md`, extra Android `asfeld_measure_visit=true`, journal epoch du PID courant et `tools/report_asfeld_quest_walk.py`. Le 7 décembre, `Builds/evidence/asfeld-quest3-walk-2026-12-07/quest-walk.log` montre une pause pendant les 240 s de chauffe. Le rapport sort normalement avec `complete: false`, zéro arrêt et zéro mesure. Exiger la fin du parcours, les arrêts prévus et des échantillons exploitables avant de conclure sur les 72 Hz.
