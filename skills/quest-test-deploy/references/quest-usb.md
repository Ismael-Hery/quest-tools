# USB, remplacement et contrôle en casque

Exemples pour Meta VR CLI 1.12.0.48.6 et ADB 37.0.1 sur ce Mac. Exécuter chaque commande séparément, directement, avec les chemins littéraux autorisés et le répertoire de travail du projet. Remplacer `ID`, `PAQUET`, `APK`, `BASE_APK` et les chemins d’exemple. Adapter l’éditeur au projet. Ne pas faire lancer les accès USB par Python ou par un script du dépôt.

## Connexion

```bash
/Users/ismael/.metavr/bin/metavr doctor
/Users/ismael/.metavr/bin/metavr device list
/Users/ismael/.metavr/bin/metavr --device ID device health-check
```

Choisir le numéro de série actuel de l’appareil visé. Si plusieurs casques correspondent à la demande, demander lequel utiliser. Exiger une connexion effective, même si le casque apparaît dans la liste. Si elle fonctionne, passer au transfert.

| Symptôme | Suite |
|---|---|
| `unauthorized` | Déverrouiller le Quest et faire accepter le débogage USB par son utilisateur. À Vincennes, la détection a précédé l’autorisation. Le redémarrage du casque par l’utilisateur puis l’acceptation ont permis le transfert. |
| Casque absent du bus USB | Vérifier le réveil, le port et le câble de données. Si seul le périphérique est visible sans interface de débogage, contrôler le mode développeur. |
| `offline`, liste vide malgré le périphérique ou `USB Error: Access denied` | Comparer les résultats ci-dessous. Si ADB fonctionne déjà, réutiliser cette connexion et éviter les accès concurrents. Le refus seul ne suffit pas à diagnostiquer le bac à sable. |

```bash
/usr/sbin/ioreg -r -n 'Quest 3' -w 0 -l
/Users/ismael/.metavr/bin/metavr config get adb-path
/Applications/Unity/Hub/Editor/6000.7.0f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb server-status
/Applications/Unity/Hub/Editor/6000.7.0f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb devices -l
```

Lire avec `tail -n 60` le fichier indiqué par `log_absolute_path`. Sur Diving VR, le serveur lancé dans le bac écoutait sur 5037 et répétait `Unable to create an interface plug-in (e00002be)`. Relancer le client réutilisait ce serveur. En présence de ce diagnostic, vérifier qu’aucun autre transfert, débogage ou profilage ne sera interrompu. Arrêter uniquement le serveur bloqué puis le redémarrer **hors du bac** avant tout autre client. Utiliser le préfixe autorisé ou une autorisation limitée à la commande nécessaire. Si le serveur est déjà arrêté, passer directement au démarrage.

```bash
/Applications/Unity/Hub/Editor/6000.7.0f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb kill-server
/Applications/Unity/Hub/Editor/6000.7.0f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb start-server
/Applications/Unity/Hub/Editor/6000.7.0f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb devices -l
```

Reprendre une fois la liste Meta et le contrôle de connexion. Si le blocage persiste, conserver l’erreur et identifier l’action nécessaire. Éviter les redémarrages en boucle. [Android Debug Bridge](https://developer.android.com/tools/adb) · [Règles Codex](https://learn.chatgpt.com/docs/agent-configuration/rules)

## Installation demandée

Avant le transfert, relever les essais voisins et, si le paquet existe, la version, la première installation, la dernière mise à jour et le dossier de données. Le filtre fait une recherche partielle. Comparer les identifiants complets. Remplacer `PREFIXE` par exemple par `com.historicvr`.

```bash
/Users/ismael/.metavr/bin/metavr --device ID app list --third-party --filter PREFIXE
/Users/ismael/.metavr/bin/metavr --device ID app info PAQUET
/Users/ismael/.metavr/bin/metavr --device ID app install --replace APK
```

Vérifier après installation, y compris si le retour du transfert est incertain.

```bash
/Users/ismael/.metavr/bin/metavr --device ID app info PAQUET
/Users/ismael/.metavr/bin/metavr --device ID app list --third-party --filter PREFIXE
/Users/ismael/.metavr/bin/metavr --device ID adb shell pm path PAQUET
/Users/ismael/.metavr/bin/metavr --device ID adb shell sha256sum BASE_APK
/Users/ismael/.metavr/bin/metavr --device ID adb shell cmd package resolve-activity --brief -a android.intent.action.MAIN -c com.oculus.intent.category.VR -p PAQUET
```

- Pour un APK monolithique, utiliser le chemin courant de `base.apk` sans `package:`. Il peut changer à chaque mise à jour. Comparer les 64 chiffres hexadécimaux au fichier local, avec `--installed-sha256` si disponible. Si plusieurs APK sont listés, comparer chaque élément à l’artefact correspondant. Vérifier la résolution VR vers l’activité du paquet visé et la conservation des essais voisins.
- Après coupure, rétablir la connexion, puis relire le paquet. Si les empreintes coïncident, le transfert est terminé. Si le paquet manque ou si l’ancienne version est confirmée, réessayer une fois après correction de la cause. Si l’état reste incertain, rapporter précisément les preuves manquantes. En cas de conflit de signature ou de rétrogradation, retrouver le bon build. Aucune désinstallation ni suppression de données pour dépanner.

## Vérification en exécution

Pour un essai de performances en usage autonome, passer au [protocole sur batterie](quest-wifi.md) après vérification de l’APK installé.

Si l’utilisateur a déjà lancé l’essai, observer la session en cours. Si un démarrage silencieux est prévu et autorisé, vérifier les options avec `app launch --help`. La version locale attend le premier plan par défaut. L’ancien exemple avec `--wait-for-idle` ne figure plus dans cette aide. Réserver `--cold-start` aux tests qui demandent un arrêt préalable.

```bash
/Users/ismael/.metavr/bin/metavr --device ID app launch --wait-timeout 30 --verify PAQUET
/Users/ismael/.metavr/bin/metavr --device ID app foreground
/Users/ismael/.metavr/bin/metavr --device ID adb shell pidof PAQUET
/Users/ismael/.metavr/bin/metavr --device ID log -n 300
```

Corréler les messages au PID et à l’heure du lancement. `--verify` recherche les crashs et ANR récents. Vérifier aussi les erreurs Unity, l’état XR le plus récent après `XR_SESSION_STATE_FOCUSED`, le suivi et la soumission d’images. Écarter une mise en veille, une boîte système ou une perte de suivi si les boutons restent muets. Pour XR Operator, vérifier la présence de la couche de développement et les autorisations de capture. Restituer les entrées simulées avant tout essai physique. Limiter les captures aux vues autorisées, particulièrement en réalité mixte.

Pour une saccade, comparer après chauffe le même casque, le même passage et les mêmes réglages. Utiliser OVR Metrics Tool sur la durée et une trace [Perfetto via Meta VR](https://developers.meta.com/vr/essentials/metavr-performance/) ciblée pour le diagnostic.

```bash
/Users/ismael/.metavr/bin/metavr --device ID perf capture --app PAQUET --mode vr --duration 10000
/Users/ismael/.metavr/bin/metavr perf analyze-trace --app PAQUET
```
