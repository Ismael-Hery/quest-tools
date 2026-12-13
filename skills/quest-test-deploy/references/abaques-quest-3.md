# Abaques Quest 3 · triangles et temps GPU

**Pour préparer une scène à 90 Hz, garder 200 k triangles par image comme référence prudente et tester 300 k pour privilégier les premiers plans.** Repères de production issus du banc Mazarin du 13 décembre 2026. La validation se fait dans la scène complète sur batterie.

## Du budget par image au budget de modélisation

| Cible par image | Triangles source indicatifs¹ | Usage proposé à 90 Hz |
|---:|---:|---|
| 200 k | 90 k | A · Référence et solution de repli |
| 300 k | 140 k | B · Cible à explorer pour les visages et les personnages proches |
| 400 k | 190 k | C · Essai ambitieux sur les costumes, le mobilier et les personnages |
| 600 k et plus | 290 k et plus | Zone à risque, à réserver aux essais de charge |

¹ Exemple avec une réserve fixe de 20 k par image, reprise de Vincennes. **Budget source ≈ (cible par image − réserve) ÷ 2.** Ajuster la réserve pour les mains XR, l’interface et les passes supplémentaires du projet. Les paliers sont des hypothèses de travail. Aucun seuil de rupture précis n’a été mesuré.

- **Source** · Additionner les triangles des maillages après import, accessoires compris, pour chaque instance et niveau de détail retenu dans la vue.
- **Estimation stéréo** · Le facteur ×2 vient d’un [essai Unity sur Mac avec simulateur XR](../../../../historic-vr/docs/benchmark-assets.md). Le mode stéréo, les passes et les objets écartés du rendu peuvent modifier le rapport sur casque.
- **Mesure en jeu** · Relever [`Triangles Count` dans Unity 6000.7](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/profile-rendering/profiler-rendering) sur le Quest. Il compte les triangles traités pendant l’image. Utiliser cette valeur directement, sans la doubler ni lui ajouter la réserve.

## Point de comparaison sur batterie

Les relevés locaux et la comparaison avec le secteur se trouvent dans Historic VR sous `docs/media/mazarin-aplus/habille/quest-batterie.json` et `docs/mazarin-aplus-quest.md`. Quest 3, Horizon OS 2.10.0, Unity 6000.7.0f1, OpenXR, APK de développement, sans AppSW. Bustes à 1 m, jeu silencieux synchronisé, 52 formes faciales et 5 873 triangles d’habillage par tête. Scène sans décor.

| Bustes × tête | Source | Stéréo estimée ×2 | GPU 72 Hz (ms) | GPU 90 Hz (ms) | Charge GPU 90 Hz | i/s à 90 Hz |
|---|---:|---:|---:|---:|---:|---:|
| 1 × 50 k | 55 873 | 111 746 | 3,19 | 3,08 | 37 % | 90 |
| 1 × 40 k | 45 873 | 91 746 | 2,80 | 2,74 | 34 % | 90 |
| 1 × 30 k | 35 873 | 71 746 | 2,33 | 2,35 | 31 % | 90 |
| 1 × 20 k | 25 873 | 51 746 | 2,00 | 1,91 | 27 % | 90 |
| 2 × 40 k | 91 746 | 183 492 | 4,36 | 4,42 | 50 % | 90 |
| 4 × 40 k | 183 492 | 366 984 | 7,87 | 7,60 | 80 % | 90 |
| 8 × 40 k | 366 984 | 733 968 | 11,80 | 12,10 | 97 % | 72,4 |

Le banc a calculé les triangles source et mesuré les performances. Il n’a pas enregistré `Triangles Count`. Temps GPU de l’application entière et charge GPU en médiane sur sept relevés VrApi par cas de huit secondes. Un seul cycle sur batterie après 30 s de chauffe.

- **Deux bustes** approchent la référence de 200 k estimée avec 50 % de charge GPU. **Quatre** tiennent encore 90 i/s avec 80 % de charge. Cette marge peut vite disparaître en décor.
- **Huit bustes** dépassent les 11,11 ms disponibles à 90 Hz. Le P95 des intervalles Unity atteint 22,22 ms. À 72 Hz, ils atteignent 71,9 i/s sous 93 % de charge GPU.
- **Dialogue à 90 Hz** · Un buste 40 k atteint 90 i/s à 3,02 ms, contre 0,89 ms sans buste. En jeu silencieux, passer de 40 k à 30 k économise 0,39 ms sur ce passage. Éviter d’extrapoler un coût fixe par triangle ou par personnage.

## Exemple de décision pour Vincennes

Le [budget de la chambre](../../../../historic-vr/docs/mazarin-lit-de-mort-unity.md#budget-quest-3--option-a) prévoit 90 000 triangles source, dont 10 000 pour Mazarin. À répartition inchangée pour le reste de la scène, le remplacement par le buste 40 k habillé donne les estimations suivantes.

| Calcul | Triangles |
|---|---:|
| Source · 90 000 − 10 000 + 45 873 | 125 873 |
| Stéréo estimée avant réserve | 251 746 |
| Enveloppe avec 20 000 de réserve | 271 746 |
| Écart disponible sous la cible B de 300 000 | 28 254 par image, soit environ 14 127 source |

**Essai proposé.** Comparer A, B et C sur le même trajet au chevet, face à l’armoire puis vers les groupes à l’entrée. Pour A, conserver le budget historique ou réduire les autres postes. Pour B, privilégier Mazarin 40 k de près et comparer le 30 k à distance. Pour C, réinvestir le supplément dans le décor et les costumes.

## Valider un palier dans un projet

1. Suivre le [protocole sur batterie](quest-wifi.md). Comparer à résolution, fréquence, éclairage, fovéation et état du HUD identiques. Inclure les vues les plus coûteuses et les mouvements de tête.
2. Relever simultanément `Triangles Count`, `Draw Calls Count`, temps CPU et GPU disponibles, cadence réelle, P95 des intervalles et images réutilisées. Distinguer les limites de géométrie, de déformation, de matériaux et de pixels couverts, notamment avec les transparences et les ombres. [Profilage Unity sur Quest](https://developers.meta.com/vr/documentation/unity/unity-perf/?device=QUEST)
3. Pour Vincennes, viser 90 i/s pendant 20 min après chauffe, sans dégradation thermique ni pertes récurrentes. Vérifier la marge dans les vues chargées par rapport à 11,11 ms par image à 90 Hz ou 13,89 ms à 72 Hz sans AppSW. Une moyenne de 90 i/s seule ne suffit pas. [Budgets et compteurs Meta](https://developers.meta.com/vr/documentation/unity/ts-ovr-best-practices/)
4. Conserver le palier le plus détaillé qui tient la cadence avec de la marge. Documenter le casque, le build, le trajet, les compteurs et les limites avant de réviser l’abaque. Refaire la mesure pour un autre casque ou une scène au rendu différent.
