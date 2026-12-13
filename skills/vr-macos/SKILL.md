---
name: vr-macos
description: Diagnostiquer les refus Codex et les plantages natifs Blender, Metal, Python ou PostgreSQL des projets VR sur Mac M2.
---

# Diagnostic sur le Mac de production

Lire les [consignes du Mac](references/diagnostic-macos.md) pour les préfixes autorisés et incidents connus. Distinguer une erreur de permission, une erreur du script et un crash natif. Après un crash, vérifier le rapport `.ips` avant toute relance.

Depuis Diving VR, lancer `python3 tools/check_previews.py` ou ajouter `--quest` pour Android. Depuis Historic VR, utiliser `python3 tools/check_codex_rules.py` pour Tripo et Blender. Vérifier la commande exacte sans étendre les droits à un interpréteur.
