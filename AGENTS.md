# Projets VR sur Mac

Les règles locales du jeu priment. Depuis le jeu, exécuter les commandes à sa racine sauf indication contraire. Dans Quest Tools, suivre le [README](README.md) pour le paquet et les tests.

- Documentation concise en français, code et commentaires en anglais. Consigner l’avancement dans `docs/`, mutualiser les scripts dans `tools/`. Laisser `todo.md` à l’utilisateur sans le lire ni le modifier.
- Sur ce Mac M2, vérifier en ligne la documentation officielle de la version utilisée. Étayer les recommandations par des réalisations sourcées et leurs limites. Utiliser `git`, `rg` et `sg`. Cibler les chemins Git pour éviter les écritures LFS.
- Présenter les choix de conception et attendre la sélection. Faire valider les références avant création et les fichiers exacts avant utilisation. Tripo exclusivement via MCP. Aucun démarrage sonore autonome. Garder les fenêtres sur l’écran de Codex.
- Python local et tests dans le bac, sorties dans le projet ou un dossier temporaire privé. Lancer les exécutables autorisés directement avec arguments littéraux et `workdir`. Vérifier les liens Lexar avant écriture. Préserver les données et les anciens APK.

Charger uniquement les skills pertinents. Si le catalogue ne les affiche pas, lire le `SKILL.md` correspondant sous `quest-tools/skills/` dans le dépôt partagé.

- `vr-references` dès un nouveau sujet créatif, `vr-voix` pour ElevenLabs.
- `vr-tripo` pour la 3D Tripo, `vr-blender` pour les assets et animations.
- `vr-lexar` pour le stockage externe, `vr-macos` pour les permissions et plantages.
- `vr-unity-mac` pour Unity, la compilation et le simulateur. Avant chaque build, vérifier le HUD partagé. Pour les APK de test et le casque, utiliser `quest-test-deploy`.
