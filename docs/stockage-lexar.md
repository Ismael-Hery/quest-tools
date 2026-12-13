# Stockage de production sur le Lexar

Sur ce Mac, chaque lien du jeu cible le même chemin relatif sous `/Volumes/Lexar/VR/<nom-du-dépôt>/`. Les liens locaux sont ignorés par Git. Une nouvelle copie du dépôt ne les recrée pas. Voir l’inventaire et les essais dans `docs/stockage-lexar.md` du jeu.

| Jeu | Liens principaux | Vérifications depuis la racine du jeu |
|---|---|---|
| Diving VR | Tout `Builds` et `archives` | `ls -ld Builds archives` puis `df -h Builds/ archives/` |
| Historic VR | `Builds/previews`, `archives` et certains sous-dossiers de données | `ls -ld Builds/previews archives` puis `df -h Builds/previews/ archives/` |

Avant écriture, contrôler aussi le chemin précis utilisé et sa destination réelle. Si le volume ou un lien requis manque, suspendre les opérations qui en dépendent. Ne pas recréer un dossier local à sa place. Les permissions Codex doivent couvrir la cible externe.

Utiliser `Builds/previews/<essai>/` pour les nouveaux rendus, caches de production, gros intermédiaires et APK à sortie configurable. Respecter les sorties fixes des constructeurs. Conserver Git, Unity, son cache de compilation, les exécutables et les environnements logiciels sur le Mac. Pour un tri réversible, utiliser `archives/<chemin relatif>` sans écrasement. Réserver la Corbeille ou la suppression aux demandes correspondantes.

Sur exFAT, exclure les fichiers `._*` des listes de médias. Créer les liens symboliques côté Mac. Vérifier les SHA-256 avant de retirer des doublons et tester les chemins après bascule. Les manifestes du 13 décembre 2026 se trouvent dans `Builds/previews/migration-20261213/sha256.json` de chaque jeu.

Terminer les écritures avant d’éjecter le disque. Si le volume est absent, reconnecter le Lexar sous son nom habituel. Pour revenir au SSD interne, copier chaque cible dans un dossier local neuf, vérifier les empreintes, puis remplacer uniquement le lien par ce dossier. Le Lexar contient les exemplaires de travail et nécessite une sauvegarde indépendante.
