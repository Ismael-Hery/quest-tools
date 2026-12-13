# Diving VR

Le [HUD commun](hud.md) est activé dans le profil du tombant (code 2) et dans les deux constructeurs des baleines (code minimal 3). Les APK déjà installés avant cet ajout restent inchangés. Pour la suite, comparer le code à celui déjà installé. Voir aussi `docs/hud-performance-quest.md`.

Depuis la racine de Diving VR, consulter `AGENTS.md`, `docs/deploiement-quest.md` et la fiche de la scène. Les trois APK contrôlés le 13 décembre 2026 étaient non débogables. Unity 6000.7.0f1, Meta XR Core 210, OpenXR 1.19.

| Valeur de `--app` | Libellé et identifiant | Construction et contrôle spécifique |
|---|---|---|
| HammerheadDropoff | Requins-marteaux des Galápagos · `com.divingvr.development` | Profil Meta Quest Development. Voir `docs/tombant-marteaux.md` et `tools/prepare_dropoff_copy.cs`. La V4 initiale s’appelait « Unity ». Contrôler le projet et les réglages du profil. La respiration démarre à l’ouverture, laisser l’utilisateur lancer. |
| SixWhales | Six baleines · `com.divingvr.baleines` | Film stéréo, `DivingVR.Editor.WhaleBuild.AndroidWater` pour la révision eau. Voir `docs/baleines-quest.md`. Attendre la copie privée au premier lancement. Si le film change, vérifier la clé de cache et l’empreinte extraite. |
| SevenWhales | Sept baleines · `com.divingvr.pod` | 3D temps réel, `DivingVR.Editor.PodBuild.Android`. Voir `docs/sept-baleines.md`. L’accueil est silencieux. A démarre, B rejoint 60 s. Laisser l’utilisateur déclencher la plongée. |

Les méthodes des baleines fixent le fichier de sortie dans le code. Préserver le fichier précédent et sa provenance avant recompilation. Vérifier la restauration du paquet, du titre, du code, des assets préchargés et des scènes. Pour une erreur OpenXR, remonter au premier diagnostic. Un message ComputeAO du renderer PC apparaît aussi dans des builds réussis. Vérifier le renderer Android et la fin du journal.

```bash
python3 tools/check_previews.py --quest
bash tools/verify_quest_apk.sh --release /Applications/Unity/Hub/Editor/6000.7.0f1/PlaybackEngines/AndroidPlayer Builds/SeptBaleines.apk --app SevenWhales
```

Le premier contrôle vérifie les règles locales sans accéder au casque. Adapter le second au fichier et à la scène attendus. Après transfert, répéter avec `--installed-sha256 EMPREINTE`. Pour un nouvel essai, renseigner l’identité validée dans `tools/check_quest_app.py`.

Sept baleines 0.1.0 affichait l’accueil avec le seul profil de proximité actif pour les manettes. La 0.1.1 impose [Oculus Touch](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.19/manual/features/oculustouchcontrollerprofile.html) dans le constructeur Android. Le contrôle des deux APK baleines relit le profil sérialisé. Si le format change, distinguer un champ illisible d’un indicateur désactivé. Pour la scène à sept, suivre la procédure silencieuse de `tools/probe_seven_whales_input.cs` dans sa fiche, tester maintien, gâchette et retour de focus. Une manette simulée et une capture de la plongée ne permettent pas d’attribuer le départ à une pression physique sur A.
