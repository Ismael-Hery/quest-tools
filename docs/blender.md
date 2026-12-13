# Blender et animations

- Toujours apporter les corrections d’un asset 3D dans son fichier Blender source (`.blend`). Réexporter depuis cette source et mettre à jour les assets dérivés à leur emplacement existant. Éviter les corrections locales dans Unity ou dans les fichiers exportés, et retirer les overrides devenus redondants après le réimport.
- Conserver dans Git les scènes Blender retenues et les sources dont dépendent les livrables. Déplacer les variantes écartées dans `archives/`, ignoré par Git, en gardant leur chemin relatif au dépôt pour pouvoir les remettre en place. Vérifier avant le push que les commits à publier ne contiennent plus ces variantes.
- Pour les aperçus Tripo, utiliser un éclairage studio doux et neutre, la transformation d’affichage Khronos PBR Neutral et une exposition qui préserve les hautes lumières. Le réglage utilisé dans le studio de référence était de −1,35 IL. Comparer les variantes sous le même angle. Si un aperçu paraît pâle, examiner l’albédo et vérifier l’exposition et la transformation d’affichage avant de retoucher les textures. Contrôler ensuite le rendu dans Unity sous l’éclairage de la scène.
- Compter les triangles après import, contrôler la silhouette et l’échelle. Appliquer les budgets du jeu selon la distance et les mesures sur Quest.

## Micro-animations réutilisables

- Quand un geste doit être réutilisé, isoler sa plage à partir de la pose d’entrée jusqu’à la pose finale. Conserver sa cadence, ses appuis et les pistes synchronisées des personnages et accessoires.
- Dans Blender, enregistrer un `.blend` autonome sous `art/blender/`, sur les seules images du geste. Regrouper les rigs et accessoires dans une collection nommée, plaçable et importable, avec les textures nécessaires. [Blender · Link & Append](https://docs.blender.org/manual/en/5.3/files/linked_libraries/link_append.html)
- Dans Unity, conserver un `AnimationClip` autonome sous `Unity/Assets/` avec le rig et les liaisons du prefab de référence. Le clip part de son temps zéro et garde la pose finale si le geste est ponctuel. Vérifier sa lecture seule, sa pose d’entrée et sa pose finale. [Unity · Import des animations](https://docs.unity.com/en-us/engine/6000.3/manual/animation-section/animation-mecanim/animation-clips/animations-import)
- Vérifier l’import de la collection dans un fichier Blender vide. Documenter dans `docs/` l’emplacement des deux livrables, la durée, le rig, le point de placement et les poses de raccord. Réutiliser les scripts de consolidation dans `tools/`.
- Pour un cycle, vérifier le raccord de pose et de vitesse à la boucle.

## Commandes

Dans Codex, utiliser des chemins absolus littéraux et une commande par appel pour Blender et Unity. Pour Blender, placer le code dans un script de `tools/` et passer les variantes en arguments après `--`. Éviter `--python-expr`, le code multiligne, les redirections, les variables shell et les jokers. Pour un journal, utiliser `--log-file` avant `--python` pour Blender. Après `--`, passer uniquement les arguments gérés par le script. [Règles Codex](https://learn.chatgpt.com/docs/agent-configuration/rules#shell-wrappers-and-compound-commands)

Lire le [diagnostic macOS](diagnostic-macos.md) pour le GPU et les plantages. Valider une image avant une séquence.
