---
name: vr-voix
description: Choisir une voix témoin ou générer une prise ElevenLabs pour Historic VR ou Diving VR.
---

# Voix témoins avec ElevenLabs

- Utiliser le MCP `elevenlabs`. Choisir une voix avec `creative_list_voices` si l’outil est disponible et générer la prise avec `creative_generate_speech`. [Documentation MCP ElevenLabs](https://elevenlabs.io/docs/eleven-creative/mcp)
- Pour un script utilisant l’API, réutiliser `ELEVENLABS_API_KEY` depuis le `.env` local de `children-stories` si ses permissions couvrent l’opération. Garder la clé dans son fichier d’origine. Un essai avec cette clé a renvoyé `missing_permissions` lors de la liste des voix. [Authentification ElevenLabs](https://elevenlabs.io/docs/api-reference/authentication)

Laisser l’utilisateur lancer l’écoute. Ne pas publier la prise ni modifier les permissions d’une clé pour contourner un refus.
