---
name: vr-tripo
description: Préparer des vues approuvées, reconstruire, rigger ou exporter un GLB avec le MCP Tripo pour les jeux VR.
---

# Production Tripo

- Le projet dispose d’un abonnement Tripo avec un quota de crédits très important. Utiliser Tripo autant que nécessaire, y compris pour tester plusieurs variantes et itérer, sans limiter les essais par souci d’économiser les crédits.
- Pour toute opération dans Tripo, utiliser exclusivement le MCP `tripo`. Ne jamais passer par le site web, même si le MCP est indisponible. Vérifier les outils et paramètres dans la session avant chaque parcours. [Guide MCP](https://www.tripo3d.ai/product-doc/studio/mcp/mcp-guide)
- **Choisir les vues.** Une seule vue de face suffit généralement pour un objet simple et symétrique. Pour une forme complexe, partir de la face et d’un profil. Ajouter le dos s’il porte des détails ou si les proportions doivent être fidèles. Fournir les quatre vues (face, profils gauche et droit, dos) si les deux côtés comptent. [Guide multivue Tripo](https://www.tripo3d.ai/help/features/how-to-use-multi-view-input-effectively)
- **Préparer les fichiers.** Utiliser un fichier par vue, avec le même sujet, la même pose, les mêmes détails, le même style, le même fond et le même éclairage. Centrer le sujet et garder une échelle comparable. Éviter la plongée et la contre-plongée prononcées. Prévoir des PNG, JPEG ou WebP d’au moins 512 × 512 px de préférence, dans la limite MCP de 20 Mio par fichier. Faire valider les fichiers exacts avant l’envoi. [Préparation multivue](https://www.tripo3d.ai/product-doc/model-generation/multi-view-to-3d)
- **Compléter une vue unique.** Si des angles manquent, `tripo_generate_multiview_images` peut les proposer. Vérifier la cohérence des détails visibles et faire valider les vues produites. Les récupérer avec `tripo_get_image_asset`, puis les téléverser pour la reconstruction. [Traitement des images via le MCP](https://www.tripo3d.ai/product-doc/mcp/mcp-guide#image-processing)

- Pour Historic VR, lire `docs/tripo-p2.md` du jeu pour le parcours P2 direct, les schémas et la reprise de tâche. Pour Diving VR, contrôler les nageoires et les asymétries.
- Pour les transferts manuels, la reconstruction et les liens expirés, suivre [la procédure MCP](references/tripo.md). Après export, appliquer les budgets du jeu et vérifier le rendu dans Unity.
