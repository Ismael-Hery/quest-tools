# Mesurer sur batterie avec ADB en Wi-Fi

Pour une application autonome, privilégier le casque porté sur batterie. Le Wi-Fi permet de suivre le test depuis le Mac sans alimenter le casque. Sur Quest 3 et 3S, la charge USB ou secteur peut relever les plafonds CPU et GPU, même si le niveau de batterie baisse. Une mesure branchée reste utile pour un usage alimenté ou un diagnostic. Indiquer l’alimentation à côté des résultats. [Conditions du boost Meta](https://developers.meta.com/vr/essentials/boost-cpu-gpu-levels/)

## Préparer puis débrancher

Utiliser le MCP `metavr_device` ou les [commandes Meta](https://developers.meta.com/vr/essentials/metavr-devices-and-apps/) ci-dessous. Exemples vérifiés avec Meta VR CLI 1.12.0.48.6. Remplacer `ID_USB` et `IP:PORT` par les identifiants du même appareil. Dans le MCP, les passer dans `target`. Si le casque est déjà connecté en Wi-Fi, réutiliser cette liaison et conserver son réglage initial.

1. Sur un réseau de confiance, vérifier l’APK et terminer les éventuels transferts USB. Avec `list`, identifier le casque. Lire et noter `wifi_adb_status` avant tout changement. Si le débogage Wi-Fi est désactivé, conserver l’USB et l’activer temporairement avec `wifi_adb_set` et `enable=true`, dans la portée autorisée. Sinon, sauter la commande `enable`.
2. Attendre la connexion Wi-Fi effective. Vérifier la ligne réseau en état `device` et lire `battery` en ciblant **IP:PORT**. Le seul état « activé » ne suffit pas. En cas d’échec, garder le câble et voir le diagnostic ci-dessous.

```bash
metavr device list
metavr --device ID_USB device wifi status
metavr --device ID_USB device wifi enable
metavr device list
metavr --device IP:PORT device battery
```

3. Une fois la liaison vérifiée, demander de débrancher le câble et toute batterie externe, de mettre le casque et de suivre le passage convenu. Donner la durée et les commandes utiles. Relire `metavr --device IP:PORT device battery`. Vérifier **`ac_powered=false` et `usb_powered=false`**, ainsi que l’absence de toute autre source signalée. Recontrôler pendant le test et à la fin. Si l’alimentation change, séparer les passages.

## Mesurer le passage

- Garder le même APK, la même scène, le même cadrage, les mêmes réglages de rendu et le même état du [HUD](hud.md). Relever la fréquence effective, la cible de l’application, AppSW et l’économiseur de batterie. Respecter les consignes de lancement et de son du projet.
- Dès le démarrage, collecter les journaux horodatés du processus en continu. Le tampon du casque peut perdre le début du test. Avec `device_logcat`, cibler `device=IP:PORT` et le paquet, lire des fenêtres rapprochées et dédupliquer leurs recouvrements. En CLI, remplacer `PAQUET` puis `PID` par les valeurs de cette exécution. Conserver les lignes utiles au relevé, sans identifiant de casque ni adresse réseau dans le rapport.

```bash
metavr --device IP:PORT adb shell pidof PAQUET
metavr --device IP:PORT adb logcat --pid PID --out-format time --follow
```

- Attendre le focus OpenXR et la chauffe. Synchroniser les mesures avec les repères du passage. En cas de veille, perte de focus ou trou de collecte, reprendre la fenêtre affectée ou signaler la couverture partielle. Vérifier le repère de fin et arrêter la collecte. Pour juger la tenue thermique, répéter sur une durée représentative de l’expérience.
- Rapporter les i/s, le P95 des intervalles d’image si disponible, le temps GPU applicatif, les images réutilisées et la durée observée. Dans [VrApi](https://developers.meta.com/vr/documentation/native/android/ts-logcat-stats/), `App` mesure le GPU de l’application. `Stale` et les intervalles longs Unity sont deux indicateurs distincts. Préciser la source et la cadence des échantillons. Une médiane de relevés par seconde ne donne pas un P95 par image. Pour une saccade, cibler le même passage avec [Perfetto](https://developers.meta.com/vr/essentials/metavr-performance/).

## Rétablir la connexion, même après interruption

Si le test a activé ADB Wi-Fi, demander de rebrancher le câble de données. Vérifier **le retour de l’identifiant USB en état `device`** avant de désactiver avec `wifi_adb_set` et `enable=false` sur cet identifiant. Confirmer l’état désactivé et la connexion USB. Si l’USB manque, signaler la restauration en attente et conserver la liaison jusqu’au retour du câble. Si ADB Wi-Fi était déjà actif, le laisser actif.

```bash
metavr device list
metavr --device ID_USB device wifi disable
metavr --device ID_USB device wifi status
metavr device list
```

## « No route to host » sur Mac

Garder le câble, réveiller le Quest, contrôler son adresse actuelle et vérifier que le réseau autorise les échanges directs. Après un échec d’activation, relire `wifi_adb_status` car le port peut déjà être ouvert. Si oui, réessayer `metavr device connect IP:PORT`. Pour un problème USB, voir [le diagnostic ADB](quest-usb.md).

Sur macOS 27.2.1, le 13 décembre 2026, relancer le serveur ADB 37.0.1 depuis **Terminal sur le Mac** a rétabli la connexion sans modifier les permissions de ChatGPT. [Apple explique le traitement des outils lancés depuis Terminal](https://developer.apple.com/documentation/technotes/tn3179-understanding-local-network-privacy). Vérifier que la relance ne coupera aucun transfert, profilage ou débogage. Donner à l’utilisateur le bloc suivant avec le chemin du SDK installé et l’adresse du casque déjà substitués. [Référence ADB](https://developer.android.com/tools/adb)

```bash
ADB=/Applications/Unity/Hub/Editor/6000.7.0f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb
"$ADB" kill-server && "$ADB" start-server && "$ADB" connect IP:PORT
```

Après `connected to`, reprendre au contrôle de la liaison Wi-Fi. Si l’échec persiste, rétablir l’état initial via USB et consigner le blocage.

## Retour d’essai

Pour comparer les relevés aux budgets de modélisation, consulter les [abaques Quest 3 à 72 et 90 Hz](abaques-quest-3.md).

Historic VR · Mazarin A+ (rapport local `docs/mazarin-aplus-quest.md`) · Quest 3, 32 cas en 5 min 48 s, 11 contrôles d’alimentation. À 90 Hz, quatre bustes de 40 k ont tenu 90 i/s dans une scène vide. Huit ont atteint 72,4 i/s sur batterie et 76,9 i/s sur le second passage alimenté. La pose et les fréquences GPU variaient. Cet écart ne permet pas d’isoler l’effet de la charge ni de garantir une cadence en décor.
