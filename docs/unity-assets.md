# Unity Asset Store: what the account can download

Scanned 2026-11-28 from the signed-in Unity account's Asset Store library (Package Manager's *My Assets*, read through the editor's own Asset Store API). The library holds **50 packages, about 72 GB as downloaded**, added in two bundles:

- **2026-11-18:** 27 packages by **Hivemind**: environment kits and VFX.
- **2026-11-28:** 23 more: 7 particle-effect packs by **Archanor VFX**, 7 creature, sound and tool packs by **Magic Pig Games / Infinity PBR**, and 9 rigged characters by **Protofactor**.

**All 50 are downloaded** to `I:\Package Assets\Asset Store-5.x\<publisher>\<category>\`, the Asset Store cache the editor is set to (Edit > Preferences > Package Manager). None are imported into the project except the parts of the fire and gun VFX the game uses.

The packs in `Assets/Carrier/Kit` (Mega City, Starship, Spaceship Kit, Orbital Base, Space Colony 2086 and the rest) come from elsewhere and are not in this library.

## Before importing any of them

- **Licence:** Asset Store content may not be published. Anything imported goes under `Assets/Carrier/Kit/` (git-ignored), never into the public repo, the same as the existing Kit.
- **Render pipeline:** this project is URP.
  - **Hivemind:** every pack was made in HDRP and includes a URP package to import instead. The gun VFX also covers Built-in.
  - **Archanor VFX:** made for Built-in, each with a URP upgrade package. Mystic Arsenal and Variety FX need the URP renderer's Depth Texture (and Mystic Arsenal its Opaque Texture) for their soft and refractive particles.
  - **Magic Pig Games:** the Unity 6.3+ versions ship URP materials.
  - **Protofactor:** listed for URP, but Droid-0111's materials at least are standard Built-in ones, for URP's material converter.
- **Unity version:** the Hivemind packs were uploaded from Unity 2021.3, 2022.3 or 6000.0. They import into 6000.6, but expect material upgrades and some shader warnings. Most of the newer packs have Unity 6 uploads, which the editor picks. The *Made in* column gives the upload that was downloaded, and *Download* gives its size.
- **Size:** most Hivemind packs are 1-5 GB, mostly 4K textures; the effects packs are under 150 MB. Import only what's used, and check build size (the Windows zip is about 635 MB now).
- **Download:** Window > Package Manager > *My Assets* in the editor, signed in to the same account (Download, not Import). `Tools/stage_gunfx.py` and `Tools/stage_firefx.py` find their packages in the editor's configured cache folder, or `ASSETSTORE_CACHE_PATH` if that's set.

## The library

Fit: how useful it is to Battlecruiser 4000 BC, a space game with planets, orbital and surface settlements, and ship combat.

| Fit | Package | Publisher | Category | Version | Made in | Download | Assets | Contents | Pipelines |
|---|---|---|---|---|---|---|---|---|---|
| High | [Bunker Builder: Modular Bunker Building Kit](https://assetstore.unity.com/packages/3d/environments/historic/bunker-builder-modular-bunker-building-kit-bunker-facility-modul-392736) | Hivemind | 3D/Environments/Historic | 1.0 (2026-07-16) | 2022.3.62f3 | 4.9 GB | 741 | 252 meshes | HDRP, URP |
| High | [Modular Sci Fi Outpost](https://assetstore.unity.com/packages/3d/environments/industrial/modular-sci-fi-outpost-sci-fi-outpost-sci-fi-base-sci-fi-outpost-335830) | Hivemind | 3D/Environments/Industrial | 1.0 (2025-09-30) | 2021.3.30f1 | 1.7 GB | 700 | 247 meshes | HDRP, URP |
| High | [Realistic Fire VFX](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/realistic-fire-vfx-vfx-graph-fire-flame-vfx-fireplace-vfx-torch--359228) | Hivemind | VFX/Particles/Fire & Explosions | 2.0 (2026-02-19) | 2022.3.55f1 | 1.0 GB | 346 | 40 effects | HDRP, URP |
| High | [Realistic Gun VFX](https://assetstore.unity.com/packages/vfx/particles/spells/realistic-gun-vfx-muzzle-flash-bullet-impact-ejections-gun-vfx-v-360154) | Hivemind | VFX/Particles/Spells | 1.0 (2026-03-09) | 6000.0.45f1 | 1.4 GB | 637 | 31 effects | HDRP, URP, Built-in |
| High | [Sci-Fi Arsenal](https://assetstore.unity.com/packages/vfx/particles/sci-fi-arsenal-60519) | Archanor VFX | VFX/Particles | 1.72 (2025-05-17) | 6000.0.23f1 | 104 MB | 1129 | 580+ effects | URP, Built-in |
| Medium | [Modular Cave](https://assetstore.unity.com/packages/3d/environments/dungeons/modular-cave-ancient-cave-ancient-ruins-mayan-ruins-cavern-306634) | Hivemind | 3D/Environments/Dungeons | 1.0 (2025-01-22) | 2021.3.30f1 | 1.3 GB | 662 | 98 meshes | HDRP, URP |
| Medium | [Modular Destroyed Buildings](https://assetstore.unity.com/packages/3d/environments/fantasy/modular-destroyed-buildings-modular-house-houses-modular-buildin-288447) | Hivemind | 3D/Environments/Fantasy | 1.0 (2024-09-25) | 2021.3.30f1 | 3.4 GB | 1247 | 345 meshes | HDRP, URP |
| Medium | [Polygon Arsenal](https://assetstore.unity.com/packages/vfx/particles/polygon-arsenal-109286) | Archanor VFX | VFX/Particles | 2.07 (2025-05-15) | 6000.0.23f1 | 112 MB | 2063 | 1,300+ effects | URP, Built-in |
| Low | [Modular Dungeon: Temple Of Cthulhu](https://assetstore.unity.com/packages/3d/environments/dungeons/modular-dungeon-temple-of-cthulhu-dungeon-modular-dungeon-temple-306635) | Hivemind | 3D/Environments/Dungeons | 1.0 (2025-06-18) | 2021.3.30f1 | 1.6 GB | 533 | 162 meshes | HDRP, URP |
| Low | [Modular Haunted House](https://assetstore.unity.com/packages/3d/environments/modular-haunted-house-modular-house-haunted-house-house-home-mod-393284) | Hivemind | 3D/Environments | 1.0 (2026-07-22) | 2022.3.62f3 | 3.5 GB | 774 | 208 meshes | HDRP, URP |
| Low | [MONSTER: CRUSTASPIKAN](https://assetstore.unity.com/packages/3d/characters/creatures/monster-crustaspikan-244066) | PROTOFACTOR, INC | 3D/Characters/Creatures | 1.0211 (2026-07-01) | 6000.5.1f1 | 188 MB | 63 | 1 rigged creature | URP |
| Low | [MONSTER: KENTRIPLOKAME](https://assetstore.unity.com/packages/3d/characters/creatures/monster-kentriplokame-239503) | PROTOFACTOR, INC | 3D/Characters/Creatures | 1.011 (2026-07-01) | 6000.5.1f1 | 156 MB | 40 | 1 rigged creature | URP |
| Low | [MONSTER: MUSCOMORPH](https://assetstore.unity.com/packages/3d/characters/monster-muscomorph-112037) | PROTOFACTOR, INC | 3D/Characters | 1.01 (2026-07-01) | 6000.5.1f1 | 72 MB | 41 | 1 rigged creature | URP |
| Low | [Mystic Arsenal](https://assetstore.unity.com/packages/vfx/particles/mystic-arsenal-100969) | Archanor VFX | VFX/Particles | 1.1 (2024-11-12) | 2021.3.11f1 | 80 MB | 908 | 561 effects | URP, Built-in |
| Low | [Projectile Factory - Behavior Based Projectile System](https://assetstore.unity.com/packages/tools/particles-effects/projectile-factory-behavior-based-projectile-system-skills-for-c-281692) | Magic Pig Games / Infinity PBR | Tools/Particles & Effects | 1.2.7 (2026-10-31) | 6000.3.11f1 | 8 MB | 401 | projectile system | HDRP, URP, Built-in, custom |
| Low | [SCI FI: CHARCHAROSAURUS](https://assetstore.unity.com/packages/3d/characters/creatures/sci-fi-charcharosaurus-137701) | PROTOFACTOR, INC | 3D/Characters/Creatures | 1.11 (2026-06-30) | 6000.5.1f1 | 75 MB | 42 | 1 rigged creature | URP |
| Low | [SCI FI: DROID-0111](https://assetstore.unity.com/packages/3d/characters/robots/sci-fi-droid-0111-316459) | PROTOFACTOR, INC | 3D/Characters/Robots | 1.01 (2026-06-29) | 6000.5.1f1 | 224 MB | 113 | 1 rigged robot | URP |
| Low | [SCI FI: HUMAN MERCENARY MALE](https://assetstore.unity.com/packages/3d/characters/humanoids/sci-fi/sci-fi-human-mercenary-male-137712) | PROTOFACTOR, INC | 3D/Characters/Humanoids/Sci-Fi | 2.51 (2026-06-29) | 6000.5.1f1 | 378 MB | 464 | 1 rigged character | URP |
| Low | [Variety FX 2.0](https://assetstore.unity.com/packages/vfx/particles/environment/variety-fx-2-0-235241) | Archanor VFX | VFX/Particles/Environment | 1.0.2a (2024-12-03) | 6000.0.11f1 | 84 MB | 506 | environment effects | URP, Built-in |
| None | [Action RPG FX](https://assetstore.unity.com/packages/vfx/particles/action-rpg-fx-38222) | Archanor VFX | VFX/Particles | 2.02 (2024-09-04) | 2019.4.24f1 | 94 MB | 364 | ARPG effects | URP, Built-in |
| None | [Battle Sound Library - Magic & Melee](https://assetstore.unity.com/packages/audio/sound-fx/weapons/battle-sound-library-magic-melee-human-made-audio-fantasy-rpg-176417) | Magic Pig Games / Infinity PBR | Audio/Sound FX/Weapons | 4.4.2 (2026-09-18) | 6000.6.0f1 | 1.0 GB | 4582 | hundreds of sound clips | HDRP, URP, custom |
| None | [Dragon Skeleton - Fantasy RPG](https://assetstore.unity.com/packages/3d/characters/creatures/dragon-skeleton-fantasy-rpg-59119) | Magic Pig Games / Infinity PBR | 3D/Characters/Creatures | 4.3.3 (2026-09-18) | 6000.6.0f1 | 0.6 GB | 834 | 1 rigged creature | HDRP, URP, custom |
| None | [Flying Eye Character Pack - Fantasy RPG](https://assetstore.unity.com/packages/3d/characters/creatures/flying-eye-character-pack-fantasy-rpg-67981) | Magic Pig Games / Infinity PBR | 3D/Characters/Creatures | 4.4.2 (2026-09-18) | 6000.6.0f1 | 0.8 GB | 861 | 1 rigged creature | HDRP, URP, custom |
| None | [Gargoyles - Fantasy RPG](https://assetstore.unity.com/packages/3d/characters/creatures/gargoyles-fantasy-rpg-37416) | Magic Pig Games / Infinity PBR | 3D/Characters/Creatures | 4.4.2 (2026-09-18) | 6000.6.0f1 | 497 MB | 792 | 1 rigged creature | HDRP, URP, custom |
| None | [Glimvale: Stylized Fantasy Open World](https://assetstore.unity.com/packages/3d/environments/fantasy/glimvale-stylized-fantasy-open-world-modular-medieval-town-medie-314617) | Hivemind | 3D/Environments/Fantasy | 2.0 (2026-02-08) | 2021.3.30f1 | 0.8 GB | 1187 | 237 meshes | HDRP, URP |
| None | [GOLEM](https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/golem-3620) | PROTOFACTOR, INC | 3D/Characters/Humanoids/Fantasy | 2.11 (2026-07-03) | 6000.5.1f1 | 438 MB | 110 | 1 rigged creature | URP |
| None | [Hearthvale: Medieval Houses & Tavern Building Kit](https://assetstore.unity.com/packages/3d/environments/fantasy/hearthvale-medieval-houses-tavern-building-kit-tavern-medieval-h-403134) | Hivemind | 3D/Environments/Fantasy | 1.0 (2026-08-29) | 2022.3.62f3 | 2.9 GB | 1367 | 363 meshes | HDRP, URP |
| None | [House Forge: Modular House Building Kit](https://assetstore.unity.com/packages/3d/props/house-forge-modular-house-building-kit-modular-houses-medieval-h-316665) | Hivemind | 3D/Props | 2.0 (2026-08-08) | 2022.3.62f3 | 4.4 GB | 1502 | 302 meshes | HDRP, URP |
| None | [Magic Arsenal](https://assetstore.unity.com/packages/vfx/particles/spells/magic-arsenal-20869) | Archanor VFX | VFX/Particles/Spells | 2.75 (2024-12-06) | 2022.3.21f1 | 85 MB | 1171 | 450 effects | URP, Built-in |
| None | [Magic Missiles](https://assetstore.unity.com/packages/vfx/particles/spells/magic-missiles-36250) | Archanor VFX | VFX/Particles/Spells | 1.3 (2022-07-04) | 2020.3.21f1 | 32 MB | 374 | 92 effects | URP, Built-in |
| None | [Medieval Furniture Props](https://assetstore.unity.com/packages/3d/props/furniture/medieval-furniture-props-gothic-props-victorian-props-medieval-f-333978) | Hivemind | 3D/Props/Furniture | 1.0 (2025-09-19) | 2021.3.30f1 | 3.1 GB | 342 | 71 meshes | HDRP, URP |
| None | [Medieval Kingdom](https://assetstore.unity.com/packages/3d/environments/fantasy/medieval-kingdom-medieval-castle-medieval-town-medieval-village--268667) | Hivemind | 3D/Environments/Fantasy | 1.0 (2024-08-07) | 2021.3.30f1 | 4.1 GB | 1330 | 447 meshes | HDRP, URP |
| None | [Modular Castle & Dungeon](https://assetstore.unity.com/packages/3d/environments/fantasy/modular-castle-dungeon-medieval-castle-castles-dungeons-dungeon--271318) | Hivemind | 3D/Environments/Fantasy | 2.1 (2025-08-04) | 2021.3.30f1 | 2.8 GB | 2421 | 945 meshes | HDRP, URP |
| None | [Modular Dark Fantasy Graveyard](https://assetstore.unity.com/packages/3d/environments/fantasy/modular-dark-fantasy-graveyard-cemetery-horror-cemetery-horror-g-300192) | Hivemind | 3D/Environments/Fantasy | 1.0 (2024-11-18) | 2021.3.30f1 | 1.2 GB | 534 | 118 meshes | HDRP, URP |
| None | [Modular Dungeon - Dungeon Building Kit](https://assetstore.unity.com/packages/3d/environments/dungeons/modular-dungeon-dungeon-building-kit-dungeon-dungeons-catacomb-t-264856) | Hivemind | 3D/Environments/Dungeons | 1.0 (2023-12-05) | 2021.3.30f1 | 4.7 GB | 367 | 95 meshes | HDRP, URP |
| None | [Modular Gladiator Arena](https://assetstore.unity.com/packages/3d/environments/historic/modular-gladiator-arena-gladiator-arena-arena-colosseum-arena-327425) | Hivemind | 3D/Environments/Historic | 1.0 (2025-07-28) | 2021.3.30f1 | 4.2 GB | 518 | 138 meshes | HDRP, URP |
| None | [Modular Haunted Mansion](https://assetstore.unity.com/packages/3d/environments/fantasy/modular-haunted-mansion-haunted-mansion-haunted-house-modular-ho-417154) | Hivemind | 3D/Environments/Fantasy | 1.0 (2026-10-21) | 2022.3.62f3 | 2.0 GB | 984 | 220 meshes | HDRP, URP |
| None | [Modular Medieval Castle](https://assetstore.unity.com/packages/3d/environments/fantasy/modular-medieval-castle-gothic-cathedral-medieval-castle-gothic--360578) | Hivemind | 3D/Environments/Fantasy | 1.0 (2026-02-15) | 2021.3.30f1 | 3.1 GB | 1543 | 245 meshes | HDRP, URP |
| None | [Modular Medieval Town](https://assetstore.unity.com/packages/3d/environments/fantasy/modular-medieval-town-medieval-town-medieval-village-modular-tow-327089) | Hivemind | 3D/Environments/Fantasy | 1.0 (2025-07-26) | 2021.3.30f1 | 2.4 GB | 456 | 84 meshes | HDRP, URP |
| None | [Modular Medieval Town, Docks](https://assetstore.unity.com/packages/3d/environments/fantasy/modular-medieval-town-docks-medieval-town-medieval-village-town--271319) | Hivemind | 3D/Environments/Fantasy | 2.0 (2025-10-21) | 2021.3.30f1 | 1.2 GB | 847 | 255 meshes | HDRP, URP |
| None | [Modular Viking Village - Medieval Town - Medieval Village](https://assetstore.unity.com/packages/3d/environments/fantasy/modular-viking-village-medieval-town-medieval-village-modular-in-251976) | Hivemind | 3D/Environments/Fantasy | 3.1 (2024-06-25) | 2021.3.30f1 | 3.3 GB | 894 | 243 meshes | HDRP, URP |
| None | [Modular Wooden Buildings](https://assetstore.unity.com/packages/3d/props/modular-wooden-buildings-modular-house-houses-modular-building-328816) | Hivemind | 3D/Props | 1.0 (2025-08-11) | 2021.3.30f1 | 1.6 GB | 397 | 115 meshes | HDRP, URP |
| None | [Pirate Island](https://assetstore.unity.com/packages/3d/environments/fantasy/pirate-island-pirate-pirates-island-environment-264853) | Hivemind | 3D/Environments/Fantasy | 2.0 (2024-08-20) | 2021.3.6f1 | 5.1 GB | 828 | 227 meshes | HDRP, URP |
| None | [Realistic Blood VFX](https://assetstore.unity.com/packages/vfx/particles/spells/realistic-blood-vfx-blood-effects-blood-blood-vfx-334130) | Hivemind | VFX/Particles/Spells | 4.0 (2026-02-10) | 2022.3.55f1 | 0.5 GB | 247 | 30 effects | HDRP, URP |
| None | [Serpent Warrior - Snake RPG Character Pack - Fantasy RPG](https://assetstore.unity.com/packages/3d/characters/creatures/serpent-warrior-snake-rpg-character-pack-fantasy-rpg-65915) | Magic Pig Games / Infinity PBR | 3D/Characters/Creatures | 4.4.2 (2026-09-18) | 6000.6.0f1 | 0.6 GB | 920 | 1 rigged creature | HDRP, URP, custom |
| None | [Stylized Nature](https://assetstore.unity.com/packages/3d/environments/fantasy/stylized-nature-nature-forest-stylized-forest-forest-pack-nature-268121) | Hivemind | 3D/Environments/Fantasy | 1.2 (2024-02-05) | 2021.3.6f1 | 1.9 GB | 763 | 155 meshes | HDRP, URP |
| None | [VAMPIRE](https://assetstore.unity.com/packages/3d/characters/creatures/vampire-12790) | PROTOFACTOR, INC | 3D/Characters/Creatures | 2.11 (2026-07-03) | 6000.5.1f1 | 56 MB | 42 | 1 rigged creature | URP |
| None | [Weeper Horror Ghost Pack PBR](https://assetstore.unity.com/packages/3d/characters/creatures/weeper-horror-ghost-pack-pbr-fantasy-rpg-74548) | Magic Pig Games / Infinity PBR | 3D/Characters/Creatures | 4.4.3 (2026-11-03) | 6000.6.0f1 | 1.8 GB | 938 | 1 rigged creature | HDRP, URP, custom |
| None | [WERESQUID](https://assetstore.unity.com/packages/3d/characters/creatures/weresquid-50278) | PROTOFACTOR, INC | 3D/Characters/Creatures | 1.11 (2026-07-06) | 6000.5.1f1 | 46 MB | 43 | 1 rigged creature | URP |
| None | [Wildwood: Stylized Forest](https://assetstore.unity.com/packages/3d/environments/wildwood-stylized-forest-stylized-nature-stylized-forest-nature--392734) | Hivemind | 3D/Environments | 1.0 (2026-07-18) | 2022.3.62f3 | 1.3 GB | 450 | 89 meshes | HDRP, URP |

## The useful ones

- **Bunker Builder: Modular Bunker Building Kit** (high): Underground bunkers, sci-fi labs and military bases: base interiors and fortified surface sites.
- **Modular Sci Fi Outpost** (high): Sci-fi outpost with interiors, screens and alien rocks: surface bases, mining outposts, landing-pad surroundings.
- **Realistic Fire VFX** (high, now used): VFX Graph fire, embers and smoke, on burning wrecks and on settlements struck from orbit (`Tools/stage_firefx.py`, `CarrierBuilder.FireFx`). The Visual Effect Graph package is in the manifest for it. VFX Graph needs compute shaders, so the web game shows no fires when it falls back to WebGL 2.
- **Realistic Gun VFX** (high, now used): muzzle flashes and impacts for the guns (`Tools/stage_gunfx.py`, `CarrierBuilder.GunFx`).
- **Sci-Fi Arsenal** (high, new): 580+ sci-fi effects: missiles (15) and explosions (16), muzzle flashes, beams, shields and hyperdrive/warp effects. It suits missile trails and blasts, shield hits, lasers and warp jumps. It uses standard particle shaders, so unlike the fire VFX it should work in the web build.
- **Polygon Arsenal** (medium, new): 1,300+ low-poly effects, sci-fi and fantasy: missiles, explosions, beams and shields. The flat-shaded style may not match the game's look.
- **Modular Cave** (medium): Caves and ancient temples: the Ruins of the Ancients, asteroid interiors.
- **Modular Destroyed Buildings** (medium): Ruined, half-collapsed buildings (fantasy styling): bombed settlements, the Ruins of the Ancients.
- **Modular Dungeon: Temple Of Cthulhu** (low): Alien-temple dungeon: possibly a Vrask or ancient site, but strongly Cthulhu-themed.
- **Modular Haunted House** (low): Post-apocalyptic house kit: colony interiors at most.
- **Mystic Arsenal** and **Variety FX 2.0** (low, new): energy auras, portals and smoke, plus atmosphere effects such as fog, dust and sparks. They could serve as planet-surface ambience or anomalies.
- **Projectile Factory** (low, new): a behaviour-based projectile system. The game already has its own projectile code, so at most it would be a reference.
- **Protofactor's sci-fi characters** (low, new): Droid-0111, a human mercenary, and four alien creatures: Charcharosaurus, Crustaspikan, Kentriplokame and Muscomorph. They are rigged and animated, but the game has no scenes on foot, so at most they would be portrait or briefing models.

The other 31 packages have nothing a space game would use, apart perhaps from the nature packs' rocks for planet surfaces:
- **From Hivemind (19):** medieval towns and castles, dungeons, haunted houses, a gladiator arena, a pirate island, furniture, stylized nature and blood effects.
- **The rest (12):** fantasy creatures (dragon skeleton, flying eye, gargoyles, golem, serpent warrior, vampire, weeper ghost, weresquid), fantasy spell effects (Action RPG FX, Magic Arsenal, Magic Missiles) and a magic-and-melee sound library.
