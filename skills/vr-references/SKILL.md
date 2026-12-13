---
name: vr-references
description: Rechercher et faire valider les références historiques ou marines, préparer une galerie de sélection et guider ImageGen pour les projets VR.
---

# Références de création VR

- Dès le premier échange sur un nouveau sujet de création, proposer des axes et chercher textes, images et films. Présenter plusieurs références, leur apport et les liens vidéo. Attendre la validation explicite des références avant scénario, storyboard ou génération. Présenter plusieurs options pour chaque choix de conception, expliquer les différences et laisser l’utilisateur choisir.
- Afficher jusqu’à trois images dans le chat. À partir de quatre, créer une galerie HTML locale avec `tools/generate_reference_gallery.py` du jeu, conserver la page et fournir son lien. Attendre la sélection explicite dans le chat (« Copier ma sélection »). Faire valider chaque fichier exact avant ajout, remplacement, usage comme modèle ou envoi. Fournir à ImageGen les images approuvées pertinentes et le rôle de chacune.

La galerie lit un JSON avec un `title` et un tableau `images`. Chaque entrée contient `id`, `title`, `image` et, si elle est connue, `source`. Conserver les identifiants en cas de mise à jour. `image` et `source` acceptent un chemin relatif au JSON ou une URL HTTP(S). Laisser les images locales à leur emplacement pour pouvoir rouvrir la galerie.

Depuis la racine du jeu, adapter le nom du sujet et conserver le JSON avec la galerie.

```bash
python3 tools/generate_reference_gallery.py docs/references/sujet.json docs/references/sujet.html
```

Diving VR privilégie les sources scientifiques et les séquences en milieu naturel. Historic VR précise son processus dans `docs/processus-production-episode-vr.md`. Appliquer les validations locales avant toute création.
