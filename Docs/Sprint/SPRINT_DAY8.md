# SPRINT_DAY8.md — Content: themes, weather, tracks, characters (~10 h, needs art)

> Was Day 6; moved after the GUI days (D27). Steps unchanged.

**Done when:** Snow, Forest and Desert each have a playable track; weather never hides ramps or obstacles; AI riders use 3 outfits.
Art from the GDD lists (terrain shapes, rocks, plants, props, rider, NPCs, BMX) replaces greybox as it arrives.

## Header — paste at the start of every new chat
```
STATUS: Sprint Day 8, step <#>. Plan: Docs/Sprint/SPRINT_DAY8.md. Use D5–D7 as proposed.
Read only the files named in the step. Write files directly into my Unity project. Then give a 3-line STATUS.md update.
```

---

### [ ] 47. Theme system — 2 h
```
M8: extend the D18 ThemeDefinition (already has skybox, ambient, fog) with material slots for terrain/rocks/props and a weather prefab;
ThemeApplier swaps shared materials by slot (no per-renderer instances) for Prefab-mode environments. LevelDefinition already references it (D18).
```

### [ ] 48. Weather FX — 1.5 h
```
M8: WeatherSettings SO + pooled weather prefab per theme (snow particles, rain splashes, wind on foliage/dust via shader global);
attached to the camera, never covering ramps/obstacles (particle bounds + density caps). No force on the bike.
```

### [ ] 49. Modular track kit — 2 h
```
M8: track modules come from the D19 TrackBuilder (TrackProfile per theme, edge props) and TrackAnchor (ramps/supports/signs by distance + lateral);
this step adds per-theme TrackProfiles and an off-track scatter tool for rocks/plants with GPU instancing. Setup ≤5 bullets.
```

### [ ] 49b. Fit Terrain to Track (D20 C) — 1.5 h
```
D20 C (Editor-only, Undo via Undo.RegisterCompleteObjectUndo on TerrainData): Fit Terrain to Track button in TrackBuilderEditor —
for each Unity Terrain under the track, set heights under the road (half-width + shoulder) to the road surface minus a small sink,
blend to original heights over `falloff` m with a smooth curve, only touch the affected heightmap region (GetHeights/SetHeights on the
bounding rect), optional paint of a road-edge terrain layer. Never modifies terrain outside the region or terrain assets in Art/ without
a confirm dialog (D17). Read TrackBuilder, TrackBuilderEditor, TrackGroundTools, TrackMeshGenerator. Changed members only.
```

### [ ] 50. Tracks — 3 h (mostly Editor work)
```
Give me a layout checklist for one track per theme (length, ramp count, obstacle density, pickups, AI lanes) using LevelDefinition,
and the order to unlock them.
```

### [ ] 51. Rider + NPC outfits — 1.5 h
```
Character: RiderVisual (rider + bike models, outfit slot); OutfitDefinition SO ×3 for NPCs; RacerFactory assigns outfits;
shared Animator controller with cached hashes for ride / pedal / crash / knocked; Main Screen live background and Upgrades preview use the player RiderVisual.
```
