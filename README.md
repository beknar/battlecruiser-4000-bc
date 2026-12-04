# Battlecruiser 4000 BC

A space combat demo made in Unity 6 (6000.6, URP). You fly a 180 m frigate against cruisers,
drones, fighters and capital ships. The frigate carries side guns, close-in point defence, a bow
beam that charges for 10 seconds and a hex shield. Every ship comes apart before it explodes.
The game is Star System, a whole star system at its real size. The frigate can also land on its
planets, moons and asteroid fields and fly all the way round them, and mine asteroids, comets and
planets for 27 different minerals. Ore is refined, built into ship parts and traded; destroyers
and two cruisers are built at shipyards, flown, or sent to fly with you as a fleet; wrecks are
salvaged. Five modes of play (combat, mining, navigation, services, fleet) each have their own
keys. Up to seven players fly together through a co-op server, which takes players with its API
keys. It runs on Windows and in a web browser, with keyboard and mouse or an Xbox 360 / XInput
gamepad; a Linux build runs an AI wingman on a server.

The two earlier games, Carrier Demo (open space) and Asteroid Ambush, are
[deprecated](#deprecated-games-carrier-demo-and-asteroid-ambush): Star System has everything
they had.

## Downloads and demo reels

The Windows build is 64-bit and uses DirectX 11. Unzip it and run `StarSystem/StarSystem.exe`.
The Linux build is 64-bit: `tar -xzf` it and run `StarSystemLinux/StarSystem.x86_64`.
The builds and the co-op server are on the [22 Nov release](https://github.com/beknar/battlecruiser-4000-bc/releases/tag/star-system-2026-11-22), and
the demo reels on the [3 Nov release](https://github.com/beknar/battlecruiser-4000-bc/releases/tag/demo-reel-2026-11-03) (recorded before the
real-size system).

| Game | Download | Demo reel |
|---|---|---|
| Star System | [battlecruiser-4000-bc-star-system-windows.zip](https://github.com/beknar/battlecruiser-4000-bc/releases/download/star-system-2026-11-22/battlecruiser-4000-bc-star-system-windows.zip) (562 MB) | [214 s, 1080p](https://github.com/beknar/battlecruiser-4000-bc/releases/download/demo-reel-2026-11-03/battlecruiser-4000-bc-star-system-reel.mp4) (290 MB) |
| Star System: mining, combat, landing and mini-warps | The Star System downloads above | [5 min 10 s, 1080p](https://github.com/beknar/battlecruiser-4000-bc/releases/download/demo-reel-2026-11-03/battlecruiser-4000-bc-star-system-features-reel.mp4) (382 MB) |
| Star System: orbits, stations and launch systems | The Star System downloads above | [3 min 29 s, 1080p](https://github.com/beknar/battlecruiser-4000-bc/releases/download/demo-reel-2026-11-03/battlecruiser-4000-bc-star-system-orbits-reel.mp4) (157 MB) |
| Star System, Linux | [battlecruiser-4000-bc-star-system-linux.tar.gz](https://github.com/beknar/battlecruiser-4000-bc/releases/download/star-system-2026-11-22/battlecruiser-4000-bc-star-system-linux.tar.gz) (565 MB) | The Star System reels above |
| Star System, web version | [battlecruiser-4000-bc-star-system-web.zip](https://github.com/beknar/battlecruiser-4000-bc/releases/download/star-system-2026-11-22/battlecruiser-4000-bc-star-system-web.zip) (480 MB) | See [The web version](#the-web-version) |

Carrier Demo and Asteroid Ambush are deprecated. Their last downloads stay on the release page,
but they are no longer built or updated:
[Carrier Demo](https://github.com/beknar/battlecruiser-4000-bc/releases/download/demo-reel-2026-11-03/battlecruiser-4000-bc-windows.zip)
and [Asteroid Ambush](https://github.com/beknar/battlecruiser-4000-bc/releases/download/demo-reel-2026-11-03/battlecruiser-4000-bc-asteroid-ambush-windows.zip).

### Carrier Demo (deprecated)

[![The frigate's bow beam hitting the cruiser (click to download the demo reel)](docs/demo-reel-thumb.jpg)](https://github.com/beknar/battlecruiser-4000-bc/releases/download/demo-reel-2026-11-03/battlecruiser-4000-bc-demo-reel.mp4)

The reel shows the side guns, CIWS against drones, the cruiser's cannons, missiles and beam hitting
the shield, the 10-second bow beam with its deep charge and fire sound, and ships breaking apart.

### Asteroid Ambush (deprecated)

[![The frigate skimming the big asteroid toward the gas giant (click to download the demo reel)](docs/asteroid-ambush-thumb.jpg)](https://github.com/beknar/battlecruiser-4000-bc/releases/download/demo-reel-2026-11-03/battlecruiser-4000-bc-asteroid-ambush-reel.mp4)

The reel opens with the frigate crossing a large asteroid to quiet travelling music and diving
round its far end. There it is ambushed by fighters hidden under the rock, and the music switches
to a battle track. Then the heavy cruiser and its drones come out from behind a boulder. The
frigate fights back with its CIWS and side guns, and turns its bow beam on the cruiser.

### Star System

[![The frigate flying low across Thalassa, the islands going on to the horizon (click to download the demo reel)](docs/star-system-thumb.jpg)](https://github.com/beknar/battlecruiser-4000-bc/releases/download/demo-reel-2026-11-03/battlecruiser-4000-bc-star-system-reel.mp4)

The reel starts in orbit over the ocean world Thalassa.
- **Thalassa.** The frigate lands, flies in over an island and sets down on the landing pad. Then
  it lifts off and flies on across the planet, low and at full speed, while the camera cranes up
  to show the mountains, coast and sea going on to the horizon, built round the ship as it flies.
- **The Jovara Trojans.** Back in orbit, it opens the system map and warps to this hostile
  asteroid field, then lands among its ground forces. A gun battery opens fire on it, and its
  point-defence guns shoot down the fighters that come at it. It climbs until the battery is in
  sight, then its bow beam destroys a battery, and it climbs back to orbit.
- **The Outer Drift.** It warps across the system to the Outer Drift asteroid field, where a
  pirate cruiser and its drones ambush it from the rocks. The frigate turns its bow beam on the
  cruiser until it breaks apart.

The capital ships, the comets and mining aren't in the reel. The feature reel below shows them.

### Star System: the feature reel

[![The frigate's mining laser cutting ice from the nucleus of Comet Iskra (click to download the feature reel)](docs/star-system-features-thumb.jpg)](https://github.com/beknar/battlecruiser-4000-bc/releases/download/demo-reel-2026-11-03/battlecruiser-4000-bc-star-system-features-reel.mp4)

A 5-minute reel of what the frigate can do in the Kestrel system, in four parts. Each scene has a
caption, and the scenes cut through black so there are no long flights in between.
- **Mining.** A mineral scan of the Inner Belt, then the laser cutting a small metallic asteroid
  until it breaks up. Comet Iskra from above with its ion and dust tails, then the laser cutting
  ice from its nucleus. A landing on Ochre, a scan for veins and the laser cutting one in the
  desert floor, while the cargo list fills.
- **Combat.** A pirate cruiser and its drones ambush the frigate in the Outer Drift asteroid
  field, and the bow beam destroys the cruiser. Down on the Jovara Trojans, the frigate fights the
  ground forces and the bow beam destroys a gun battery. At Glacis, the pirate dreadnought and its
  escorts open fire, and the bow beam hits the dreadnought.
- **Landing.** Down through the clouds to Thalassa's island landing pad. Then Cinder's lava
  fields, Glacis's ice ridges, Jovara's cloud tops with a floating mining platform, and the moon
  Selene with its planet in the sky.
- **Mini-warps.** The system map, then warps to Jovara, Comet Mirren and the star Kestrel, and
  home to Thalassa.

### Star System: the orbits and stations reel

[![The frigate docked at the Thalassa Highport, its ring turning and the space elevator's tether running out past it (click to download the reel)](docs/star-system-orbits-thumb.jpg)](https://github.com/beknar/battlecruiser-4000-bc/releases/download/demo-reel-2026-11-03/battlecruiser-4000-bc-star-system-orbits-reel.mp4)

A 3½-minute reel of the orbits, stations and launch systems. Each scene has a caption, and the
scenes cut through black.
- **Orbits.** The system map with the orbits sped up 200 times: the planets, moons and comets go
  round, and the Lagrange points go with Thalassa and Jovara. Then Selene circling Thalassa, 120
  times faster. Only the orbits are sped up; the frigate and everything else run at normal speed.
- **Lagrange points.** The L1 observatory drifts off its unstable point and fires its thrusters
  to get back. The propellant depot at Jovara's L5, and the Trojan asteroids at L4.
- **The Highport and the space elevator.** The geostationary station with its turning ring, and a
  climber riding the tether.
- **Docking.** At the Highport: the hull is repaired, and the ore sold on its SELL page.
- **Launch systems.** The launch loop on Thalassa, the StarTram and spin launcher on Ochre, the
  mass driver on Selene and the slingatron on Steropes, each launching a payload.
- **Stations.** Deepcut Station, Ochre Relay and Brontes Shipyard.
- **Armed places.** The guns of Corsair Haven and the Cinder Orbital Battery open fire, and the
  bow beam destroys a gun and a platform. Then the colony on Selene, and Cinder Fortress with its
  garrison firing.

### Star System: the Vrask reel

A reel of the fourth round of improvements, about 4 minutes, with a caption on each scene and cuts
through black between them. It opens with a docking at Hollow Rock flown in by the docking
computer (auto-travel, then K, with no fade) and the fleet's Halberd steering round its leader in
a hard turn. Then the Vrask at Comet Mirren:
- each of their four ships close up;
- J aiming the guns at a Fang's engines until they are knocked out;
- the Snares' ion fire and tractor lock;
- the Fang's boarding pods, a breach and its clamp;
- the Maw's artillery and a nuclear missile in space;
- the Skinks shooting missiles down;
- the whole group fighting as a fleet, phase by phase.

It ends with a nuclear raid on Port Ochre from orbit and the ruins it leaves. Each scene has a time
limit, so a scene that stalls is cut short and the reel still ends. To record it:

```
StarSystem.exe -reel <dir> -vrask -screen-fullscreen 0 -screen-width 1920 -screen-height 1080
```

The frames and `reel.wav` go into `<dir>`, with a log in `reel.txt`. Join them with ffmpeg as
for the other reels.

### Star System: the CIC reel

Five frigates, the Sentinel, Lancer, Warden, Talon and Vanguard, fly line abreast against the
Vrask picket over Sheol in the Nine Hells. The picket is ten ships: two Maws, three Snares, two
Fangs and three Skinks, fighting as a fleet. The frigates are flown as the battle simulator flies
them. The reel cuts between combat shots of the hottest exchange (a tractor lock, a Fang's run,
a bow beam, the fleet's target) and a CIC tactical display in the style of a destroyer's combat
information centre. The display has four windows:
- a tactical plot, with range rings, NTDS-style icons, tracks, tracers, missile and shell tracks,
  and beams;
- a track table, with each ship's hull, shield, range, tactic and weapon;
- a weapons and engagement log;
- a status strip, with the battle clock, the Vrask fleet's phase, ships left and damage dealt.

Sometimes the display stays on as an inset over the combat shots. The battle plays to the end:
one side destroyed, the Vrask withdrawing, or 12 minutes. A lull with nothing hit is cut short.
Then come a results card, a final analysis (the whole battle replayed on the plot at 10 to 20
times speed, with callouts at its key moments) and an end card. The reel opens the Nine Hells by
itself, so it needs no `-system ninehells`. To record it:

```
StarSystem.exe -reel <dir> -cic -screen-fullscreen 0 -screen-width 1920 -screen-height 1080
```

The display's lines are drawn with GL. Add `-cicnogl` to draw them with IMGUI instead, if they
don't show.

Three options change the battle:
- `-cicfleet Vanguard,Talon` picks the frigates, in order. The first one leads.
- `-cicmix 2,3,2,3` remakes the picket with that many Maws, Snares, Fangs and Skinks. Extra
  ships are removed and missing ones are copied from a ship of the same kind.
- `-cicsection` flies the frigates as a section, with the tactics below.

The hidden player ship's HUD is left off the screen, and each frigate's moves go in the reel's
log (`cic blue` lines), so radio calls can be timed to them. The two-frigate reel was recorded
with `-cic -cicfleet Vanguard,Talon -cicmix 2,3,2,3 -cicsection`.

**The three-way battle** (`-cic -cic3`). Five frigates of the Mandate of Heaven (the Vanguard,
Talon, Sentinel, Lancer and Warden, line abreast, with their standard guns and bow beams; `-cicfleet`
picks others), ten ships of the Empire and ten of the Greys, all at war with each other, over
Goliath. It is a set-up battle, not one the game plays by itself:
- **All at war.** Every ship sees every other. The Empire and the Greys hunt each other's ships
  as they hunt the players'. A faction's shot spares only its own side.
- **Remade for combat.** The Empire is 4 Assaults, 3 Patrols, 2 Raiders and 1 Recon
  (`-cic3empire 4,3,2,1`); the Greys are 1 Scout, 2 Shrouds and 7 Lances (`-cic3greys 1,2,7,0`).
  Neither side breaks off, falls back or vanishes, and no ship is leashed to its escort.
- **Placed.** The three sides start at the corners of a triangle 3 km a side (`-cic3side 3000`),
  and the factions fight within 2.5 km of the middle (0.6 of the side, at least 2.5 km).
- **Seen from the Mandate's side.** The camera stays with the frigates: behind one, looking where
  she fires; on her target as her fire goes in; or on her as she is hit, from her attacker's side.
  Once they are all gone, it follows the hottest exchange (`-cic3overview` does that throughout).
  Wrecks don't burn in this reel.
- **Refit, if asked.** `-cic3refit 2` multiplies the Empire's damage, `-cic3refitgreys 3` the
  Greys'. It is off by default (the weapons as in the game); when set, the opening card says so.
- **Small overlays.** The captions and the CIC inset over the action are drawn at the smallest
  HUD size (55%, as on the pause menu), so the ships fill the picture. It isn't saved.
- **Fighting on.** A faction's ship goes for the most worn-down enemy nearby and answers fire
  from whoever has just hit it. It lets a ship go for a minute after 45 s on it with no headway.
  The frigates likewise drop a target they can't catch or can't wear down.

It ends when one side is left, when no ship is lost for four minutes (after the first five), or
at 15 minutes; a side that is ahead on strength wins. The results card and the analysis have a
column for each side. `-reelnoframes` runs any reel without saving frames, so a headless
(`-batchmode -nographics`) run on a sim host checks the battle's log in about a third of the time.

**Flying as a section.** A pair of frigates that fight the Vrask's way of fighting (disable,
hold, board):
- **Cover each other.** If one frigate is held in a tractor beam or has a Fang clamped to her,
  the other goes for that Snare or that Fang first.
- **Fire together.** The wing takes the lead's target. The lead chooses in this order: Snares
  first (without them nothing can hold a ship to board it, and with the Maws gone too the Vrask
  break off), then a Fang on its run, then the Maws, then the Skinks. Nearer and more damaged
  ships come first, and the beam isn't spent on a Skink.
- **Stay together.** Both circle the target the same way, and the wing closes up if she gets
  more than 2 km from the lead.
- **Press the attack.** Out of gun range, a frigate flies straight in at full speed. A Maw falls
  back from anything that closes, and a slow ship at the default pilot's 70% throttle never
  catches it.
- **Keep the shield up.** A Fang can't ram, and a Snare can't drag, a ship whose shield is up.
  Below a fifth, a frigate turns away towards her mate until the shield is back above half.

## Playing the game

### A new game

The first game, with nothing saved yet:

- **The ship.** A frigate, chosen on the start menu (the Sentinel, Lancer, Warden, Talon or
  Vanguard), with the captain chosen there too. The destroyers and the cruisers are built later,
  at a shipyard.
- **Where.** In orbit of Thalassa, the ocean world. The orbits start where the system's clock
  has them.
- **What it has.** A full crew, a full shield and hull, an empty hold and no credits. Nothing
  fitted beyond the ship's own.
- **The mode.** Combat mode (1). The controls box in the top-left corner shows the mode's keys.

### Carrying on

- **Kept between games.** The industry (each site's storage and jobs, the parts fitted to each
  ship), the hold and the credits, the crews and the people waiting to sign on, the ships built
  (berthed, commanded, and the fleet), and the world (craters, rubble, what has been destroyed)
  are saved as the game goes, and the next game carries on from them: the hold, the credits and
  the fittings as they were, each ship's crew as it was (not full), and a destroyer or a
  cruiser among the ships offered on the start menu if one was being commanded.
- **Starting afresh.** `StarSystem.exe -newgame` starts a game as if nothing were saved, and
  saves nothing either: the next game without it carries on from the old save. For a fresh
  start that is kept, delete the save,
  `%USERPROFILE%\AppData\LocalLow\DefaultCompany\Star System\industry_save.json`. The web
  version has no `-newgame`; clearing the site's data in the browser starts it afresh.

### How a game goes

There is no script: what to do next is the player's. A usual way up:

1. **Mine** (mining mode, 2). Scan (V) in an asteroid field, on a comet or over a planet,
   choose a deposit in the menu (Tab), let the ship fly there (C) and cut it (Z) until the hold
   is full.
2. **Sell or refine** (services mode, 4). Dock or land at a trading station and sell the ore on
   the SELL page, or take it to a refinery, store it and refine it into materials.
3. **Build and fit.** At a factory, build ship parts from the materials and fit them to the
   ship (more armour, a stronger shield, faster engines, a bigger hold, more guns...), or sell
   them.
4. **Fight and salvage** (combat mode, 1). Pirates lie in wait in the asteroid fields and
   round their bases; capital ship groups wait on the way in to Cinder and Glacis. A destroyed
   hostile leaves a wreck, with steel, aluminium, copper and sometimes a part to salvage (Z). Until it is stripped (or drifts apart after 15 min) the wreck is a point of interest on the system map and in the navigation list; salvaged, it is off both.
5. **Build a bigger ship.** With the parts in a shipyard's storage, lay down a destroyer or a
   cruiser. Once built, take command of her, with crew recruited to fill her complement, or have
   her **join your fleet** and fly the frigate still (fleet mode, 5).
6. **Go anywhere.** The system map (M) warps to the planets, moons, fields, comets and Lagrange
   points; at each, navigation mode's menu (Tab) flies to its bases and stations, lands and
   docks.

### Modes of play

| Mode | For | Its menu (Tab) |
|---|---|---|
| 1 Combat | weapons, targets, lining up, salvage, strikes from orbit | the targets in range, and the wrecks near |
| 2 Mining | the scan, the laser, flying to a deposit, the hold | the deposits found, and the ore aboard |
| 3 Navigation | the system map, cruise, auto-travel, landing and docking | the points of interest at the place the ship is |
| 4 Services | what a station or base offers, docked or on its pad | its services screen: storage, refining, building, fitting, selling, buying, crew, the shipyard |
| 5 Fleet | orders to the other ships | the fleet, and the ships berthed at the yards |

Flying is the same in every mode. See [Controls](#controls) for every key.

## Features

### The frigates and the start menu

There are five frigates to choose from. As each game starts, the start menu offers them, with a
turning picture of each, bars comparing them, and the five captains. The game waits while the
menu is up. Launching with a different frigate starts the level again with it. The menu shows once
a run, and the frigate is kept for the game: its crew, parts and hold go with it, so the pause menu
doesn't change it. The choice is remembered for next time. After the frigate and captain comes the
Customise step, where the ship is painted (see [Painting your ship](#painting-your-ship)).

| Frigate | Kind | Guns | CIWS | Hull / shield | Speed, turn |
|---|---|---|---|---|---|
| Sentinel (the starting frigate) | Gun frigate: all-rounder | 2 ball-mounted guns on its pods | 4 | 6000 / 6000 | 150 m/s, 20°/s |
| Lancer | Fast attack frigate | 2 twin turrets, one on each flank | 2 | 4500 / 5000 | 190 m/s, 28°/s |
| Warden | Heavy escort frigate | 3 twin turrets: forward, under the keel, aft | 4 | 8500 / 8000 | 120 m/s, 15°/s |
| Talon | Strike frigate | 2 heavy twin turrets on its flanks | 1 | 5500 / 5500 | 165 m/s, 22°/s |
| Vanguard | Line frigate | 6 turrets bearing forward: two twins on the foredeck, four ball domes on the flanks; the strongest bow beam | 4 | 9000 / 7000 | 115 m/s, 13°/s |

Every frigate has a bow main gun, at least one CIWS mount, the shield and the mining gear. The
Lancer, Warden, Talon and Vanguard fight with the turrets modelled on them: each traverses on its own
mount and elevates its barrels (the Warden's barrels are part of their housings, so its turrets
traverse as a whole), firing from the barrels' muzzles. Their numbers are in
`Assets/Carrier/Data/frigates.json`.

The four newer frigates started as AI-made models in another paint scheme (`ai models/frigate1.glb`,
`frigate 2.glb`, `frigate3.glb`, `frigate5.glb`). They were repainted in the starting frigate's naval grey, slate
and red (`Tools/Blender/recolour_frigate.py`, kept in `ai models/retextured`), and converted for
the game with their turrets cut out of the hull (`Tools/Blender/convert_frigates.py`, from
`Tools/Blender/frigates_spec.json`).

### Painting your ship

Once the frigate and captain are chosen, the start menu's **Customise** step paints the ship. The
turning picture shows the paint as it is chosen. Drag on it to turn the ship round and over, use
the wheel to zoom in and out, and double-click to put her back on the turntable (it starts
turning again by itself 4 s after you let go). On the pad, the right stick turns her and the
triggers zoom. Done (Enter, or A on the pad) keeps the paint and
launches; Back returns to the ships. The pause menu's **Paint the ship** item opens the same
screen for the ship being flown, and Done paints it straight away.

- **Presets.** Ten ready-made schemes: Fleet grey, Tiger stripes, Arctic splinter, Corsair red,
  Night hunter, Desert digital, Checker, Chevrons, Racing stripe and Hex armour. The factory
  finish is the hull as it was built, unpainted. A logo and lettering can go on the factory
  finish too: choose it, then a logo and type the lettering, and the hull keeps its own colours
  with them on it. Changing anything else (a pattern, a colour other than the lettering's, the
  scale or angle) paints her. Choosing a preset keeps your lettering.
- **Patterns.** 100 patterns: ten families of ten. The families are bands (belly, racing
  stripes, nose, tail, waterline), stripes, chevrons, checks (checker, diamonds, plaid, brick),
  hexagons, dots and rings, waves and scales, woodland camo, splinter and digital camo, and
  tiger stripes, flames and triangles. A slider sets the pattern's scale (25 to 400%) and
  another its angle.
- **Colours.** The pattern mixes three colours: primary, secondary and trim. A fourth colour is
  for the logo and lettering. Each comes from a palette of 24 or from hue, saturation and value
  sliders. The paint keeps the hull's own light and dark, so panel lines and grime show through.
- **Logos.** Twelve emblems, or none, on both sides of the hull toward the bow: star, wings,
  skull, shield, eagle, lightning, anchor, planet, claw, crescent, comet and gear.
- **Lettering.** Up to 12 letters, digits, dashes and spaces, on both sides amidships. They read
  the right way round on each side.
- **Placing them (PLACE).** The PLACE tab (P, or View on the pad) takes the right-hand column in
  place of the colours. For the logo or the lettering:
  - Along and Up move it about the hull, from where the class puts it;
  - Size makes it 40% to 250% of the class's size;
  - Turn turns it (as it reads, on each side);
  - Both sides, Port or Starboard choose where it goes;
  - Put back returns it to the class's own place.
  On the picture, the left button drags it about the hull and the right button turns the ship.
  It stays on the hull's sides: not on the top or the belly.
- **Random and Reset.** Random picks a pattern, three different palette colours and a logo.
  Reset puts back the paint the ship had when the screen opened.

Keys: up/down choose a row, left/right change it (hold to repeat), Q/E step through the pattern
families, T types the lettering, P places the logo and lettering, R is random, Enter or Space is
done, Esc goes back. On the pad: D-pad or left stick, LB/RB for the pattern family, View place, Y
random, X reset, A done, B back. The mouse
can click anything and drag the sliders.

The paint is kept for each class, so a Lancer and a Warden can wear different schemes. A class
not yet painted starts in the last scheme you chose. The self-tests, reels and AI players fly
unpainted unless they are given `-paint`.

The paint is done in the hull's shader, not with differently coloured copies of the ships.
`Carrier/ShipPaint` (`Assets/Carrier/Resources/Paint/ShipPaint.shader`) is URP Lit with the
pattern worked out from where each point is on the ship. It also draws the logo and lettering,
from two atlases drawn by `Tools/Textures/make_paint_atlases.py`. Only the player's ship, the
other players' ships in co-op and the menu's picture get a painted copy of the hull material.
Every other ship keeps the shared material as it was built. A scheme is written as a short code:
`1.<pattern>.<scale %>.<angle>.<primary>.<secondary>.<trim>.<lettering colour>.<logo>.<TEXT>`.
The colours are `RRGGBB`, the logo is -1 for none, and spaces in the text are underscores. For
example, `1.90.100.0.d9731a.1a1a1a.e8dcc0.1a1a1a.8.TIGER-01`. Pattern -1 is the factory finish
with a logo or lettering on it (`1.-1.100.0.ffffff.000000.ff0000.ffd040.3.BC_4000`); the
factory finish with neither is kept as no scheme at all. A game from before this shows pattern
-1 as the first pattern. A scheme with the logo or lettering moved is written as version 2, with
the placement before the text: `along,up,size,turn,sides` for the logo, then the same for the
lettering, so `2.90.100.0.d9731a.1a1a1a.e8dcc0.1a1a1a.8.-20,10,150,30,1,5,-15,80,350,2.TIGER-01`
(sides: 0 both, 1 port, 2 starboard). With nothing moved it is still version 1. A game from before
this shows a version 2 ship in its factory finish.

### Destroyers and the cruiser

Every game starts in a frigate. Five destroyers and two cruisers can be flown once they have
been built at a shipyard and taken command of (see
[Shipyards](#shipyards-destroyers-and-the-cruiser)). Until then the start menu doesn't offer
them, and nor does `-frigate`; afterwards it offers the one the player commands. That holds for
AI players and the reels too: only the self-tests may start in any ship.

- **Destroyers** are tougher than any frigate but slower. They have no bow main gun. They carry
  more turrets (their own, plus ball mounts on the hull), fewer CIWS mounts (one or two), and a
  limited stock of missiles fired from launch cells on the deck.
- **The cruisers** are tougher than any destroyer and have more turrets. They have the bow main
  gun, four or six CIWS mounts and missiles. The Sovereign is the all-rounder; the Dominion trades
  half the missiles, two CIWS mounts and some armour for the heaviest, longest-ranged guns and beam.
- **Crews.** Destroyers need a bigger crew than any frigate (350 to 460), and the cruisers need
  the most (800 and 900). A new ship comes off the slips empty. Taking command of it brings the crew
  across from the ship you were flying, as many as it needs, and the rest are recruited.
- **Missiles.** Each missile fired is one fewer in the magazine. The magazine is refilled when
  the ship docks at a station or lands at a site. Fire them with 4 (M in a level without a warp
  drive) or LB with a target. The ship's console shows the ready cells and the missiles left.

| Ship | Kind | Turrets | CIWS | Main gun | Missiles (cells) | Hull / shield | Speed, turn | Crew |
|---|---|---|---|---|---|---|---|---|
| Halberd | Missile destroyer | 8: a quad mount, four twins, 3 ball mounts | 2 | none | 24 (6) | 12000 / 10000 | 108 m/s, 12°/s | 380 |
| Rapier | Fast destroyer | 7: a single, a triple and two twins, 3 ball mounts | 1 | none | 12 (4) | 11000 / 9500 | 112 m/s, 13°/s | 360 |
| Claymore | Gun destroyer | 8: three heavy singles, 5 ball mounts | 2 | none | 12 (6) | 13000 / 10500 | 105 m/s, 11°/s | 420 |
| Bulwark | Heavy destroyer | 8: four twins, 4 flank mounts | 2 | none | 16 (4) | 15000 / 12000 | 100 m/s, 10°/s | 460 |
| Stiletto | Strike destroyer | 7: one big dorsal turret, 6 ball mounts | 1 | none | 20 (8) | 11500 / 9000 | 110 m/s, 12°/s | 350 |
| Sovereign | Heavy cruiser | 12: eight twins, 4 ball mounts | 6 | 3200/s, 16 s charge | 32 (8) | 26000 / 20000 | 90 m/s, 8°/s | 800 |
| Dominion | Gun cruiser | 12: three triples, five twins, 4 ball mounts | 4 | 3600/s, 18 s charge | 16 (4) | 24000 / 18000 | 95 m/s, 7°/s | 900 |

The seven were AI-made models (`ai models/destroyer1.glb` to `destroyer5.glb`, `cruiser1.glb`,
`cruiser2.glb`), repainted like the frigates and turned to lie bow first along the axis with
`Tools/Blender/align_glb.py`. The Dominion (`cruiser2.glb`) was rebuilt as well by
`Tools/Blender/build_cruiser2.py`: its crooked AI turrets replaced with new ones built square to
the ship, more detail modelled on (a mast, sensor domes, vents, conduits, antennas), and a new
texture baked with strong panel lines, with a normal map of them (the `normalMap` in
`frigates.json`). They were then converted by `convert_frigates.py` (the `ships` in
`frigates_spec.json`), which also gives where their ball mounts and missile cells go.

### The Sentinel

- **Handling.** Faster than a carrier and slower than fighters and drones: top speed 150 m/s,
  acceleration 30 m/s², turn rate 20°/s.
- **Attitude.** The nose pitches up or down by up to 60°, and a level-off command brings it back.
- **Elevator thrusters.** These move the ship straight up or down. Dorsal and ventral thruster
  flares show which way it is pushing.
- **Ships keep clear of each other.** Under an autopilot (auto-travel, auto-flight, the AI wingman, the fleet) a ship
  steers round the other ships in its way rather than through them: it looks a few seconds ahead for any that would
  come closer than the two hulls and a margin, and turns off to one side, easing the throttle for one ahead. The two
  ships always turn opposite ways, in one game or in two (co-op). Ships alongside on the same course, and docked or
  towed ones, are left alone. If two hulls ever do meet, each ship is pushed back out of the other.
- **Engines.** Engine plumes and a hum both grow with the throttle. They are out while the ship is docked or on a tow, and touching down throttles back.

### Weapons

- **Side guns.** There is one ball-mount turret on each side. Each can swing up to 120° from
  straight out, so the two arcs overlap ahead, behind, above and below, and both guns can bear on
  a target there. With a target selected, a gun fires
  only once it is lined up, and never through its own hull (it checks for clearance before each
  shot). Auto-fire can be turned on or off.
- **CIWS.** Four rotary point-defence mounts sit on the top deck by the conning tower. They fire only
  at enemy drones and fighters and at hostile missiles and boarding pods in flight, and each
  targets whatever is nearest and in reach, a missile or pod over a craft unless the craft is less than half as far. A missile takes two
  of their bolts to shoot down, a Vrask boarding pod five. (The Vrask Skink's point-defence guns
  do the same to your missiles: see The Vrask.)
- **Main gun.** The bow beam charges for 10 s: particles are drawn into the emitter and the glow
  builds over a deep, rising growl. It then fires for 2.5 s as a stream of white particles pouring
  from the bow, with a low roar. It fires straight ahead and locks onto the target if the target is
  within 6° of the bow. The HUD shows a charge bar and how far off the bow is.
  Pressing the button again cancels the charge.

### Defence and damage

- **Shield.** A hex bubble absorbs 6,000 damage and recharges at 250 per second after 3 s without
  a hit. When it collapses it stays down for 6 s and comes back at 30%. Each hit leaves a ripple
  sized to its weapon type (projectile, cannon, missile or beam), with a flash and a sound.
- **Hull.** Damage reaches the hull's 6,000 points only after it gets through the shield.
- **Kinds of weapon, and armour.** Each kind of weapon is hard or light on each layer of a ship:
  ion is hard on shields and on components and light on the hull, a penetrator goes straight
  through armour, a nullifier strips shields but barely scratches the hull, and artillery and
  nuclear warheads are heavy on everything. Armour, between the shield and the hull, stops a share
  of each hit that gets through the shield and wears away as it does; a repair (docked) or a
  respawn makes it whole.
- **Components.** A ship's weapons, engines and shield generator each have a condition. They take
  damage from what gets through the shield, on top of the hull's (and ion reaches the engines and
  the shield generator even through a shield that holds). Aim at one (J in combat mode, Back + L3
  on the pad; the target panel shows each one's condition and which is aimed at) and most of that
  damage goes to it; otherwise a little goes to one at random. Below 25% a component is knocked
  out, and stays out until repaired above 50%: the weapons don't fire, the engines give 15% of top
  speed and 30% of acceleration, or the shield drops and doesn't recharge. Components repair
  slowly after 20 s without a hit, and all at once docked or respawned. Their condition isn't
  saved: a ship comes into a game whole.
- **Tractor beams.** The Vrask Snare's tractor beam locks onto a ship within 2.5 km and pulls it
  in at 30 m/s, holding down its speed and turning it slowly stern on to the Snare, until it is
  held 1.5 km off. One beam can be out-flown: at full thrust straight away the ship is faster
  than the pull, and the lock breaks at 3.25 km. Two beams on one ship, or one on a ship whose
  engines are knocked out, hold it fast. The lock also breaks when the Snare is destroyed or its
  weapons are knocked out. While held, the warp drive, docking and landing are refused ("held by
  a tractor beam"). The HUD shows "Tractor lock: N beams" in red at the top of the screen, with
  whether full thrust can break it; a notice says when the lock comes on and when it is gone.
- **Boarding.** Vrask boarding pods fly at a ship like missiles (and the CIWS shoot them down
  like missiles). One that reaches a ship whose shield is down, or under a quarter, breaches the
  hull and puts 8 to 12 breachers aboard; against a stronger shield it bursts for a little
  damage. Boarders fight the crew: each second every boarder overcomes a quarter of a crewman,
  and every crewman who can get at them (four to a boarder) kills a fiftieth of one, so a big
  crew wears a small party down and a small crew is overrun. Half the crew they overcome are
  taken prisoner, half killed. Kill them all and they are repelled, and those they had taken are
  freed. The HUD shows "BOARDERS ABOARD: N" in red with the crew fighting them, and the warp
  drive, docking and landing are refused ("boarders aboard"). A Vrask Fang can clamp its prow to
  your hull and send its own party through: clamped, you crawl at 4 m/s and can't warp.
- **Capture.** Boarders who bring the crew down to its survivors (15% of the complement, the
  fewest a crew is ever left with) take the ship. It isn't destroyed: nothing breaks up and no
  wreck is left. The cargo is seized (the credits are kept), the crew the boarders took are
  prisoners of the Vrask, and after 8 s the survivors bring the ship back to the last place it
  warped to, whole; a notice says "Captured by the Vrask: N of your crew taken". A fleet ship
  captured is lost from the fleet, her crew taken. The Vrask's prisoners are counted and saved,
  and the target display shows how many they hold when a Vrask ship is targeted.
- **Artillery.** The Vrask Maw's spinal gun reaches 13 km (no turret reaches half as far) but
  fires only every 16 s, and its shells are slow: 550 m/s, so 15 to 25 s in flight. Each is
  aimed at where its target will be when it gets there, from the target's course and speed, and
  flies straight to that point: turn or change speed while it is on its way and it bursts where
  you would have been. It bursts 500 m round (1 km across), 700 at the centre and less further out (a fifth of
  it at the edge), on every ship in the blast but the Vrask's own. Its round suits the target: a
  shield nullifier while your shield is up (three times as hard on a shield, light on the
  hull), an armour penetrator once it is down or at armour (straight through the plating), high
  explosive at anything else. In co-op its shells show in every game, and its blasts hit the
  other players' ships through their own games.
- **Nuclear missiles.** The Maw carries two in its silos, no more till it is destroyed and back.
  It launches one only rarely: at a big ship whose shield holds under its shells, or at ships
  bunched together. The missile is slow (320 m/s) and the CIWS can shoot it down (four bolts).
  In space it goes off in a blast 1.2 km round, 3,000 at the centre: with no air to carry a shock
  wave it breaks a frigate's shield but doesn't destroy a whole one. On a world with air it is
  another thing (see the Vrask siege, under Strikes from orbit).
- **Breakup.** When a ship dies, its hull splits into chunks and its turrets break off one after
  another, outer parts first. Then the main blast throws the wreckage outward, where it drifts and
  shrinks away.
- **Frigate destruction and respawn.**
  - While the frigate is destroyed:
    - All its systems shut down: guns, CIWS, main gun, shield, engines and flares.
    - The controls lock.
    - The HUD shows a respawn countdown.
    - Enemies hold their fire.
  - After 8 s the frigate returns to its starting point fully repaired.

### Enemies

| Enemy | Hull | Weapons | Respawn |
|---|---|---|---|
| Heavy cruiser | 3,000 | Cannon bursts, missile salvos and a red beam that charges for 4 s | 6 s |
| Recon drones (2) | 300 each | Blasters | 6 s |

Enemy guns lead their target and have some spread. The enemies fly orbits around the frigate.

### Interface and presentation

- **The ship's console.** A console in the bottom-left corner (drawn at 92% size, so it takes
  about 15% less of the screen) shows the ship's state:
  - **The captain.** An animated portrait of the ship's captain (see below).
  - **Alerts.** A strip that turns red and flashes when the ship is under fire, a missile is
    inbound, the shield is down or the hull is critical. It turns amber when enemies are near,
    with how many and how far, and shows ALL CLEAR otherwise.
  - **Bars.** Shield, hull, thrust (with the speed), the bow gun's charge (and whether it is on
    target), the warp drive (charging, in warp, or locked and why) and the cargo hold (with the
    credits).
  - **Weapon lights.** Whether the guns bear on the target, the CIWS engaging, the missile cells,
    the wing in flight and the mining laser.
  - **What is around.** The target and its range, the nearest place, the landing and docking
    prompts, and the mining laser and sensor.

  The top-left panel now shows only the controls, and H hides it. A target display at the top
  right gives the target's name, range, speed, weapons, threat level and damage taken.
- **The captain.** Her portrait on the console reacts to everything that happens to the ship:
  - she winces when the hull is hit, and is alarmed when the shield is hit, when it goes down, at a
    missile inbound and at first contact with enemies;
  - she is set-jawed as the guns, missiles, wing or bow gun fire, and intent while the bow gun
    charges, in a fight, mining, scanning, charging the warp drive, docking and landing;
  - she smiles at a kill, an arrival, docking, touchdown, a rock mined out and a full hold;
  - she is awed in warp, grieves when the ship is lost, and is determined when it is back.

  The portrait is animated:
  - **Expressions in steps.** Each expression has three steps: a hint of it, clearly it, and all
    of it. A new expression grows through its steps, each blended into the next. On the way to
    another, she first relaxes back down through the steps of the one she is leaving. A shock,
    like a hit, comes on faster.
  - **Life.** She breathes, her head sways a little, and she blinks: eyelids half shut, closed,
    then open again, now and then twice. She mouths each message as it appears, her lips
    parting and opening through two steps.
  - **Hits.** The picture jolts and flashes red when the ship is hit.
  - **Speech.** She says a short line about what has just happened, typed out on the console's
    comms line while her mouth moves. For example: "Shields are holding!", "Missile inbound!",
    "Scratch one.", "Arrived at Jovara.", "Rocks don't shoot back. I like rocks."
    - There are 268 lines for 33 events, in `Assets/Carrier/Resources/Captains/lines.txt`, which
      is easy to edit.
    - A line is chosen at random, and none repeats until all of its event's lines have been
      used.
    - Urgent news (a hit, the shield down, a missile, contact, a kill) can cut in. Anything else
      waits its turn, and she doesn't say the same kind of thing again too soon.
    - She takes command as each level starts, and remarks on the quiet now and then.

  There are five captains to choose from on the start menu: Elena Vasquez, Amara Okafor, Yuki
  Tanaka, Freya Lindqvist and Priya Raman. All are young officers in their late twenties. The
  choice is remembered between sessions. Once the game has started she stays in command for it:
  the pause menu shows her but can't change her.

  The portraits were made with a local [InvokeAI](https://github.com/invoke-ai/InvokeAI) server:
  - Each captain's base portrait came from Juggernaut XL v9.
  - Every step of every expression is an edit of that portrait with FLUX.1 Kontext dev, so the
    face stays the same throughout.
  - Each picture was then lined up with the base portrait (OpenCV, matched on the background and
    uniform), so only the expression moves.

  Each captain has 26 pictures: calm, three steps each of smiling, determined, alarmed, wincing,
  intent, awed and sorrowful, and two steps each of blinking and talking.
- **The bridge officers.** Each of the ship's five stations has an officer of her own (who she
  is, and what she does, is under [the bridge crew](#the-bridge-crew)), with her portrait. She
  wears the captains' uniform with her station's colour of piping instead of their orange.
  - **Her card.** When an officer speaks, her card shows above the ship's console: her portrait,
    her name, rank and station, and her line typed out (in step with her voice, when its length
    is known). The card fades a few seconds after she finishes. Her answer is then on her card
    only, not a notice as well.
  - **The animation** is the captain's (`PortraitAnimator`, which both use): she mouths the line
    and blinks, and smiles, is determined or is alarmed with the news. A mood she has no
    pictures for is shown as the nearest she has (a wince as alarm, intent as determination).
  - **Taking turns.** When officers talk in turn, their cards take turns as well: each waits
    until the line before it is said, and one waiting more than 12 s is dropped. An officer's
    next line keeps her card up.
  - **Her pictures.** Each officer has 14: calm, three steps each of smiling, determined and
    alarmed, and two steps each of blinking and talking, in
    `Assets/Carrier/Resources/Bridge` (`<officer>_neutral.jpg` and
    `<officer>_<mood>_<step>.jpg`). They were made as the captains' were, by the scripts in
    `Tools/Portraits`, which work against any InvokeAI server (`--host`, by default
    192.168.1.35:9090):
    - `officers.py` makes the base portrait with Juggernaut XL v9, gives her uniform her
      station's colour with FLUX.1 Kontext dev (that is her calm face), and makes every step of
      every expression as a Kontext edit of the calm face. `candidates` makes a few base
      portraits to choose from, and `redo` makes one picture again with a new seed (an edit
      now and then moves her head, makes it bigger, or barely changes her face). `made.json`
      records the seed of every picture in the game;
    - `align.py` lines each picture up with her calm face (OpenCV: on the background and
      uniform, or on her head, whichever leaves her head stiller), crops the captains'
      head-and-shoulders framing and writes the 384x384 JPEGs (quality 90) into the game. It
      calls out any step whose head still moves, and prints where her eyes and mouth are, for
      `Officer.Roster`;
    - `preview.py` makes a contact sheet of them all, to look over.
- **Camera.** The orbit camera can be dragged with the mouse or turned with the right stick, and it
  zooms.
- **Gamepad.** A connection toast appears when a pad is plugged in or unplugged, and the pad rumbles
  when weapons fire and when the frigate is destroyed.
- **Help.** An on-screen help list shows only the controls that work on the current ship, and the
  text size can be changed.
- **Pause menu.** Esc or P (Start on the pad) pauses the game and opens a menu with Resume,
  Restart, Sound on/off, Star system, Co-op, the HUD's settings, the voices (Wingman voice, Bridge crew
  voice) and Quit. Restart and Quit ask you to press
  them a second time to confirm. **Star system** shows the system you're in; Enter (or
  left/right, or a click on its < or > side) picks another of the systems in this build and asks
  "Move to the Nine Hells? Your hold, credits and parts there are that system's save": press it
  again within 8 s to go. Your frigate and captain go with you, this system's save is written
  first, and in co-op the connection goes too (the server puts you in that system's room). The
  choice is kept for the next time the game starts. The captain in command is shown below the menu (chosen on the
  start menu; she can't be changed once the game has started).
- **Setting up the HUD.** In the pause menu, kept for next time:
  - **The captain** shown or hidden: without her portrait the console is narrower, the ship's
    state and the comms line still on it.
  - **HUD size** (left/right on its row, or click its < side for smaller and its > side for
    bigger; + and − in the game, Back + D-pad ↑↓ on the pad):
    everything drawn on screen, smaller to see more of the game, or bigger, in steps of 15%
    from 55% to 295% (100% always one of them). Enter on the row goes a size up, round to the
    smallest after the biggest. The pause menu itself never grows past the screen's height.
  - **The bridge officers** shown, or text only: without their cards, what the officers say is
    shown as text (a notice, and a line on the comms line) instead.
  - **The fleet's panels** shown or hidden: down the right side, below the target's, a small
    panel for each ship of the fleet with her name, her state (under fire, engaged, under tow
    or all clear, the panel's edge coloured to match), her hull and shield, her guns (how many,
    how many firing) and what she is doing.
  Tests, reels and AI players use the defaults and keep nothing.
- **Sound.** Sound effects come from a sound library, with several recordings of each so repeats
  don't sound identical. Any sound with no recording is synthesised in code instead, and the
  frigate's bow beam is always synthesised. A master limiter stops the mix from clipping.
- **Music.** A playlist of 26 calm tracks and 24 combat tracks, from the Space and Science
  Fiction Music Packs (Vol 1 and 2), Sci Fi Fantasy Music and the Space Journey Music Pack, all
  brought to the same loudness (`Tools/Audio/stage_music.sh`).
  - It plays the calm tracks while it is quiet, and crossfades to the combat tracks while
    fighting is going on nearby, then back. A piece with both a calm and a combat arrangement
    carries on in step in the other one.
  - Whichever is playing, it changes track every one to three minutes, the next fading in as
    the last fades out. It goes through all of a list, shuffled, before it plays one again.
  - The pause menu turns the music on or off (the rest of the sound goes on; kept for next
    time), and its Song row skips to the next song or back to the one before (left/right, or
    click its < or > side). Shift+N is the next song anywhere in the game.
  - Only the tracks playing are loaded; on Windows they stream from the disk.

### The original carrier

The game began with a carrier. Its prefab, and its fighters, drones and dropships, are no longer
built; its hull lives on as the enemy dreadnought. The code for a ship with a hangar (launching
craft and giving wing orders) is still there but no ship uses it now.

### Second game: Asteroid Ambush (deprecated)

A separate build (`AsteroidAmbush.exe`) set in an asteroid field near a gas giant. Deprecated:
see [Deprecated games](#deprecated-games-carrier-demo-and-asteroid-ambush).

- **The field.** The frigate starts at one end of a 3 km asteroid. Around it are about 230
  smaller rocks, a boulder, and the drifting wreck of a bigger ship of the frigate's class with
  a cloud of tumbling debris. Every rock is generated from a seed when the level loads.
- **Cover.** Asteroids and wreck sections block shots, beams, missiles and line of sight. Guns
  won't fire at, and enemies won't shoot at, a ship hidden behind one. The HUD shows how many
  enemies can see the frigate. The frigate can't fly through rock: it scrapes along the
  surface, losing speed and taking a knock on the shield.
- **The ambush.**
  - Four fighters wait out of sight under the far end of the big asteroid. They attack as soon
    as one of them can see the frigate.
  - Ten seconds later the heavy cruiser and two drones come out from behind the boulder.
  - The music switches from a quiet travelling track to a battle track the moment the ambush
    is sprung.
- **Enemy pilots.** Fighters and drones make attack runs and break away. The cruiser holds a
  stand-off range and circles. Any of them retreats behind the nearest rock or wreck when its
  hull runs low, then comes back. Destroyed enemies respawn where they were hiding and rejoin
  the fight.

### Third game: Star System

A separate build (`StarSystem.exe`, and a web version) set in the Kestrel system, a whole star
system to travel around.

- **The system.**
  - It contains the star Kestrel and six planets: volcanic Cinder, desert Ochre, ocean
    Thalassa, Pelagia (the pirates' water world), the gas giant Jovara and icy Glacis. The
    planets and moons are in `Assets/Carrier/Data/star_system.json`.
  - Six moons circle Thalassa and Jovara.
  - There are three asteroid fields: the Inner Belt, the Jovara Trojans and the Outer Drift.
  - Two comets are on long orbits: bright Comet Iskra close to the star, and faint Comet
    Mirren far out.
  - Ten stations, bases and installations have been built (see below), five industrial sites
    (refineries and factories: see Industry), ten settlements (colony stations, cities,
    military and industrial bases: see Crew and the settlements), and six launch structures on
    the planets and moons.
  - The frigate starts near Thalassa.
- **Real sizes.** The planets are hundreds of kilometres across and millions of kilometres
  apart, and the mini-warp crosses the gaps (16 seconds at most).

  | Body | Across | From the star |
  |---|---|---|
  | Cinder | 320 km | 1.1 million km |
  | Ochre | 480 km | 1.8 million km |
  | Thalassa | 640 km | 2.6 million km |
  | Pelagia | 440 km | 3.0 million km |
  | Jovara | 1,000 km | 3.6 million km |
  | Glacis | 840 km | 4.6 million km |
  | The moons | 90 to 280 km | 1,400 to 3,100 km from their planets |
  | Kestrel (the star) | 100,000 km | |

  - **Precision.** A float holds a position to the centimetre only within a few hundred
    kilometres of the origin. So where everything is in the system is worked out in doubles
    (`Double3`, `OrbitalSystem`), and the world is drawn round the frigate: the origin is moved
    back to it whenever it strays 20 km from it, and all through a warp. Ships and other free
    things far from the frigate are kept in doubles in their orbit's frame until it comes back.
    Co-op games send positions in the system's doubles.
  - **Seeing far.** The camera sees out to 1,200 km. A planet, moon or the star further than
    500 km off is drawn nearer and smaller in the same proportion, which looks the same from the
    camera (`ScaledSpace`), and is lit from where it really is.
  - The level is laid out small, about 6,500 km across, with every orbit 800 times its laid-out
    size (`StarSystemData.LayoutScale`, `CarrierBuilder.DistanceScale`).
- **The sky.** One skybox material, drawn by the game's own shader (`Carrier/SpaceSky`), in
  three layers:
  - **The far nebula.** `TC_Space`, as before, but graded: darker between the stars and brighter
    in the galaxy's band (exposure, a black level, a contrast curve and a soft ceiling, so bloom
    is left to the stars). The shader picks its mip level itself, so the texture doesn't shimmer
    and shows no seam where it wraps round.
  - **The galaxy's masks.** OrbitalBase's night-sky masks (`T_StarsMasks01/02`): a band of
    nebula clouds with its small stars and dark dust along the nebula's own band of the galaxy,
    and a band of bright knots across it, each tinted and turning very slowly (about a
    hundredth of a degree a second) so the layers drift apart.
  - **Point stars.** Made in the shader, per cell of a cube round the sky, so there's no texture
    to stretch: a few thousand bright ones and many faint ones. The brightest are HDR (up to 4)
    so bloom makes them crisp points; they twinkle a little, and a few are red or blue. Each is
    drawn about a pixel wide whatever the screen, and dims as its pixel grows, so ships'
    reflections of the sky aren't blown out.

  The Nine Hells has a sky of its own (`Space_Skybox_NineHells`): turned, so the galaxy crosses
  it elsewhere, its nebula warmer, its clouds ember red, its knots gold and its stars different.
  Without the masks staged, the sky is the nebula and the stars alone.
- **Orbits.** Everything moves on its orbit, at real speeds: the planets take days to weeks to
  go round the star, the moons hours.
  - **Kepler orbits.** The planets go round the star, and the moons and the orbiting stations
    round their planets. Each period follows from Kepler's third law (T² ∝ a³), with the star's
    mass set by Thalassa's year of 30 days.

    | Body | Period |
    |---|---|
    | Cinder | 8.4 days |
    | Ochre | 18 days |
    | Thalassa | 30 days |
    | Jovara | 49 days |
    | Glacis | 73 days |
    | Selene round Thalassa | 18 h |
    | The orbital battery round Cinder (a polar orbit, 120 km up) | 2.6 h |

  - **Comets.** They follow long ellipses. Iskra starts at its closest to the star and swings
    out fast, its tails turning to stay pointed away from the star. Mirren starts at its
    farthest and moves slowly.
  - **What goes with each body.** Everything on or round a body goes with it: bases, launchers,
    moons, stations, the asteroid fields' rocks and bases. So do the enemy patrols posted there.
  - **The frigate's frame of reference.** Wherever the frigate is (in a planet's, moon's,
    station's or field's reach), that place stays still and the rest of the system moves round
    it. Fights, shots and landings near it behave as before. A warp to a moving place arrives
    where the place has got to, and a take-off returns to the same spot over the planet.
  - **The system map** shows it all moving: the orbits, the comets' ellipses, and the five
    Lagrange points of Thalassa and Jovara. The info panel gives each place's period.
  - **Lagrange points.** They move with their planets, at the real positions.
    - L1 and L2 are at the edge of the planet's Hill sphere, r(μ/3)^⅓ from it. Thalassa's L1 is
      12,000 km sunward.
    - L4 and L5 are 60° ahead of and behind the planet.
    - L4 and L5 are stable, because Jovara is under 1/26 of the star's mass. The Trojan rocks at
      L4 and the depot at L5 swing very slowly round their points: one swing takes the planet's
      period divided by √(27μ/4), about thirty years at Jovara's real mass.
    - L1 is unstable. The observatory drifts off it, faster and faster, by a factor of e about
      every two days, and fires its thrusters to get back.
- **Launch structures.** Each is a warp destination, arrived at from above, with a landing pad
  by it on the surface. Each turns with its world, launching payloads that leave a glowing
  trail into space.

  | Structure | Where, and why there |
  |---|---|
  | Space elevator | Thalassa turns once in 6 hours, so its geostationary orbit is 400 km up (720 km from its centre). A tether runs from a sea platform on the equator up to the Highport there, and on to a counterweight, with climbers riding it |
  | Launch loop | Thalassa: a cable loop held up 350 m over the sea between two stations 4.5 km apart; payloads ride the top and are let go |
  | StarTram | Ochre: a maglev tube along the desert, then rising 900 m out of the thin air, tethered down |
  | Spin launcher | Ochre: a vacuum centrifuge whose arm whirls a payload up and lets it go into a launch tube |
  | Mass driver | Selene: a 1.7 km electromagnetic catapult across the airless moon, flinging ore buckets off it |
  | Slingatron | Steropes: a spiral track 700 m across; payloads spiral outward, faster each turn, and leave along a ramp |
- **Comets.** Each comet is a dark, lumpy nucleus of dirty ice inside a glowing coma, with the
  two tails real comets have, both pointing straight away from the star:
  - a thin blue ion tail, blown straight out by the solar wind, with rippling streamers;
  - a broader yellow-white dust tail, which curves back along the comet's path because the
    dust is pushed more gently and falls behind.

  A trail of debris, lumps of ice and grit shed by the nucleus, lies along the start of the
  dust tail. Iskra, close to the star, has tails 60 km long; Mirren's are shorter and fainter.
- **Mining.** The frigate carries a mining laser, a mineral sensor and a cargo hold.
  - **Mineral sensor** (V in mining mode, Y on the pad). It always picks up traces of the deposits within range: 12 km in
    space, 5 km on a planet's surface. A scan sends out a pulse that sweeps out to full range in
    2 seconds. Each deposit it finds is marked on screen for a minute, with its main minerals,
    how many tonnes are left and how far it is.
  - **Mining laser** (Z in mining mode, A on the pad). A turret under the bow cuts ore out of the nearest deposit within
    1.5 km and draws it back aboard in a stream of glowing grit, 8 tonnes a second. When a
    deposit is mined out it moves on to the next one in reach; a small rock (under 80 m
    across) breaks up. It passes over a deposit it can't get a clear line to, and stops when
    the hold is full.
  - **Choosing a deposit.** In mining mode, the menu (Tab) lists the deposits the scan found,
    nearest first: what each is, its two most valuable minerals, the tonnes left and how far it
    is. Choosing one makes it the laser's: it cuts that one while it is in reach, rather than
    the nearest. C (X on the pad) then flies the ship to it: to an asteroid or a comet right up
    to the rock, easing off over the last few hundred metres and cutting every engine within
    100 m of it (or as close as the hull lets her); over a planet's surface to within the laser's
    reach, climbing clear of the ground first. The chosen deposit is marked on
    screen. The wheel chooses in the menu too, with the pointer over it (it zooms the camera
    elsewhere).
  - **Ordering and filtering the deposits.** O orders the menu's deposits nearest first, most
    valuable first (credits a tonne times the tonnes the rock started with, not what is left,
    so the rows don't move while the laser cuts) or richest first (credits a tonne). F lists
    only the deposits with one mineral in them: each mineral the scan found in turn, the most
    valuable first, then all of them again; with a mineral chosen, "most valuable" and
    "richest" count that mineral alone. The menu's heading shows both, and a deposit's row its
    worth when ordered by it. Both apply before the menu is cut to its first 20, so the most
    valuable rock in a field of a hundred is listed however far off it is, and T / Shift+T go
    through the deposits in the same order. Both are kept between sessions (the self-tests
    and AI players keep their own, and always start nearest first, all minerals). O and F
    work with the menu open or shut, in mining mode. Tests: `MiningListTests` (the order and
    the filter), `ModeMenuWheelTests` (the wheel) and the `system` stage's mining section.
  - **Cargo hold.** It holds 600 tonnes. I lists what is aboard and what it is worth; J
    jettisons the cheapest mineral to make room for better. The menu lists the ore aboard too,
    and ejects whichever is chosen (Enter, or J). In a co-op game, G hands the one chosen to
    the nearest AI wingman within 50 km (see ore between ships, in [Co-op comms and AI wingman](#co-op-comms-and-ai-wingman)). The cargo is
    lost if the frigate is destroyed.
  - **What there is to mine.** Every rock, moon and comet has minerals in it, and so does the
    ground of every world the frigate can land on: one to three veins in each 5 km area.

    | Where | What it is made of |
    |---|---|
    | C-type asteroids (carbonaceous) | Silicates, carbon, water ice, iron, nickel, sulfur, a little cobalt |
    | S-type asteroids (stony) | Silicates, iron, nickel, magnesium, aluminium, titanium, copper, traces of silver and gold |
    | M-type asteroids (metallic) | Iron and nickel, with cobalt, copper, platinum, palladium, iridium and gold |
    | Comets and their debris | Water ice, carbon dioxide, methane and ammonia ices, silicates, carbon, deuterium |
    | Moons | Silicates, aluminium, iron, titanium, magnesium, rare earths, uranium, helium-3 |
    | Cinder (volcanic) | Sulfur, iron, copper, gold, uranium, platinum and diamonds |
    | Ochre (desert) | Iron, aluminium, copper, titanium, lithium, rare earths, uranium, silver, gold |
    | Thalassa (ocean) | On the islands: ores, silver and gold. Under the sea: heavy-water brine (deuterium, lithium) |
    | Jovara (gas giant) | Gas pockets in the cloud tops: hydrogen, helium, ammonia, methane, deuterium, helium-3 |
    | Glacis (ice giant) | Water, methane and ammonia ices, deuterium, helium-3 and diamonds |

    How much a deposit holds depends on its size: from about 80 tonnes in a small rock to
    1,500 in the biggest, and far more in a moon or a comet's nucleus. Restarting the level
    fills every deposit again.

  The frigate has the same gear in the two deprecated games. In Asteroid Ambush the rocks can
  be mined too.
- **Stations, bases and installations.** Each one is a warp destination of its own.

  | Place | What it is |
  |---|---|
  | Thalassa Highport | A space station: a habitat ring 1.4 km across, turning slowly round its docking hub, at the top of Thalassa's space elevator |
  | Deepcut Station | A mining base dug into a big rock at the edge of the Inner Belt: refinery towers, ore tanks and a mass driver |
  | Corsair Haven | A pirate base in a rock at the edge of the Outer Drift, with six gun emplacements round it (hostile) |
  | Cinder Orbital Battery | Orbital weapons over Cinder's north pole: three gun platforms (three turrets and missiles each) and a beam lance (hostile) |
  | Brontes Shipyard | A drydock in orbit of Brontes, with a destroyer half built inside its gantries |
  | Ochre Relay | A communications relay over Ochre: three big dishes on a 480 m mast |
  | Thalassa L1 Observatory | At the L1 Lagrange point between Kestrel and Thalassa: a 600 m sunshield, and a telescope in its shadow |
  | Jovara L5 Depot | A propellant depot at Jovara's trailing Lagrange point, L5, 60 degrees behind the planet (the Trojans are at L4) |
  | Selene Base | A colony on the surface of Selene: domes, habitats, a control tower and tanks round a landing pad |
  | Cinder Fortress | The corsairs' stronghold on the surface of Cinder (hostile) |

  - **Docking** (K, Back + B on the pad). (The ore is sold on the services screen's SELL page,
    at a market.) Within 1.6 km of the berth of a station or base, and out of combat, K brings
    the frigate in to it. Farther out, but where a warp or an auto-flight there leaves the ship
    (a few kilometres off: Deepcut at the edge of the Inner Belt, the Lantern Arcology, Kestrel
    Deep Yard), K flies her in to the berth first, round to its open side, then docks: it
    doesn't land on the field or the body nearby. The last of the way in is flown by the docking
    computer, with no fade: it lines her up at a point 300 m out along the berth's way in, then
    takes her in, down onto a pad from over it on the lift thrusters or nose first into a pier,
    and draws her in the last few metres (about half a minute to a minute; the HUD says which
    step it is on). Steering, moving the throttle or a fight calls it off; if it gets nowhere
    (blocked for 15 s, or over two and a half minutes) it finishes the old way, with a fade. The
    fleet waits outside while she docks. There it is repaired, hull and shield, and where there
    is a market (all but the shipyard) the whole hold is sold. The HUD keeps the credits. K
    again undocks, and the ship pulls away under its own power, up off a pad first.
  - **The hostile ones fight.** Their guns are cold until the frigate comes within range in
    plain sight: 5.2 km of Corsair Haven's guns, 6.5 km of the battery's platforms. Then
    everything that can see it opens fire, and the warp drive is locked. Each gun and platform
    can be targeted and destroyed; destroyed platforms come apart, and all of them are rebuilt
    after two minutes or so. Out of range, they go cold again.
  - **Bases on the surfaces.** Selene Base and Cinder Fortress can be seen from orbit.
    Warping to one arrives straight above it, and landing from there (K) comes down beside it:
    by Selene Base's landing pad, or 2.6 km from the fortress, facing it. On the ground they are
    bigger, with two rings of buildings. The fortress has a ring of gun batteries and missile
    sites, tanks, and a gunship and fighters on its pad.
- **Places and points of interest.** The system map warps to **places**: the star, the planets,
  the moons, the asteroid fields, the comets, the Lagrange points, and what is built out in deep
  space on its own (the Kestrel Deep Yard). Everything else is a **point of interest** at a
  place: a base on a planet or moon, a station or battery in orbit close by, a base in an
  asteroid field. The map lists the points of interest at the place chosen.
  - **Landmarks.** Every planet, moon and asteroid field has more points of interest than its
    bases. A planet or moon with a surface has a site in its northern and in its southern lands
    (fly there, or K to fly there and land) and a high orbit over its pole; a gas giant, a high
    orbit over its pole and one over its equator; an asteroid field, its dense cluster and its
    outer rocks.
  - **At a place**, in navigation mode, the menu (Tab) lists its points of interest, nearest
    first (a place that is itself somewhere to dock, out on its own like the Lantern Arcology
    or Kestrel Deep Yard, is listed too, so K flies in and docks there), with how far each is,
    roughly how long the trip takes, and whether it has a pad or a
    berth.
  - **Auto-travel.** Enter flies the ship there by itself, in real time: no warp and no fade.
    Round a planet it cruises along the great circle on a glide slope, as high above the
    destination as there is still way to go (cruise is faster higher up), so it comes in fast
    and slows smoothly, the throttle easing off at the end. Across a field it flies straight.
    K flies there and then lands on that base's pad (the auto-lander takes her down) or docks
    at the station. Enter to a station ends in docking range, on the open side of its berth
    ("Arrived at Hollow Rock: K docks"); the distance shown for a station is to its berth. On the
    way in, the ship keeps clear of the rock or hull the berth is built into, going round it by
    the open side, and if it gets stuck it backs off and tries another way (three times, then it
    says so). K pressed while flying to a station docks there, even where the ship is nearer the
    middle of the asteroid field than the station. Landing or docking any other way ends the
    trip. The trip takes time: a few minutes round a planet. Auto-travel goes only to the points
    of interest at the place the ship is at; the map warps to the others.
  - **By hand.** C sets the course without flying it. The point of interest is marked on screen
    with its distance and the time to it at the speed the ship is making, or with a pointer at
    the screen's edge when it is behind. The menu opens on the course, so Tab, then Enter, flies
    it (A on the pad). X stops an auto-travel (and calls off the auto-lander if it is taking her
    down), and so do taking the helm, moving the throttle and changing mode; the course stays
    marked. A course is forgotten once the ship has warped somewhere else.
  - An AI player's "warp to" order, and the self-tests, still warp straight to a point of
    interest with the drive.
- **System map.** M (R3 on the pad), in any mode, opens a top-down chart of every place the frigate can go,
  with their orbits and the frigate's own position and heading. Stations and installations are
  small squares, bases and Lagrange points diamonds. For the chosen destination it shows what
  it is, the distance and how long the trip will take. Pick a place and warp from the map.
  It opens on the place the ship is at.
  - **Moving round it.** The wheel zooms about the pointer, and + and − about the middle. A drag
    moves the view: with the left button once the pointer has moved 6 pixels, or with the right
    or middle button. Shift and the arrows (or WASD) move it too, for as long as they're held.
    Home shows the whole system again. A click counts when the button is let go, so a drag never
    chooses what it started on. On the pad the right stick moves the view and the triggers zoom.
  - **Planets and their moons.** The moons are a few thousand kilometres from their planets, and
    the planets millions of kilometres from the star, so at the whole system's view a moon is
    drawn on its planet. Until the view is zoomed in far enough to draw it apart, a click there,
    the pointer, Tab and the arrows all take the planet, and the moon's name is left off. At a
    moon, the map opens on its planet. For a planet, the panel lists its moons, then its own
    points of interest, then each moon's ("At Selene: Northern Reach, Southern Reach, High
    Orbit").
  - **The local map.** With a planet or moon chosen, or the ship at one, LOCAL MAP shows beside
    WARP (L, or Y on the pad). It shows the planet, its moons and every point of interest round
    them, the planet and moons at their size. It's centred on the planet and kept there as it
    goes round, zoomed so the outermost moon fits. A high orbit is straight over the pole, so
    seen from above it would sit on the planet's middle: it's drawn just off the disc instead.
    Choose with a click, Tab or the arrows. WARP warps to a moon or a point of interest. On a
    point of interest at the place the ship is at, the button reads FLY TO, and flies there in
    real time as navigation mode's menu does; the ship stays in navigation mode, even when the
    map was opened from another mode. WARP is beside it, to jump there instead (Shift+Enter, X
    on the pad). BACK, Esc or L (B or Y on the pad) goes back to the system map. (Outside the
    map, L is still level-off.)
  - **Zooming the local map.** It zooms and moves with the system map's controls: the wheel
    about the pointer, + and −, a drag, Shift and the arrows, the triggers and the right stick.
    Its view is its own, kept relative to the planet, so zoomed in it still goes round with it.
    It goes from the whole moon system in to about 200 km across, so a station in low orbit, a
    wreck and the surface sites come apart. The title shows the zoom; Home fits it again. It
    opens fitted each time.
  - **Warping to a waypoint.** On the local map, a click on empty space (not on a point) puts a
    waypoint there, level with the planet: beside a station, short of a moon, near a wreck. WARP
    (Enter, or a second click on it) warps there, and the ship drops out right at it. It's a spot
    in the planet's frame, so it goes round with the planet; it isn't a place, so it isn't on
    the place lists or the voice commands. One inside a planet or moon, or too near its surface,
    is moved straight out to a safe height (12 km over it, or 5% of its radius for a big one),
    and the panel says so. Within 1.5 km of the
    ship it's "already there". A click on a point, or Esc, takes it away, and so does leaving
    the local map. The pad can't put one (there's no pointer).
  - **Your side's ships.** The other players' ships (cyan), the AI wingmen (orange) and the
    fleet's ships (green) are on it too, each with its heading and name. Click another player or
    a wingman (its arrow or its name: in formation the arrow is under the frigate's own), then
    WARP (or double-click it), for a mini-warp to them: the ship drops out close by, astern of
    them and to one side. (Not to one down on a planet, nor to one already within 3 km; the
    fleet flies with you.) Navigation mode's menu (Tab) lists them too, under ALLIES: Enter
    mini-warps to the one chosen.
  - **AI wingmen** do the same: one left more than 15 km behind its leader mini-warps to them.
- **Mini-warp.**
  - The ship turns onto its destination and charges, with sparks streaming into the hull.
  - It jumps with a flash and a shockwave ring, then crosses the distance with streaks of
    starlight rushing past. The route bends round any planet in the way.
  - Longer trips take longer.
  - The drive is locked in combat: while an enemy that has left cover is close by, or for a few
    seconds after the ship is hit. Taking fire while charging cancels the jump.
- **Encounters.**

  | Where | Who |
  |---|---|
  | Jovara Trojans | Raiders: four fighters and two drones hidden in the rocks |
  | Outer Drift | A pirate cruiser and two drones hidden in the rocks |
  | Cinder | Corsair patrol: a cruiser and two destroyers |
  | Cinder Orbital Battery | Three gun platforms and a beam lance |
  | Cinder Fortress (on the ground) | Gun batteries, missile sites, tanks, a gunship and fighters |
  | Corsair Haven | Six gun emplacements |
  | Glacis | Dreadnought battle group: a dreadnought and two escort destroyers |
  | Comet Mirren | Vrask raiders: two Snares, a Fang, a Maw and two Skinks, hidden round the comet |
  | Vrask Siege Group (over Port Ochre) | A Maw and two Skinks on station, shelling the city every two hours |

  **The Vrask.** An alien faction, lizard-like, who take prisoners, drain their life and capture
  ships. Their raiders lie in wait round Comet Mirren, far out from the corsairs' haunts, for the
  ships that come to mine its ice, and spring at 4 km. They are the first enemies with shields,
  and their hulls are armoured with ablative plates you can see: as you wear the armour down,
  plates blow off the hull, the one nearest your hits first, glowing hot as they tumble away
  (16 on a Maw, 12 on a Snare, 10 on a Fang, 8 on a Skink). Their armour never comes back in
  a fight; out of one (no hit for 90 s and none of your ships within 15 km) they grow it back,
  2% a second, plates and all. Each of their four ships has its own job: the **Snare** strips
  shields with ion fire from medium range, bow on; the **Fang** makes fast runs with heavy guns
  and missiles; the **Maw** holds well back and shells what the others spot with its spinal
  artillery, and carries two nuclear missiles; the **Skink** screens the others with eight
  rapid-fire guns that shoot your missiles down, and runs ahead as the group's eyes. They fight
  as a group, in a set order (see The Vrask, under Features). They are hostile like the pirates,
  shown as "Hostile: Vrask" on the target display. Their numbers are in
  `Assets/Carrier/Data/vrask.json` (see `docs/allships.md`).

  **The Snares' capture.** The Snares hold about 1.8 to 2.2 km off (1.45 to 1.8 km while one holds
  you) and don't close. Their ion fire
  goes for your shield generator, then, with the shield down, your engines. Once the engines are
  knocked out, or you are crawling with your shield down, a Snare locks its tractor beam on you
  and pulls you in (see Tractor beams). Two Snares work as a pack: one keeps up the ion fire and
  the other holds you in its beam and turns its guns on any other ship that comes near. Close to
  within 900 m and a Snare breaks away, to come back in at its range. A Snare that holds a ship
  whose shield is down launches two boarding pods at it every 30 s (see Boarding).

  **The Fang's assault.** The Fang goes first for a ship the Snares hold or have disabled. It
  comes in fast from an odd angle: from well above or below you, or out from behind another
  Vrask ship. Its heavy guns aim at your weapons, and as it closes it launches a wave of three
  boarding pods every 18 s once your shield is under half. With your shield down it slows to
  your speed and clamps its prow to your hull, sending a party of 12 through, and holds you
  there while they fight. It casts off when they are repelled, your ship is taken, or its own
  hull is under 30%, flies clear and comes round again.

  **The Maw's bombardment.** The Maw keeps 8 to 12 km from its target, on the far side of the
  rest of the Vrask, bow on, and once there hardly moves. It has no firing solution of its own:
  it fires only at a ship one of the others has within 6 km (a Snare, the Fang), or a Skink
  within 9 km, so kill the ships near you and its shells stop. Two Maws fire their salvos together, on one beat.
  Its shells go for your shield generator while your shield is up, then your weapons. Come within 3 km and it falls
  back toward its escorts, slowly: it is the slowest ship in the system bar the dreadnought.

  **The Skinks' screen.** Each Skink flies a loose patrol 1.5 to 2.5 km round the Maw or a Snare
  that holds a ship. Your missile on its way to one of the group, your fighters and drones, or
  your ship near the Maw (within 3 km, or closing on it within 6 km), and a Skink goes for it at twice its acceleration,
  across a missile's path; its guns take your missiles and craft before anything else, and two
  of its needles bring a missile down. While the group closes in, the Skinks run ahead as its
  eyes (they see 9 km). A light or damaged ship that runs, they chase, in fast hit-and-run passes.

  **They come back, location by location.** Each band is a location. Every 5 minutes, the
  destroyed enemies of a location spawn there again, back in their hiding places. But once all
  of a location's enemies have been destroyed, none spawn there for 10 minutes: the place stays
  clear (a notice says so), then they all come back and the 5-minute spawns go on. In co-op the
  host's game decides it, as it does the enemies.

  The map marks the planets with capital ships on station as hostile. Enemy markers show for
  ships within 30 km. The capital ship groups at Cinder and Glacis wait on the way in, a few
  kilometres past where a warp drops the ship, straight ahead and a little below it. The planets go round
  over days and weeks, so the way in from anywhere turns with them. Whenever the warp drive
  charges for the planet, or for a base on it or a place in orbit close by, a group lying in
  wait out of sight moves onto that warp's way in.
- **Salvage.** Whatever hostile is destroyed (a ship, a fighter or drone, a gun emplacement, a
  battery platform) leaves a wreck: a few of its scorched pieces drifting where it died. A wreck
  holds steel plate, aluminium sheet and copper wire by its size, and a capital ship's wreck holds
  a ship part half the time (armour plating, a turret mount, fire control...). In combat mode the
  wrecks near are marked on screen, and the combat menu (Tab) lists them under WRECKS, with what
  they hold and how far they are. Choose one, fly within 1.5 km of it and press Z (Back + X on the
  pad): the salvage beam strips it into the hold over a few seconds, as much as there is room for.
  What it brings aboard is the industry's own goods, stored, sold or built with like any other.
  A wreck lasts 15 minutes. Wrecks aren't shared in co-op: each player salvages their own, and an
  AI wingman told to (`Wingman, salvage`) strips its own copies and sells what it takes (see the
  wingman's orders).
  - Which wreck Z takes: the wreck of the ship that was targeted when it was destroyed (while
    nothing else is targeted), then the one chosen in the menu, then the nearest within 30 km. One out of reach is flown
    to, and salvaged on arrival.
  - In the menu, Enter or Z on a wreck salvages it (flying there first if need be), whatever
    else is under way: the beam moves to it, or the flight turns to it.
  - When Z can't salvage, it says why: the hold is full, the ship has no hold, she is lost, or
    there is nothing left in the wreck.
  - In combat mode, K doesn't land while a wreck is being salvaged or flown to, or the
    target's or the chosen one is in the beam's reach with room in the hold: it says Z salvages
    it. Otherwise K says which world it is landing
    on before the fade (near an asteroid field, the field's own rock).
- **Capital ships.**

  | Ship | Length | Hull | Weapons |
  |---|---|---|---|
  | Destroyer | 153 m | 2,200 | 2 triple cannon turrets |
  | Dreadnought | 702 m | 18,000 | 8 triple cannon turrets and a beam |

  Each turret tracks and fires on its own and breaks off when the ship comes apart. Capital
  ships hold a stand-off range and circle, and their shots don't hit each other.
- **The sea.** On the ocean worlds (Thalassa and Pelagia) the frigate can go into the water.
  - **Splashdown.** Coming down on the sea, the descent eases near the water and the ship
    splashes down: spray is thrown up along the hull and a ring of foam spreads out round it.
  - **Afloat.** It sails on the surface like a surface ship, at 60% of its top speed, riding
    the swell with its nose level. It leaves a wake: churned water astern and bow waves rolling
    out to either side, with spray off the bow when it goes fast. The elevator thrusters
    pushing up (Space, RT) lift it off the water.
  - **Under water.** Held pushing down (Ctrl, LT) for a moment afloat, it dives, with a splash
    and the water boiling round the hull as it goes under. Under water it is slower (45%),
    trails bubbles, and flies as in the air down to the sea bed. The view goes blue and close,
    with the light dimmed. The surface hides it from anything above: only torpedoes reach it.
  - **Up again.** Coming up gently it surfaces and floats. With the elevator thrusters
    pushing up it bursts straight out of the water and flies on.
  - **The sea forces.** Pelagia's pirates have torpedo bases on the sea floor, which find a
    ship by sonar, and attack submarines, which patrol until their garrison is alerted, then
    hunt the nearest player ship, in the water or afloat. Their torpedoes keep under the
    surface, so they can't reach a ship in the air. A torpedo has no rocket flame: it trails
    bubbles, and draws a line of foam on the surface when it runs shallow. On the surface,
    pirate gunboats (a hull with a bridge, mast and funnel, a gun turret fore and aft and a box
    of anti-air missiles) patrol wherever the water is at least 25 m deep, two or three off a
    hostile base on the coast and more out at sea. Alerted, they go for a ship afloat or low
    over the water, circling at 1.8 km while their guns and missiles fire, and they turn away
    from the shallows. Every hostile water world has them (Pelagia, Judecca). Their numbers are
    in `Assets/Carrier/Resources/Data/ground_units.json` (`seaBase`, `submarine`, `warship`).
- **Flying down.** The frigate can be flown all the way down to a planet or moon and back up,
  with no break:
  - **Up** is out from the body near it. The ship flies level over the ground wherever it is
    on the planet, and the camera's horizon turns with it.
  - **Cruise** (O in navigation mode, X on the pad): out of combat and more than 6 km from a station, the top speed grows with
    the height above the ground (up to 15 km/s high over a planet). It slows near the ground
    and in thick air.
  - **The air** thickens toward the ground. Too fast in thick air, the hull heats up, shakes
    and at worst is damaged. The sky closes over the stars, the fog comes in, and the light
    takes the world's colours, until at the hand-off height it is the world's own sky.
  - **The ground** seen from space is the planet's own surface (`PlanetTerrain`): a cube
    sphere of patches split finer the nearer the camera is, from the same heights the ship
    lands on, coloured from the same maps the planet wears from afar.
  - **The hand-off.** Below 30 km the ground under the ship starts being built. At 3.2 km
    (2.2 km on an airless moon) the ship goes over to it: the same place, height, heading and
    speed, under the same sun, through a wisp of cloud. Climbing back above it returns the
    ship to the air over the planet. The rest of the system is moved out of sight meanwhile.
  - **The auto-lander.** In orbit, out of combat, K (Back + B on the pad) flies the frigate down
    through the air to the nearest landing pad (or a few kilometres from a hostile fortress)
    and sets it down. On the ground, K flies it back up to orbit. Any steering takes the
    controls back.
  - Asteroid fields are landed on as before, with a fade.
- **Strikes from orbit.** What is on a planet's ground is where its surface says it is, so a
  strike from orbit works out what it hits whether or not anyone is down there (`OrbitalStrikes`):
  - ground forces in the blast are destroyed, each rebuilt in its own time;
  - a settlement's buildings in it are ruined (rubble, till they are rebuilt an hour later), and
    its people killed (fewer recruits there);
  - a crater is left in the ground, scorched, on the surface landed on and on the ground seen
    from space alike;
  - it is all kept and saved with the world (`WorldState`).

  **The frigate's kinetic strike** (Y in combat mode): over a planet or moon, from space, it drops a tungsten rod
  on the nearest ground forces within 30 km of the point below (a fortress, a battery, tanks), or
  on the ground straight down. The rod falls for a few seconds, a white streak glowing in the air,
  and lands in a flash and a shock ring that spread for kilometres: everything within 450 m is
  destroyed. One every 20 seconds. The HUD shows what it would hit.

  **Corsair strike satellites** hang over two settlements, turning with their bodies, and fire
  on them on the game's clock, whether anyone is near or not (`StrikeSatellite`):

  | Satellite | Over | Weapon | Every |
  |---|---|---|---|
  | Corsair Ion Satellite | Port Ochre (250 km up) | Ion cannon: a beam to the city | 30 min |
  | Corsair Mass Driver | Pyrois Domes (120 km up) | A salvo of three slugs | 20 min |

  Near one, its strikes are seen. Each is a hostile destination that fights back (the beam lance,
  a gun platform); destroyed, it strikes no more until the corsairs put it back half an hour
  later.

  **The Vrask siege.** A Vrask Maw and two Skinks hold station 160 km over Port Ochre, the only
  city on a world with air (Ochre), turning with the planet, and raid it every two hours of the
  game's clock, whether anyone is near or not (`VraskBombardment`, saved with the world). A raid
  is four shells, 500 m round each: first at the fixed defences round the city (gun batteries,
  missile sites, a base's pads: none at Port Ochre, since Ochre isn't hostile, but a siege
  elsewhere would break them first), then into the city, building by building (rubble for an
  hour, as a kinetic strike's). Rarely (one raid in ten, on a fortified city, and no more often
  than every six hours) the Maw sends a nuclear missile down instead: its blast covers the whole
  city, every building in it is ruined for eight hours, and half of its people left are
  killed (fewer recruits there). The group is a hostile destination ("Vrask Siege Group"): its
  guns open up on a ship within 12 km, and its artillery on one its escorts can see. Destroy the
  Maw and the raids stop until the Vrask send another, half an hour later. In co-op the host's
  game runs the siege and every strike is sent to the other games, so the city is ruined in
  all of them.

  | World | Surface |
  |---|---|
  | Cinder (volcanic) | Basalt plains, cinder cones and rivers of lava under a red haze; the lava burns the hull |
  | Ochre (desert) | Dune seas between flat-topped mesas and salt pans, with blowing dust |
  | Thalassa (ocean) | Islands with beaches, grass and rocky hills in a deep sea; land and sea follow the planet's own map, and near the poles there is snow |
  | Pelagia (ocean, hostile) | An archipelago in a deep sea, held by pirates: island batteries and missile sites, torpedo bases on the sea floor and attack submarines |
  | Jovara (gas giant) | The cloud tops, with gas-mining platforms riding above them |
  | Glacis (ice giant) | An ice sheet of pressure ridges, crevasses and ice spires under methane haze |
  | Moons | Grey, cratered and airless, with the parent planet in the sky |
  | Asteroid fields | A lump of dark rock with boulders, and the rest of the field drifting overhead |

  **The whole planet can be flown over.**
  - The surface is a grid of 5 km x 5 km areas covering the body at its real size. The areas
    add up to its surface area, from 12 areas on the small asteroids to about 300,000 on Jovara.
  - Areas are built round the ship as it flies: in full detail out to 5 km, and in less
    detail out to 15 km for the view. They are built on worker threads, or a few rows a frame
    in the web version.
  - An area is thrown away once the ship is 20 km from it, to save memory.
  - The garbage is collected before a surface is built and after it is thrown away on take-off,
    and when the level is restarted (once before it is opened again, and once the old one is
    closed).
  - Every area is generated from where it is on the planet, so it comes back the same when the
    ship returns. Flying all the way round, east or west, brings the ship back to where it
    started. Over a pole it comes down the far side, and carrying on over the other pole
    brings it back again.
  - The HUD shows the latitude and longitude, and how many of the planet's areas have been
    explored.

  **Hostile worlds have ground forces** (Cinder, Glacis, the Jovara Trojans and the Outer
  Drift). Areas there hold:
  - gun batteries (a heavy triple turret on a bunker);
  - missile sites;
  - hover tanks that patrol and then chase the frigate;
  - pirate LAVs: six-wheeled light armoured vehicles with a small auto-cannon turret, faster
    and lighter than the tanks, that keep to dry land. A fortress has four, and troops of two
    or three patrol the open ground;
  - mobile missile launchers: trucks with a box of missile tubes on a turntable. Alerted, one
    drives toward the frigate, stops once it is in range (6 km), raises its launcher, fires
    two salvoes of four missiles, lowers it and moves on. A fortress has two, and now and then
    one goes with a patrol of LAVs;
  - on a water world, gunboats on the sea (above);
  - fighters on patrol overhead;
  - bases, whose launch pads hold fighters, and sometimes a gunship, that lift off when the
    alarm goes up.

  An area's forces all go to action stations when one of them sees the frigate within
  5.5 km (hills hide it) or is hit. They stand down when it has gone. Each one can be
  targeted. What is destroyed stays destroyed until it is rebuilt, whether or not anyone is
  there: a tank or a fighter in about 10 minutes of game time, a LAV in 8, a mobile launcher in
  12, a battery, missile site or gunboat in 20, a submarine in 15, a sea base in 30
  (`rebuildMinutes` in `ground_units.json`). Landing again
  after that finds it back.

  Each world has its own sky, fog and light. Where people live (Ochre, Thalassa, Jovara and
  the moons) there are landing pads with parked craft and beacons, and a colony round each pad
  on solid ground: domes, habitats, a control tower, tanks, a solar field, a comms mast and a
  hangar. On hostile worlds the bases have fortress buildings round their pads: bunkers, a
  command post, radar, walls, fuel tanks, barracks and a watchtower. On the surface the frigate
  flies as it does in space:
  - it can't sink into the ground, the sea or the deep clouds;
  - a landing assist slows the descent near the ground, so it can set down gently.

  K again, or climbing high above the ground, takes it back to orbit where it left.

### Industry: refineries, factories and ship parts

Mined ore can be refined into materials, the materials built into ship parts, and the parts
fitted to the frigate to make it better. All of it is in
`Assets/Carrier/Resources/Data/industry.json`.

- **Five industrial sites**, one in each kind of place, each a destination on the system map:
  - **Ochre Foundry**, on the desert world Ochre, and **Mnemos Works**, on Thalassa's moon
    Mnemos: a refinery and a factory either side of a landing pad. Land from orbit over one (K),
    fly onto the pad and set down on it.
  - **Jovara Gas Works**, a gas refinery in orbit round Jovara, and **Kestrel Deep Yard**, a
    factory alone in deep space between the planets: dock at them (K).
  - **Belt Smelter**, a metal smelter on a rock at the edge of the Inner Belt (across the belt
    from Deepcut Station), with a landing pad on the rock: docking there sets the frigate down
    on the pad.
- **The site's screen** opens by itself on arriving (docked, or landed on the pad), which puts
  the game in services mode, and Tab or U (A on the pad) in services mode opens it again.
  Tab, U or Esc (B) closes it, as does its CLOSE button in the top right corner (in a browser
  at full screen the first Esc only leaves full screen); Q and E (LB and RB) turn its pages.
  What it offers depends on what the place is, page by page. It has up to seven pages:
  - **Storage**: move ore, refined materials and parts between the hold and the site's
    storage. Each site keeps its own storage, with no limit; the frigate's hold is what is
    limited, so materials have to be carried from a refinery to a factory.
  - **Refine**: queue refining jobs. A job takes its minerals from the site's storage and puts
    the refined material back into it.
  - **Build**: queue factory jobs, refined materials into parts.
  - **Fit**: fit parts from storage (or the hold) to the frigate, or take them off again (they
    go back into storage). Each part can be fitted once, and each frigate has so many slots.
  - **Sell** and **Buy**, two pages, at a trading station: a market (the Thalassa Highport,
    Deepcut Station, the Jovara L5 Depot) or any place where people live. SELL lists what is
    aboard, sold at its worth: the ore all at once, or item by item (Enter one lot, Shift+Enter
    all of it). BUY lists what is for sale: raw minerals, refined materials and ship parts at 1.3
    times their worth (Enter one lot, Shift+Enter ten). A refinery has a SELL page that buys
    minerals only, and no BUY page. Docking no longer sells the ore by itself.
  - **Crew**: recruit, where the place recruits, or drop crew off (one or ten at a time): they
    go ashore and join those waiting there to sign on (never below the few a ship keeps through
    anything). A screen that opened because the crew is short opens on this page.
  - **Shipyard**, where there is one: build destroyers and the cruisers, and take command of
    the ships berthed there (see below).
- **Jobs take time** (20 to 45 s a batch to refine, 80 to 180 s a part), one at a time on each
  line, the refinery's and the factory's. They go on while the frigate is away.
- **The frigates differ in what they carry and fit:**

  | Frigate | Hold | Part slots |
  |---|---|---|
  | Sentinel | 600 t | 4 |
  | Lancer | 450 t | 3 |
  | Warden | 800 t | 5 |
  | Talon | 550 t | 4 |
  | Vanguard | 500 t | 3 |

  Ore, refined materials and parts all count against the hold (a part weighs what it says
  below). Markets still buy only the ore.
- **Saved.** The sites' storage and queues, the hold and credits, and each frigate's fitted
  parts are saved to `industry_save.json` in the player's data folder (a few seconds after
  anything changes, every minute and on quitting), and read again when the game starts. The
  save also holds the world's clock and what it remembers of each planet: which areas have
  been explored, and which ground forces were destroyed and when (`WorldState`).

**The world goes on when it isn't drawn.** The sites keep refining and building, the recruits
come back and the destroyed ground forces are rebuilt on the game's clock, with nothing of
them loaded. The heavy places (the ten settlements and the industrial sites, built from big kit
meshes and their 4K textures) are loaded only when the frigate comes near: each keeps its warp
point, berth, crew and industry in the level, and its looks are a prefab in
`Resources/Streamed` (`StreamedVisual`), loaded within about 25-40 km and let go, with their
textures, beyond about a third further. Arriving suddenly (a warp) loads it at once; flying in
loads it in the background. The settlements' surface layouts are loaded only to build their
surface, and let go with it.

The models are the project's own: built in Blender by `Tools/Blender/build_industry.py`
(`Assets/Carrier/Models/Ind_*.fbx`, their lights and berths in
`Assets/Carrier/Data/industry_hardpoints.json`), textured with panel, paint, hazard, grating,
tank, pipe, window and pad textures made by `Tools/Textures/make_industry_textures.py`
(`Assets/Carrier/Art/Industry`). The pictures of the materials and parts are rendered by
`Tools/Blender/build_goods.py`.

**Refined materials** (refined from mined minerals; a batch makes the tonnes shown):

| | Material | Form | Refined from | Makes | Time | Value | Refined at |
|---|---|---|---|---|---|---|---|
| <img src="Assets/Carrier/Resources/Industry/Icons/SteelPlate.png" width="64"> | Steel plate | Rolled plates, stacked and strapped | 5 t iron, 0.5 t carbon | 5 t | 20 s | 40 cr/t | Ochre Foundry, Mnemos Works, Belt Smelter |
| <img src="Assets/Carrier/Resources/Industry/Icons/TitaniumBillet.png" width="64"> | Titanium billets | Square-section billets | 4 t titanium, 1 t magnesium | 4 t | 30 s | 140 cr/t | Ochre Foundry, Mnemos Works, Belt Smelter |
| <img src="Assets/Carrier/Resources/Industry/Icons/AluminiumSheet.png" width="64"> | Aluminium sheet | Coils of sheet | 5 t aluminium | 4.5 t | 20 s | 45 cr/t | Ochre Foundry, Mnemos Works, Belt Smelter |
| <img src="Assets/Carrier/Resources/Industry/Icons/CopperWire.png" width="64"> | Copper wire | Spools of drawn wire | 4 t copper | 4 t | 25 s | 85 cr/t | Ochre Foundry, Mnemos Works, Belt Smelter |
| <img src="Assets/Carrier/Resources/Industry/Icons/Superalloy.png" width="64"> | Superalloy ingots | Nickel-cobalt ingots | 3 t nickel, 1 t cobalt, 1 t iron | 4 t | 35 s | 160 cr/t | Ochre Foundry, Mnemos Works, Belt Smelter |
| <img src="Assets/Carrier/Resources/Industry/Icons/Magnets.png" width="64"> | Rare-earth magnets | Sintered magnet blocks | 1 t rare earths, 1 t iron, 0.2 t cobalt | 1.5 t | 40 s | 700 cr/t | Ochre Foundry, Mnemos Works, Belt Smelter |
| <img src="Assets/Carrier/Resources/Industry/Icons/Conductors.png" width="64"> | Precious conductors | Gold, silver and platinum foil and bar | 0.1 t gold, 0.3 t silver, 0.05 t platinum | 0.4 t | 40 s | 4,500 cr/t | Ochre Foundry, Mnemos Works, Belt Smelter |
| <img src="Assets/Carrier/Resources/Industry/Icons/FuelRods.png" width="64"> | Reactor fuel rods | Bundles of clad fuel rods | 1 t uranium, 0.2 t lithium | 0.9 t | 45 s | 700 cr/t | Ochre Foundry, Mnemos Works, Belt Smelter |
| <img src="Assets/Carrier/Resources/Industry/Icons/SiliconWafer.png" width="64"> | Silicon wafers | Polished wafers in cassettes | 10 t silicates, 1 t hydrogen | 1 t | 35 s | 300 cr/t | Ochre Foundry, Mnemos Works, Jovara Gas Works |
| <img src="Assets/Carrier/Resources/Industry/Icons/ArmourGlass.png" width="64"> | Armour glass | Thick laminated panes | 6 t silicates, 1 t aluminium | 4 t | 25 s | 25 cr/t | Ochre Foundry, Mnemos Works, Belt Smelter |
| <img src="Assets/Carrier/Resources/Industry/Icons/DiamondOptics.png" width="64"> | Diamond optics | Cut lenses and prisms | 0.1 t diamonds | 0.08 t | 45 s | 30,000 cr/t | Ochre Foundry, Mnemos Works, Belt Smelter |
| <img src="Assets/Carrier/Resources/Industry/Icons/CarbonFibre.png" width="64"> | Carbon-fibre rolls | Rolls of woven carbon fibre | 4 t carbon, 2 t methane | 3 t | 30 s | 90 cr/t | Ochre Foundry, Mnemos Works, Jovara Gas Works |
| <img src="Assets/Carrier/Resources/Industry/Icons/Coolant.png" width="64"> | Coolant | Pressurised coolant drums | 2 t ammonia, 2 t water | 3.5 t | 20 s | 30 cr/t | Ochre Foundry, Mnemos Works, Jovara Gas Works |
| <img src="Assets/Carrier/Resources/Industry/Icons/FusionPellets.png" width="64"> | Fusion fuel pellets | Cryogenic pellet canisters | 1 t deuterium, 0.1 t helium-3 | 1 t | 40 s | 1,500 cr/t | Ochre Foundry, Mnemos Works, Jovara Gas Works |

**Ship parts** (built at a factory from refined materials; each can be fitted once):

| | Part | Looks like | Built from | Weighs | Time | Fitted | Value |
|---|---|---|---|---|---|---|---|
| <img src="Assets/Carrier/Resources/Industry/Icons/ArmourPlating.png" width="64"> | Armour plating | A curved section of thick steel-and-titanium hull armour, bolted ribs behind | 30 t steel plate, 8 t titanium billets | 40 t | 90 s | hull +15% | 2,800 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/CompositeArmour.png" width="64"> | Composite armour | Layered titanium, carbon-fibre and glass armour tiles in a frame | 12 t titanium billets, 10 t carbon-fibre rolls, 6 t armour glass | 25 t | 150 s | hull +20% | 4,200 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/ShieldEmitter.png" width="64"> | Shield emitter | A ringed emitter dish on a coil-wound base | 6 t superalloy ingots, 3 t rare-earth magnets, 8 t copper wire, 1 t silicon wafers | 15 t | 120 s | shield +20% | 6,500 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/CapacitorBank.png" width="64"> | Capacitor bank | A rack of cylindrical capacitors with heavy bus bars | 10 t copper wire, 0.5 t precious conductors, 6 t coolant | 18 t | 100 s | shield recharge +35% | 4,300 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/FusionThruster.png" width="64"> | Fusion thruster | A bell-nozzled fusion drive with a magnetic throat and fuel lines | 12 t superalloy ingots, 3 t fusion fuel pellets, 5 t coolant | 30 t | 150 s | top speed +12%, acceleration +15% | 7,000 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/VectoringJets.png" width="64"> | Vectoring jets | A cluster of four gimballed manoeuvring nozzles on a mount | 6 t titanium billets, 4 t superalloy ingots, 3 t copper wire | 12 t | 90 s | turn rate +20% | 2,200 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/CargoPod.png" width="64"> | Cargo pod | A ribbed aluminium cargo container with clamp points and a hatch | 25 t aluminium sheet, 10 t steel plate | 20 t | 80 s | hold +30% | 1,700 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/RailBarrels.png" width="64"> | Rail barrels | A pair of long magnetic rail barrels with cooling jackets | 8 t superalloy ingots, 4 t rare-earth magnets, 3 t coolant | 14 t | 120 s | gun damage +15% | 4,300 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/FireControl.png" width="64"> | Fire-control computer | An armoured computer case with a sensor eye and cable ports | 2 t silicon wafers, 0.3 t precious conductors, 0.05 t diamond optics, 2 t copper wire | 3 t | 140 s | gun range +15% | 5,000 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/AutoLoader.png" width="64"> | Autoloader | A belt-fed loading mechanism with a shell carousel | 8 t steel plate, 4 t superalloy ingots, 2 t copper wire | 10 t | 100 s | rate of fire +15% | 1,400 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/BeamLens.png" width="64"> | Beam focusing lens | A diamond lens stack in a cooled, finned housing | 0.08 t diamond optics, 2 t armour glass, 4 t coolant | 5 t | 160 s | beam damage +20% | 3,000 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/ReactorCore.png" width="64"> | Reactor core | A shielded reactor vessel with a glowing core window and coolant pipes | 2 t reactor fuel rods, 8 t superalloy ingots, 8 t coolant | 25 t | 180 s | beam charge time −20% | 3,200 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/MiningHead.png" width="64"> | Mining laser head | A laser emitter head with a diamond aperture and heat fins | 0.04 t diamond optics, 3 t copper wire, 2 t coolant, 4 t steel plate | 6 t | 90 s | mining rate +50% | 2,000 cr |

**Ship sections** (built at a factory for a shipyard; never fitted):

| | Section | Looks like | Built from | Weighs | Time | Value |
|---|---|---|---|---|---|---|
| <img src="Assets/Carrier/Resources/Industry/Icons/HullFrame.png" width="64"> | Hull frame section | Two deep ring frames joined by stringers over a keel beam | 80 t steel plate, 30 t titanium billets, 10 t superalloy ingots | 120 t | 240 s | 9,000 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/TurretMount.png" width="64"> | Turret mount | A training ring and bearing race on a deck plate, with its drive | 10 t steel plate, 6 t superalloy ingots, 4 t copper wire, 1 t rare-earth magnets | 20 t | 150 s | 5,200 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/MissileCells.png" width="64"> | Missile cell block | Four vertical launch cells in a frame, their hatches shut | 12 t steel plate, 5 t superalloy ingots, 4 t copper wire, 1 t fusion fuel pellets | 25 t | 160 s | 6,000 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/BridgeModule.png" width="64"> | Bridge module | A command block with armoured windows and a sensor mast | 15 t aluminium sheet, 6 t armour glass, 3 t silicon wafers, 0.4 t precious conductors, 6 t copper wire | 30 t | 200 s | 9,500 cr |
| <img src="Assets/Carrier/Resources/Industry/Icons/CrewQuarters.png" width="64"> | Crew quarters | A habitation block of berths, galleys and an airlock, for forty | 25 t aluminium sheet, 10 t steel plate, 4 t coolant, 4 t carbon-fibre rolls | 35 t | 120 s | 2,500 cr |

**The sites:**

| Site | Where | Refines | Builds and fits | Shipyard |
|---|---|---|---|---|
| Ochre Foundry | on a planet (pad): Ochre | everything | everything | yes |
| Mnemos Works | on a moon (pad): Mnemos | everything | everything | yes |
| Jovara Gas Works | in orbit (docked): Jovara | carbon-fibre rolls, coolant, fusion fuel pellets, silicon wafers | - | - |
| Kestrel Deep Yard | in deep space (docked) | - | everything | yes |
| Belt Smelter | on an asteroid (pad): Inner Belt | steel plate, titanium billets, aluminium sheet, copper wire, superalloy ingots, rare-earth magnets, precious conductors, reactor fuel rods, armour glass, diamond optics | hull frame sections, turret mounts, crew quarters | yes |
| Steropes Heavy Industries | on a moon (pad): Steropes | everything | everything | yes |
| Ochre Orbital Works | in orbit (docked): Ochre | steel plate, titanium billets, aluminium sheet, copper wire, superalloy ingots, rare-earth magnets, armour glass | everything | yes |

### Shipyards: destroyers and the cruiser

Every site with a shipyard builds the destroyers and the cruisers: in deep space (Kestrel Deep
Yard), in orbit (Ochre Orbital Works), on a planet (Ochre Foundry), on moons (Mnemos Works,
Steropes Heavy Industries) and on an asteroid (Belt Smelter). The site's **Shipyard** page lists
the ships. A ship is built from parts and sections (built at a factory) and steel, all in that
site's storage. Laying one down takes them out of storage (stopping it puts them back). It
then takes 9 to 21 minutes on the slips, two ships at a time, while the player is away.

- A finished ship is berthed at its yard, with nobody aboard. The player can have one of each
  class.
- **Take command** of a berthed ship on the Shipyard page. It is swapped in where the frigate
  lies, and the crew come across. The ship flown until then stays behind: a built one is
  berthed at that yard, and a frigate can be chosen again from the start menu.
- The start menu offers the frigates and the built ship you command. A berthed ship is taken
  command of at its yard, where the crew can come across. Choosing a frigate sends the ship
  commanded until then back to its yard.
- The ships built, where each is berthed and the one commanded are saved with the rest.

| Ship | Built from | Time |
|---|---|---|
| Halberd | 4 hull frame section, 8 turret mount, 2 missile cell block, 1 bridge module, 10 crew quarters, 1 reactor core, 2 fusion thruster, 1 shield emitter, 2 armour plating, 1 fire-control computer, 150 t steel plate | 10 min |
| Rapier | 4 hull frame section, 7 turret mount, 1 missile cell block, 1 bridge module, 9 crew quarters, 1 reactor core, 2 fusion thruster, 1 shield emitter, 2 armour plating, 1 vectoring jets, 120 t steel plate | 9 min |
| Claymore | 4 hull frame section, 8 turret mount, 1 missile cell block, 1 bridge module, 11 crew quarters, 1 reactor core, 2 fusion thruster, 1 shield emitter, 2 armour plating, 1 rail barrels, 160 t steel plate | 10 min |
| Bulwark | 4 hull frame section, 8 turret mount, 2 missile cell block, 1 bridge module, 12 crew quarters, 1 reactor core, 2 fusion thruster, 1 shield emitter, 2 armour plating, 2 armour plating, 200 t steel plate | 11 min |
| Stiletto | 4 hull frame section, 7 turret mount, 2 missile cell block, 1 bridge module, 9 crew quarters, 1 reactor core, 2 fusion thruster, 1 shield emitter, 2 armour plating, 1 fire-control computer, 120 t steel plate | 9.33333 min |
| Sovereign | 8 hull frame section, 12 turret mount, 2 missile cell block, 1 bridge module, 20 crew quarters, 2 reactor core, 3 fusion thruster, 2 shield emitter, 4 armour plating, 2 capacitor bank, 1 beam focusing lens, 1 fire-control computer, 400 t steel plate, 100 t titanium billets | 20 min |
| Dominion | 8 hull frame section, 12 turret mount, 1 missile cell block, 1 bridge module, 23 crew quarters, 2 reactor core, 3 fusion thruster, 2 shield emitter, 4 armour plating, 2 capacitor bank, 1 beam focusing lens, 2 fire-control computer, 2 rail barrels, 450 t steel plate, 80 t titanium billets | 21 min |

### Fleets

A player can fly a fleet: the ship they command and the others they have built, up to **ten
ships** in all. In fleet mode the others take orders while the player flies their own.

- **Joining.** A ship built at a shipyard is berthed there. On the yard's shipyard page
  (services) a berthed ship can:
  - **Join the fleet** (J, X on the pad), crewed. Recruits sign on at the yard first, paid
    from the hold (250 cr each), up to her complement. If they are too few, crew come across from
    the ship commanded, as many as it can spare while keeping half its own. She needs half her
    complement to sail. If even then she can't, she doesn't join, and nothing is paid or moved.
  - **Be towed** (T, Y on the pad), with nobody aboard. While anything is under tow the
    ship commanded makes half its speed, and its warps take twice as long, the charge and the
    trip.
  - Or be **left in the yard** for later. A fleet ship can be left at a yard too ("Leave her
    here"), and joins again from there.
- **Orders** (fleet mode), to the ship chosen in the menu or the whole fleet:
  - follow me: loose formation, fighting back if attacked;
  - guard me: in formation, going for any enemy that comes within 6 km of the ship commanded;
  - form up: close formation;
  - attack my target: the ship commanded's target, then back into formation;
  - hold position.
  A towed ship takes no orders.
- **Flying together.** The fleet keeps station off the ship commanded's quarters, matching its
  heading and speed. It warps with it, arriving on its stations. Left far behind, as when the
  ship commanded cruises, it catches up out of sight. It can't be sent off on its own, to mine
  or to fight elsewhere in the system: that is what an AI player is for. It waits in orbit
  while the ship commanded is down on a planet or docked (a ship on the tow is cast off there
  and taken up again on the way out).
- **Fighting.** Each ship's guns fire by themselves at what it is fighting (the target given,
  or a hostile that comes close), broadside on at gun range. Enemies go for the fleet's ships as they do for the player's.
- **Losses.** A fleet ship destroyed is lost, and her crew with her.
- **The menu** (Tab) lists each ship: what she is doing, how far off, her hull and her crew (or
  "towed"), and the ships berthed at the yards. B views a ship of the fleet, and back.
- **Saved.** The fleet, and its ships' crews, are saved with the game.
- **One of each class.** A shipyard builds one ship of each class (the five destroyers and the
  two cruisers), so a fleet today is at most eight ships: a frigate and the seven.
- **Not shared in co-op.** The other players don't see a player's fleet.

### Crew and the settlements

Every frigate has a crew, and so has every installation except the automated ones (the Cinder
Orbital Battery's defence platforms, and the two long-range sensor arrays: Ochre Relay and the
Thalassa L1 Observatory). The rules and every place's people are in
`Assets/Carrier/Resources/Data/crew.json`.

| Frigate | Crew |
|---|---|
| Sentinel | 140 |
| Lancer | 90 |
| Warden | 220 |
| Talon | 110 |
| Vanguard | 300 |

- **Losses.** Hull damage kills crew: a full hull's worth of damage kills half of them. Some
  always survive (15%), so a frigate is never left with nobody. Shield hits cost nobody.
  Repairs at a station mend the hull, not the crew, and a frigate destroyed and back comes back
  with the crew it had.
- **Short-handed.** Down to 90% of its complement a frigate works at full strength. Beyond 10%
  lost it works less well, more so the more are lost (down to 30% at worst). Its top speed,
  acceleration, turning, shield and recharge, rate of fire, main-gun charge and mining laser
  all suffer; the hull, the hold and what each shot does don't. The console's CREW bar shows the
  crew and the efficiency.
- **Installations too.** A hostile base loses crew as its guns are hit, and its guns fire less
  often for it. It gets reinforcements slowly. The target panel shows a target's crew.
- **Recruiting.** At the bigger friendly places, the site's screen (services mode: Tab or U, A on the pad) has a CREW
  page: recruit one, ten, or as many as the frigate is short, at 250 cr each. Each place has a
  pool of people willing to sign on, which refills slowly in game time. The pools and the crew
  aboard are saved with the game.

**The settlements.** Ten new places, where people live and work in numbers, and where crew can
be recruited. They are built from the licensed packs in `Assets/Carrier/Kit` (Mega_City,
SpaceColony2086, Volstok_District, Monolith_megastructure, OrbitalBase, Tropical_Scifi_City,
Sci-Fi_Flying_Cargo_Ship, SciFi_Cliff, SilentZonePack, RMG_Crane, Industrial_Pipe_Rack,
Desert_Outpost, Starship) and the project's own models: a habitat ring, radar domes, and a
fortress's walls, towers and gate (`Tools/Blender/build_settlements.py`).

| Place | Kind | Where | Get there |
|---|---|---|---|
| Concord Colony | Colony station: a habitat ring 1.2 km across round its hub | In orbit of Thalassa | Dock |
| Arges Station | Colony station: drum habitats on a spine | In orbit of Jovara's moon Arges | Dock |
| Port Ochre | City: towers up to half a kilometre tall round a spaceport | On Ochre | Land on its pad |
| Pyrois Domes | Domed town | On Jovara's moon Pyrois | Land on its pad |
| Hollow Rock | Asteroid city: towers and domes on a big rock | The Inner Belt | Dock (sets down on its pad) |
| Lantern Arcology | Deep-space habitat: a slab of towers 2.6 km across | Deep space, between Cinder and the Jovara Trojans | Dock |
| Aegis Fleet Base | Military base: hangars, armoured blocks, gun turrets | Thalassa's L4 point | Dock |
| Fort Brontes | Military base: walls and gun towers round a spaceport, hangars, bunkers, radar | On Jovara's moon Brontes | Land on its pad |
| Steropes Heavy Industries | Industrial base: a power plant, refinery, factory, crane yards (also an industrial site) | On Jovara's moon Steropes | Land on its pad |
| Ochre Orbital Works | Industrial base: a factory yard and a refinery (also an industrial site) | In orbit of Ochre | Dock |

Crew can also be recruited at Thalassa Highport, Deepcut Station, Brontes Shipyard, Selene Base,
Ochre Foundry, Mnemos Works and the Kestrel Deep Yard.

### The Vrask

The Vrask are the game's alien enemy: lizard-like raiders who take prisoners, drain their life and
capture ships rather than destroy them. They have four ships, each with its own job, and they fight
as a group in a set order. Their numbers are in `Assets/Carrier/Data/vrask.json`, and every
ship's statistics in `docs/allships.md`.

| Ship | Its job | What it brings |
|---|---|---|
| Snare (capture frigate) | Disable and hold | Ion fire on your shield generator, then your engines; a tractor beam; boarding pods at the ship it holds |
| Fang (assault frigate) | Board | Heavy guns on your weapons, missiles, waves of boarding pods, a prow that clamps to your hull |
| Maw (siege frigate) | Bombard | Spinal artillery to 13 km (shield nullifier, armour penetrator), two nuclear missiles; fires only at what the others see |
| Skink (escort frigate) | Screen, picket, chase | Eight rapid point-defence guns that shoot your missiles down; sees 9 km; the fastest of them |

Shields, armour, ion, tractor beams, boarding and capture, artillery and nuclear missiles are
under Defence and damage; each ship's way of fighting is under Star System's encounters.

**How they fight together.** A group runs its fight in phases (`VraskFleet`), each moving on when
something is so on the ship it is working:

1. **Approach and picket.** The Skinks run up to 2.5 km ahead of the rest as the group's eyes;
   the Snares and the Fang come no nearer than 5.5 km. Contact is made when one of them has you
   within its sensors (a Skink's reach 9 km, the others' 6 km).
2. **Bombard.** The Maw's artillery opens at long range, on what the others see, while the rest
   hold back: for up to 45 s, or until your shield is under half, or you close within 4 km of a
   Snare or the Fang.
3. **Screen and disable.** The Snares go in: ion on your shield generator and engines, then the
   tractor. The Skinks patrol round the Maw and any Snare holding a ship, running down your
   missiles, fighters and drones, and any ship closing on them. The Fang still waits.
4. **Board.** Once you are disabled (engines out, held fast by two beams, held with your shield
   down, or boarders already aboard), the Fang surges in with its pods and its clamp. Get free for
   15 s and it is back to the Snares.
5. **Pursue.** With the ship taken or destroyed, or a light or damaged one running, the Skinks
   chase the cripples in hit-and-run passes; 20 s later the group takes up its next target.
6. **Withdraw.** A group that loses its Maw and both Snares breaks off: the rest go back into
   hiding and don't spring again until the spawns bring the others back.

Their target is a player's ship first (the nearest, in co-op). Without one, it is the ship most
worth taking that is easiest to disable: its hull and shield, against how worn its shield and
engines are, the nearer the better.

**Where they are.** The raiders (two Snares, a Fang, a Maw and two Skinks) lie in wait round Comet
Mirren and spring at 4 km; a warp drops you 8.5 km out, so they don't set on you on arrival.
The siege group (a Maw and two Skinks) holds station 160 km over Port Ochre and shells the city
every two hours (see Strikes from orbit). Its Skinks spot for the Maw and shoot your missiles
down, and with the Maw destroyed they go quiet until it is back.

**Fighting them.**

- Kill the Skinks, or get past them, and the Maw is blind: it fires only at what another Vrask
  ship sees.
- Keep your shield up and your engines whole. One tractor beam can be out-flown at full thrust;
  two, or one with your engines out, can't.
- Knock out a Snare's weapons and its beam lets go. J (Back + L3 on the pad) aims your fire at a
  target's weapons, engines or shield generator.
- Fire missiles from outside the Skinks' patrol (they take any aimed at a Vrask ship): two of
  their needles bring a missile down, as two CIWS bolts do.
- A big crew repels boarders. Boarders who bring the crew down to its survivors take the ship.
- When a shell is on its way, change course: it flies to where you would have been.

**In co-op** the host's game runs the Vrask, their fleet and their tactics, and the others' games
show them. With more players they are tougher and hit a little harder, as every enemy does
(`CoopScaling`): hull and shields ×1.6 with two players and ×2.2 with three, damage ×1.12 and
×1.24. A Skink that shoots down a player's missile in the host's game takes it down in that
player's game too.

There are no new keys for the Vrask. The HUD warns of a tractor lock and of boarders aboard.
Tests: `-vrasktest` (the `vrask` stage), and `VraskDataTests`, `TractorBeamTests`,
`BoardingTests`, `ArtilleryTests` and `VraskFleetTests`.

### The Greys

The Greys are the game's mystery: saucers and a manta that watch a ship unseen, blind it, strike it
and take its people. They are hard to see on the sensors, shielded but without armour, and they
hunt by their sensors, going only for a ship they can see. They have four ships, each with its own
job. Their numbers are in `Assets/Carrier/Data/greys.json`, and every ship's statistics in
`docs/allships.md`.

| Ship | Its job | What it brings |
|---|---|---|
| Scout (scout saucer, shown as Grey Watcher) | Watch, paint, call in | A cloak (seen only within 1.8 km), a targeting laser to 15 km, two drones; calls in another band; hit-and-run with precision beams when your shield is down |
| Shroud (ECM saucer) | Blind | A jammer over 6 km (sensors, aim, missiles, comms), ghost contacts and false places on your sensors; scrambles missiles and stuns drones within 1.5 km; an EMP burst and an EMP projector |
| Lance (strike manta) | Strike | The heaviest salvo of them (five bolts at once), fast runs from your flank or rear at your engines and weapons; runs down cripples; screens the Shroud and Reaper from your craft |
| Reaper (abduction saucer) | Take | A tractor beam on a disabled ship (no warp, docking or landing while held), an abduction beam for its crew, cargo and a sample; tows it off as the band leaves |

Signatures, cloaks, painting, jamming, EMP and drones are under Sensors, stealth and electronic
warfare (below); the tractor beam and boarders under Defence and damage.

**How they fight together.** A band's phase (`GreysFleet`) is the furthest along of what its
ships are doing; each fights by its own tactics from the moment the band springs, so the phases
can run together:

1. **Watch.** The band lies in wait. The Scout, cloaked and with its guns cold, shadows a ship it
   sees 7 km back and off to one side; it sees 25 km, and you see it only within 1.8 km.
2. **Paint.** The Scout's laser is on you (the HUD says so, and from where). The first time it
   sees you it calls in the nearest other Greys band lying in wait, anywhere in the system; one
   far off drops out of warp 7 km beyond you.
3. **Blind.** The Shroud, keeping by the Reaper, jams once you are within 9 km of it: ghost
   contacts appear, your missiles lose their lock, your orders may not get through.
4. **Strike.** The Lances swing out to your flank or rear and run in, their salvos on your
   engines, then your weapons. Close in, the Shroud's EMP knocks a component out for a time.
5. **Take.** Once you are disabled (engines out, or shield down and hull under half), the Reaper
   closes and locks its tractor on. Every 3 s it takes 4 of your crew alive (never below its
   survivors) and 6 t of your cargo; after 8 takes it takes a sample, halving one of your
   components.
6. **Vanish.** With its prize taken, or the Shroud and the Reaper both destroyed, the band breaks
   off back into hiding, the Scout cloaked, the Reaper towing the ship it holds for a minute before
   letting go. It doesn't spring again till the Shroud and the Reaper are back.

Lost from sight, a Grey searches where it last saw you, and gives you up after 30 s. The Scout and
the Shroud go for the nearest ship of yours they see; the Lances for your craft near the Shroud or
the Reaper first, then the ship they see with the least hull left; the Reaper for a disabled ship.

**Where they are.** In the Testing System a cell (a Reaper, a Shroud, two Lances and a Scout) lies
in the Outer Drift and springs at 9 km, and a lone watcher (a Scout) waits by the Jovara Trojans,
springing at 12 km; each calls the other in. In the Nine Hells a cell picks over the dead race's
ruins on Goliath and a watcher waits by Ptolomea. The Goliath cell raids Nineveh Observatory every
three hours of the game's clock while it isn't fighting and its Reaper is alive, taking 3 % of
the people there.

**Fighting them.**

- Keep your shield up. The Scout's hit-and-run comes only with it down, and the Reaper locks on
  only once you are disabled; with your engines working, full thrust breaks its one beam.
- Get within 3 km of the Scout and it runs. Fire at it, or hit it, and it is lit up and named for
  8 s, and takes 4 s more to cloak again. Good ECCM sees it further out (a Sentinel or a Warden
  from 3.1 km).
- Kill the Shroud, or get out of its field: the jamming falls off towards its 6 km edge, and good
  ECCM cuts it. Fire missiles from outside the field, and never within 1.5 km of the Shroud.
- When the HUD warns of an EMP charging, get beyond 2.5 km in the 4 s, or knock the Shroud's
  weapons out (J, Back + L3 on the pad, aims your fire at them) and the pulse fizzles.
- Watch your flanks and stern for the Lances. They hit hardest but only within 12° of their nose.
- Kill the Reaper, or knock its weapons out, and its beam lets go.
- Fly out of their sensors (18 to 25 km) for 30 s and they give you up.

**In co-op** the host's game runs the Greys, their bands and their tactics, and the others' games
show them. Each game works out the jamming on its own player; the host says when the Scout is
cloaked and what it paints, and abduction from another player's ship happens in that player's
game. With more players they are tougher and hit a little harder, as every enemy does
(`CoopScaling`): hull and shields ×1.6 with two players and ×2.2 with three, damage ×1.12 and
×1.24.

There are no new keys for the Greys. The HUD warns of jamming, a targeting laser, an EMP charging
and what it has knocked out, and a tractor lock. Tests: `-greystest` (the `greys` stage), and
`GreysDataTests`, `AbductionTests`, `StealthTests`, `JammingTests`, `EmpTests` and `DroneBayTests`.

### The Empire

The Empire is an aggressive military power: long grey warships, shielded and armoured, that fight
as a disciplined battle line where the Greys ambush. They have their own CIWS, combat drones,
warp inhibitors and marines. They are seen on the sensors as any ship, but they hunt by their
sensors, going only for a ship they can see. They have four ships, each with its own job. Their
numbers are in `Assets/Carrier/Data/empire.json`, and every ship's statistics in
`docs/allships.md`.

| Ship | Its job | What it brings |
|---|---|---|
| Assault (line frigate) | Hold the line | 4,200 hull and the heaviest armour of them; six turrets, a four-missile battery (from 12 km at a painted target), four CIWS, a bay of six combat drones |
| Patrol (escort frigate) | Screen, hold, board | Two CIWS over the Assault frigates; a warp inhibitor (12 km); marines in boarding pods at a disabled ship; restocks the Assault frigates' drones |
| Raider (fast attack frigate) | Pick off the light | The fastest of them; goes for your fighters and drones, then your wingman or fleet, then your lightest ship; its chin guns shoot your missiles down |
| Recon (recon frigate) | Scout and paint | Sees 40 km; a targeting laser to 20 km; a warp inhibitor (15 km); light guns only |

Armour, CIWS, boarding and capture are under Defence and damage; painting, warp inhibitors and
the enemy drones under Sensors, stealth and electronic warfare (below).

**How they fight together.** A band's phase (`EmpireFleet`) is the furthest along of what its
ships are doing; each fights by its own tactics from the moment the band springs, so the phases
can run together:

1. **Patrol.** The band holds its place, lying in wait.
2. **Contact.** The Recon, holding 9 km off you, paints you with its laser (the HUD says so, and
   from where). Its inhibitor, 15 km round it, keeps you from warping away.
3. **Line.** The Assault frigates close bow on to 3.2 km and hold, their drones out, the Patrol
   frigates 1.5 km out from them towards you with their CIWS over both. The Assault frigates'
   missiles go from 12 km at you painted, 8 km otherwise.
4. **Raid.** The Raiders make fast runs at the lightest things of yours they see: your fighters
   and drones, then a wingman or a ship of your fleet, then your lightest ship.
5. **Board.** Once you are disabled (engines out, or shield down and hull under half) and within
   3 km of a Patrol frigate, its marines come: three pods every 25 s, 8 to 12 aboard each that
   gets through a shield down or under a quarter.
6. **Retreat.** With under half its ships left the band falls back in order: the Raiders and the
   Recon break off at once, the Assault frigates draw off with their guns still on you, the Patrol
   frigates covering them. It doesn't spring again till all its ships are back.

Lost from sight, an Imperial ship searches where it last saw you, and gives you up after 30 s.
The Assault, Patrol and Recon frigates go for the nearest ship of yours they see.

**Where they are.** In the Testing System a task force (two Assault, two Patrol, two Raiders and a
Recon) holds Brontes and springs at 14 km, and a patrol (a Patrol frigate, a Raider and a Recon)
waits by Arges, springing at 12 km. In the Nine Hells a forward base's picket (two Assault, two
Patrol, a Raider and a Recon) holds Emim, Rephaim's moon, and a battle group (an Assault, two
Patrol, two Raiders and a Recon) patrols round Rephaim, once round in five hours, seen on the
system map. Their warp inhibitors work while they lie in wait, too.

**Fighting them.**

- Kill the Recon first, or knock out its weapons (J, Back + L3 on the pad, aims your fire at a
  target's weapons): the paint ends, and with it the Assault frigates' longer missile reach. It
  has no CIWS and runs from you inside 4 km.
- To warp away, get beyond the inhibitors: 12 km from every Patrol frigate and 15 km from the
  Recon, or destroy them. Docking, landing and cruise still work inside a field.
- Fire missiles at a Recon, or from where the Assault and Patrol frigates' CIWS (1.8 km) and the
  Raiders' chin guns (2.2 km, ahead of them) can't reach the missile. Two CIWS rounds bring a
  missile down, and so does one round of a Raider's chin guns.
- Your CIWS takes their drones. Destroyed drones are gone until a Patrol frigate restocks the bay,
  so kill the Patrol frigates and the Assault frigates' drones run out.
- Keep your shield up and your engines whole, and a big crew aboard: marines need you disabled,
  and boarders who bring the crew down to its survivors take the ship.
- The Assault frigate is slow (110 m/s) and turns slowly: a fast ship can choose its fight.
- Take out half the band and the rest fall back.

**In co-op** the host's game runs the Empire, their bands and their tactics, and the others' games
show them; each game's warp drive sees the host's ships' inhibitors, and the drones are made in
every game. With more players they are tougher and hit a little harder, as every enemy does
(`CoopScaling`): hull and shields ×1.6 with two players and ×2.2 with three, damage ×1.12 and
×1.24.

There are no new keys for the Empire. The HUD warns of a targeting laser and of boarders aboard,
and the warp drive says what inhibits it. Tests: `-empiretest` (the `empire` stage), and
`EmpireDataTests`, `StealthTests` and `DroneBayTests`.

### Sensors, stealth and electronic warfare

The Greys and the Empire bring sensors into the fight: ships that are hard to see, cloaks,
targeting lasers, jammers, warp inhibitors, EMP, and drones and CIWS of their own. The pirates
and the Vrask are seen as they always were and still know where you are; the new factions go
only for what their sensors show them.

**Detection and identification.** Your ship's sensors see an ordinary ship 30 km out. A ship
with a **signature** under 1 (the Greys) is seen only within 30 km times its signature, and
**identified** (named, its class and hull known) only within half that. In between it is an
**unknown contact**: a marker and its range and speed, but no name, picture or hull. An unseen
ship gives nothing away: it has no marker, isn't in the target list, the console's count or the
mouse pick, and doesn't lock your warp drive ("hostiles nearby") or start the combat music.
Firing (a shot, a missile, a beam) or taking a hit **lights a ship up** for 8 s: it is seen at
least as far as any ship, and named at once.

| Ship | Signature | Seen within | Named within |
|---|---:|---:|---:|
| Pirates, Vrask, the Empire, installations | none | 30 km | at any range (unless you are jammed) |
| Grey Shroud, Lance, Reaper | 0.8 | 24 km | 12 km |
| Grey Scout (shown as Grey Watcher) | 0.6 | 18 km | 9 km |
| Grey Scout, cloaked | 0.06 | 1.8 km | 0.9 km |
| Grey Reaper, cloaked (holding back) | 0.28 | 8.4 km | 4.2 km |
| Any of them, lit up | at least 1 | 30 km | at once |

What they see of you is the other way round: your ships have no signature, so a Grey or an
Imperial ship sees you within its own sensors' reach (18 km for a Lance, 40 km for a Recon). Lost
from sight, it searches where it last saw you, and after 30 s gives you up.

**Cloaking.** The Grey Scout's cloak keeps its signature to a tenth of its own, the Reaper's to about a third. Unseen, a cloaked
ship isn't drawn at all; seen, it shimmers. Firing or a hit drops the cloak, and it comes back 4 s
after the ship is no longer lit up (12 s after its last shot or hit). The Scout keeps it up except
on its hit-and-run runs, and recloaks as it vanishes.

**ECCM.** Every ship of yours has an ECCM rating, 0 to 1 (`frigates.json`; the start menu shows it
as strong, fair or weak). It doesn't lengthen your sensors' reach, but:

- a cloaked ship that is quiet is seen up to twice as far (1 + the ECCM: a Sentinel's 0.7 sees the
  cloaked Scout from 3.1 km);
- jamming on your ship is cut by 70 % of the ECCM (a Sentinel keeps 51 % of what a ship with none
  would take), on your missiles too;
- an EMP knocks a component out for less: 60 % of the ECCM off its time.

| ECCM | Ships |
|---|---|
| 0.7 | Sentinel, Warden |
| 0.6 | Sovereign, Dominion |
| 0.5 | Bulwark |
| 0.4 | Vanguard, Claymore |
| 0.3 | Lancer, Halberd |
| 0.2 | Rapier, Stiletto |
| 0.1 | Talon |

**Designation (painting).** A targeting laser (the Grey Scout's, 15 km; the Imperial Recon
frigate's, 20 km) paints the ship it is on while it is in range and in sight (not behind an
asteroid or a wreck) and the painter's weapons work. The paint lasts 1.5 s after the laser
leaves. A painted ship is in reach of the Imperial Assault frigates' missiles from 12 km rather
than 8 (half as far again), and the painting faction's turrets lay their fire on it: their shots hit it
a quarter harder. For the Greys the paint is also a sign: the Scout has you, and has called
another band in. The HUD warns you with a tone and says
who paints you (named only once your sensors have named it), its bearing and how far it is.

**ECM jamming.** The Grey Shroud's jammer puts a field 6 km round it, 60 % at its heart and
falling off to nothing at its edge (45 % at 3 km, 33 % at 4 km, 18 % at 5 km), less your ECCM, and
never over 90 %. The HUD shows how much you take ("JAMMED"). Inside it:

- **Sensors.** They see that much less far (60 % jamming: 12 km for an ordinary ship), and name
  any contact only within half of that, so even pirates and Vrask can show as unknown contacts.
  Your markers jitter.
- **Ghosts.** Three ghost contacts go slowly round the jammer, 2.5 to 5.5 km out, shown only on a
  jammed ship's sensors as unknown contacts. Fly within 1.5 km of one and it is seen through ("a
  false return") and gone for 90 s.
- **Masking.** A ship in the jammer's field that your sensors haven't named is shown 900 m from
  where it really is, till it is named.
- **Aim.** Your turrets' shots are thrown off, up to 3° at full jamming.
- **Missiles.** Each second in the jamming a missile of yours has a chance (half the jamming at
  its place, less your ECCM) of losing its lock and flying straight on; out of it, it takes the
  lock again.
- **Comms.** An order to your fighters, drones or fleet may not get through (a chance of half the
  jamming: "Comms jammed: the order didn't get through"), and the AI wingman's radio comes through
  with letters lost to static. What players type to each other is left alone.
- **Close in.** Within 1.5 km of the jammer your missiles are scrambled (they go off short) and
  your drones stunned: they drift for 8 s with their guns cold, then have 10 s before it can
  happen again.

**Warp interdiction.** The Imperial Patrol frigate (12 km) and Recon frigate (15 km) carry warp
inhibitors. Inside a field your warp drive won't start a jump ("Can't warp: warp inhibited by
..."), and a jump already charging is cut short as a field comes over you; docking, landing and
cruise still work. A field is off while its ship is destroyed or still lying in wait (a band in
hiding gives nothing away). (A tractor beam, the Grey Reaper's or the
Vrask Snare's, holds you from warping, docking and landing too.)

**EMP.** The Grey Shroud's EMP projector (140) and EMP burst (400 to every ship of yours within
2.5 km, after a 4 s charge the HUD counts down) knock one of your components out for a time: the
weapons (no guns, missiles or beam), the engines (15 % of top speed, 30 % of acceleration) or the
shield generator (the shield drops and doesn't recharge). The Shroud aims at none in particular,
so it is one at random. A shield takes an EMP as any energy, and 30 % of what it stops still
reaches the components; the hull takes a tenth of what gets through. The time is 30 s for a pulse
as strong as the component's toughness (12 % of your ship's full hull), between 2 and 15 s, less
with your ECCM; another EMP while it is out makes it longer, and repairs don't end it early. A
burst at a Sentinel (6,000 hull, ECCM 0.7) knocks a component out for about 3 s through its
shield, or 9 s with its shield down; at a Talon (ECCM 0.1) for 5 s or 14 s.

**Enemy drones and CIWS.** The Imperial Assault frigate (six drones) and the Grey Scout (two)
launch combat drones in a fight: the pirates' drone flown as a fighter (300 hull, its blasters),
named after its ship ("Imperial Assault Frigate A drone"). Your CIWS goes for them as for any
fighter. They come out of a stock: called home when their ship is out of the fight, or no ship of
yours is within 18 km, each one back aboard is stock again; one destroyed is lost till a Patrol
frigate restocks the bay (one every 20 s) or its ship respawns, and they go down with their ship.
The Empire's CIWS (four on an Assault frigate, two on a Patrol frigate, 1.8 km) and the Raider's
chin guns (2.2 km, within 35° of its bow) are point defence, as the Vrask Skink's guns are: they
take your missiles on their way to any Imperial ship first (two CIWS rounds, or one chin-gun round,
bring one down), then your fighters and drones, and with neither, the ship's own target.

**What the HUD shows.**

| Cue | What it means |
|---|---|
| "Unknown contact" by a marker; "UNKNOWN CONTACT" and "HULL unknown" in the target panel | Seen, not yet named: get closer, or wait for it to fire |
| A ship that shimmers | A cloaked ship your sensors see |
| "JAMMED 45%", "sensors, aim, missiles and comms degraded" (violet); jittering markers | In a jammer's field, after your ECCM |
| "Ghost contact: a false return, gone" | You came within 1.5 km of a ghost |
| "Comms jammed: the order didn't get through" | An order lost to jamming: give it again |
| "Targeting laser: ...", "bearing 040, 12.5 km" (amber, with a tone) | You are painted, and from where |
| "EMP charging: ..., 1.8 km—get beyond 2.5 km in 3.0 s" (blue) | An EMP burst about to go off with you in reach |
| "EMP: engines back in 6 s"; "EMP! Our engines are knocked out for 9 s" | A component an EMP has out |
| "Can't warp: warp inhibited by ..." | You are inside a warp inhibitor's field |
| "Unidentified ships drop out of warp nearby" | A Grey Scout has called a band in |
| "The Greys are taking us: 4 of the crew gone, 6 t from the hold" | The Reaper's abduction beam is on you |
| "... vanishing", "... falling back in order" | A Greys band leaving, an Imperial band retreating |

**Countering them.**

- **Signatures.** Close in to name a Grey, or make it fire. A Grey you can't see can't lock your
  warp drive. Get beyond their sensors (18 to 40 km) for 30 s and they give you up.
- **Cloaks.** Fly a ship with good ECCM (a Sentinel or a Warden), and close in: within 3 km the
  Scout runs. Hit it and it is lit up for 8 s, and 4 s more before it cloaks again.
- **Painting.** Kill the painter or knock out its weapons (J, Back + L3 on the pad, aims your fire
  at a target's weapons), put an asteroid or a wreck between you, or get out of its laser's reach.
- **Jamming.** Kill the Shroud, or fly out of its field: it falls off fast towards its edge. Fire
  missiles from outside it and never within 1.5 km of the Shroud. Fly within 1.5 km of a ghost to
  see it through. Give an order again if it doesn't get through.
- **Interdiction.** Destroy the Patrol and Recon frigates, or fly 12 to 15 km clear of them before
  you warp.
- **EMP.** Keep your shield up (it takes most of a pulse), and get beyond 2.5 km in the 4 s the
  HUD gives you. Knock the Shroud's weapons out while it charges and the pulse fizzles.
- **Drones and CIWS.** Keep your CIWS working against their drones, and kill the Patrol frigates
  to stop the restocking. Send missiles at the Recon (it has no CIWS), or in salvos.

Tests: `-sensortest` (the `sensors` stage), and `SensorsTests`, `StealthTests`, `JammingTests`,
`EmpTests`, `DroneBayTests` and `FactionTests`.

### The bridge crew

Your ship has a bridge crew: five stations, each with its own officer, who take your orders,
answer in her own voice with her card on the HUD, and carry them out. Give an order by typing it
on the comms line (**Enter**, in single player too) or by saying it (hold **`**, with Voice
commands on): `Helm, warp to Gilgal`. An order to the crew is handled in your own game and never
sent over co-op. In single player every line goes to the crew. In co-op one that starts with a
station, an officer or `Bridge` always does; one that calls nobody (`attack my target`) does when
it's an order the crew understands and there's no AI wingman in your level (none at all, or the
wingman in another system, where it can't see your ship to help); with a wingman here it goes to
the wingman, as before. A line to someone by name (`Wingman, ...`, a player's name, `everyone`)
and talk go on the channel. Whoever takes it says so: her card, or the wingman's line on comms.

| Station | Called by | Officer (her piping) | Orders |
| --- | --- | --- | --- |
| Helm | `Helm`, `Navigation`, `Nav` | Lieutenant Sofia Reyes (emerald green) | `warp to <place>` (or `fly to`, `set a course for`; a point of interest where you are is flown to, as the map's FLY TO does), `dock` (the station in range, or the nearest here, flown in to), `undock`, `land`, `take off`, `full stop`, `come about` (line up on the target), `fly to the target`, `follow <ship>` (the wingman, a player, a ship of the fleet), `where are we` |
| Tactical | `Tactical`, `Weapons`, `Guns` | Lieutenant Commander Zara Haddad (crimson) | `target the nearest`, `next target`, `target <name>`, `target the wingman's`, `clear the target`, `attack [<name>]`, `attack my target`, `defend <ship>`, `fire missiles`, `charge the main gun`, `guns free`, `hold fire` |
| Flight | `Flight`, `Hangar`, `CAG` | Lieutenant Mei Zhao (yellow) | `launch fighters`, `launch drones`, `launch dropships`, `wing attack`, `wing escort`, `recall the wing` |
| Ops | `Ops`, `Operations`, `Science` | Lieutenant Nadia Volkova (violet) | `mineral scan`, `mine [<ore>] [at <field>]`, `mining laser on` / `off`, `salvage [the wreck of <name>]`, `salvage my target` / `salvage it`, `sell the ore`, `cargo report`, `jettison <ore>` |
| Comms | `Comms`, `Communications` | Ensign Leilani Kahale (white) | `tell the wingman <message>`, `tell everyone <message>` (co-op only; without it, there's no one to pass it to), `last message`, `status report` |

- **Calling them.** A station, an officer's name (`Reyes, dock`), her rank and name (`Lieutenant
  Reyes`, `Commander Haddad`), or `Bridge` for whichever station does that kind of order. An
  order for another station goes to it, and its officer answers: `Helm, fire missiles` is
  Haddad's ("Tactical has it. Missiles away."). Politeness is left off, as the wingman's is.
- **Typed:** the comms line shows the order, marked as to the bridge (`To the bridge: Helm,
  dock`).
- **Spoken:** what [Voice commands](#co-op-comms-and-ai-wingman) hear goes to the crew first, on
  every recogniser (Windows, the browser, Vosk), in single player as in co-op. Only words that
  aren't the crew's go to a wingman, and "no AI wingman in the game" is said only of words that
  were for neither. The comms line shows what was heard, as a typed order is.
  - **Of the recogniser's guesses** (the browser's best five) the first that is an order for the
    crew or a wingman is taken, the crew's before the wingman's.
  - **Misheard station names are put right** (Windows' dictation and the browser), at the start
    of a line with an order after it, and never in a line that is an order already: "health",
    "elm" or "film" is Helm, "tactful" or "practical" Tactical, "fight" or "fright" Flight,
    "hops" or "opps" Ops, "calms" or "comes" Comms ("health, dock" is `Helm, dock`; "comes
    about" stays as it was). A notice says what was changed.
  - **Vosk** (a microphone of one's own) listens for the stations' words, the officers' names,
    ranks and names, `Bridge`, and every order in the table (each place, ore and message filled
    in), after each way of calling the crew: a few thousand phrases with the wingman's. Its small
    model hasn't got "Volkova" or "Kahale", so it listens for them as it heard Piper's voices say
    them ("volkov" or "folk over", "kahala" or "cahill") and puts them back; "dropships" is
    "drop ships". A place it doesn't know ("Helm, warp to [unk]") isn't given to the helm: a
    notice says place names may need typing.
- **Their answers** come from `Resources/Data/bridge_replies.json`, each line said three ways or
  more: an acknowledgement before acting, the outcome after ("We've arrived at Gilgal."), and why
  when she can't ("Can't warp yet: under fire."). Reyes is calm, Haddad clipped, Zhao brisk,
  Volkova precise and Kahale warm, and none of them gives you a title: the captain is in command.
  - **Said in her voice** (`BridgeSpeech`): each answer goes to the speech queue in her own voice
    over the intercom, its stock clip if it has one, else the live voice (see [the officers'
    voices](#co-op-comms-and-ai-wingman)), after any line already being said.
  - **On her card:** as she starts to say it, her card goes up above the ship's console, her line
    typed out in step with her voice (the clip's length, or the live voice's). Her face suits the
    news: alarmed for an urgent report or a "can't" for danger (under fire, hostiles near, the
    ship hit), determined for an attack, a target or a salvo, smiling at an arrival or a job
    done ("Target destroyed.", "Docked at ..."), calm for the rest. Her card, its animation and
    how cards take turns are described under [the bridge officers](#interface-and-presentation).
  - **Shown once:** with the officers' cards shown, an answer is on her card and only there; with
    them as text only, it's a notice and a line on the comms line (`HELM (Reyes): Aye. Laying in
    a course for Gilgal.`), and still spoken. With Bridge crew voice off her card goes up at once,
    typed at its own pace.
- **How they do it.** The flying and the fighting (warping, attacking, following, defending,
  mining, salvaging, selling) are an AI wingman's pilot on your own ship, without a co-op leader;
  it is on only while it has an order of the crew's, so it never fights you for the controls.
  Docking, landing and travel at the place you're at go as the K key and the map's buttons do; the
  rest press your own keys for you. While the crew has the controls the console says what it is
  doing (`HELM: warping to Gilgal`).
- **Your target.** `attack` and `attack my target` go for what you have locked if it's hostile;
  a lock that isn't is refused with its name and side ("Lantern Arcology isn't hostile: it's
  friendly"). With nothing locked, or the lock destroyed, tactical takes the nearest hostile and
  says so ("Engaging Vrask Skink, the nearest hostile."). The attack is done when the target is
  destroyed ("Vrask Skink destroyed."); if it goes first, tactical says why ("it warped out, or
  left", "out of sensor range") rather than "can't".
- **Salvaging your target.** Wrecks can't be locked (they're chosen in the combat menu), so
  `salvage my target` (`salvage it`, `salvage that`, `salvage the target`) means, in turn: the
  wreck chosen in the combat menu, or the one the beam is on; the wreck of what you have locked,
  once it's destroyed (matched to the ship it was, not by name), or of the ship that was locked
  when it died; with the lock still alive, "Vrask Skink isn't a wreck yet"; with nothing,
  "nothing chosen to salvage".
- **Several at once**: `Helm, warp to Gilgal, then dock`, one after another; one that can't be done
  calls off the rest.
- **Taking the controls back.** `Belay that`, `cancel`, `as you were` or `I have the helm` stops
  what the crew is doing, and so does steering or moving the throttle: the helm says "You have
  the helm."
- **Anything else** gets "say again", and a station called with nothing more answers ("Helm
  here."). `Bridge, help` lists the orders on the comms line and puts up the ORDERS list.
- **The ORDERS list** (`OrdersPanel`): every order you can give, by who takes it, with an example
  of each as it is typed. The five stations, each with her officer and the words that call her
  (`Helm, warp to Gilgal`), what any station takes (`Bridge, belay that`, several in a line),
  and the [AI wingman](#co-op-comms-and-ai-wingman)'s orders, called by its name in your co-op
  game (`Wingman, salvage`; outside co-op they're listed for when you're in one). It's made from
  the parsers' own tables (`BridgeOrders.Help` and `CoopBot.Help`), so it lists what they
  understand. At the top it says how to give them: typed (Enter opens the order line), and
  spoken where Voice commands are on; where they can't be (a browser that can't listen, or a
  page that isn't https) it says orders are typed only. Open it with **F1** or **?**
  (Shift+/), the pause menu's **Orders**, or `Bridge, help`; scroll it with the wheel, ↑/↓ or
  W/S, Page Up/Down, Home/End, or the pad's sticks, D-pad and LB/RB; close it with Esc, F1 or B
  (from the pause menu, back to the menu). The game stops while it is up, as for the pause menu,
  but not in co-op. IMGUI, so the same on Windows, Linux and the web (where the browser may keep
  F1 for its own help: then **?** opens it).
- **The pause menu** (each kept for next time):
  - **Bridge crew voice** on or off (on by default): off, the answers aren't spoken.
  - **Bridge officers** shown or text only: the officers' cards, or their answers as text.
  - **Voice commands** and **Microphone**, for speaking to them (and the wingman).
- **Their stock clips:** every answer that is always said the same way was recorded ahead of
  time by `Tools/Voice/render_stock.py`, each in her own Piper voice with the intercom's sound:
  592 small Ogg clips (6.9 MB) in `Resources/BridgeVoice/<officer>` (Reyes 471, Volkova 54, Zhao
  27, Haddad 25, Kahale 15). An answer's `{place}` is recorded only with the names it can take:
  a warp's with each planet, moon and asteroid field, a landing's with the planets and moons a
  ship can land on, a mining run's with the fields. The rest (a station docked at, a reason, a
  target, "we're already at ...") are the live voice's. Run the tool again after changing
  `bridge_replies.json`, and `--check` after.

Tests: `BridgeOrdersTests`, `OrdersPanelTests` (every example in the ORDERS list read as the order
and station it's listed under, every station and help order in it) and `CrewVoiceTests` (EditMode: who an order is for, spoken words to
the right station with their mishearings put right, the crew first and then the wingman, the
grammar, her face for each answer, and an answer on her card or as text, never both; `salvage my
target` and `salvage it` read as the lock, and the co-op rule for an order to nobody);
`VoskTests` (the crew's recorded orders, in a man's and a woman's voice, heard as those orders);
`BridgeCrewPlayTests` (PlayMode: the orders carried out, salvage with a wreck chosen, a dead
ship locked, a live one and nothing, and an answer on her card as she starts to say it, or as
text); and the `bridge` stage of `run_tests.py` (`-bridgetest`: a run through every station in
the Star System, each answer checked on her card and in her voice, then `attack my target` and
`salvage my target` alone and in co-op).

## Controls

There are too many things to do for a key each, so the game has **modes of play**: combat,
mining, navigation, services and fleet. Flying the ship, the camera and the menus are the same in
every mode; the other keys are the mode's own, so the same key can do different things in
different modes. Every mode is played in real time: the game never stops for one, nor for its
menu (only the pause menu stops it).

- **Changing mode.** 1 to 5 on the keyboard (Back + LB / RB on the pad). The controls box in the
  top-left corner shows the mode, its keys, and the keys every mode shares (H, or Back, hides it).
- **The mode's menu.** Tab (Back + Y) opens a list over the game: the combat mode's targets,
  and in later modes their own lists. Choose with ↑/↓ (D-pad) or the wheel (with the pointer
  over the list), act with Enter (A) or a click, close with Tab or Esc (B). The ship can still
  be flown while it is open.
- **Modes taken up by themselves.** The system map is navigation while it is open, and closing
  it (or warping from it) goes back to the mode before. Docking at a station or landing on a
  site's pad is services, and leaving it goes back to the mode before.

**In every mode**

| Action | Keyboard / mouse | Xbox 360 pad |
|---|---|---|
| Throttle / turn | W/S, A/D | Left stick |
| Nose up / down | ↑ / ↓ | D-pad ↑ / ↓ |
| Roll left / right | Q / E | D-pad ← / → |
| Elevator thrusters up / down | Space / Ctrl | RT / LT |
| Level off (nose and roll) | L | Back + A |
| Mode: combat, mining, navigation, services, fleet | 1, 2, 3, 4, 5 | Back + LB / RB (previous / next) |
| The mode's menu | Tab | Back + Y |
| System map (opens in navigation mode) | M | R3 |
| Land / take off, dock / undock | K | Back + B |
| Orbit camera / zoom (with a station's screen up, or the pointer over a mode's menu, the wheel chooses in its list instead) | Right-drag / mouse wheel | Right stick / Back + D-pad ← → |
| Orders to the [bridge crew](#the-bridge-crew), on the comms line (`Helm, dock`), or spoken (with Voice commands on) | Enter, or hold ` (or the mouse's back button) | |
| Help / text size | H / + − | Back / Back + D-pad ↑↓ |
| The ORDERS list: every order to the crew and the wingman, with examples | F1 or ? | (pause menu: Orders) |
| Sound on/off | N | (pause menu) |
| Next song (the music on or off, and the song before: the pause menu) | Shift+N | (pause menu) |
| Pause menu: resume, restart, sound, co-op, the HUD, quit | Esc or P | Start |
| Window / full screen | F11 | |

**Combat mode (1)**

| Action | Keyboard / mouse | Xbox 360 pad |
|---|---|---|
| Fire side guns | F | RB |
| Missile salvo at the target (destroyers, the cruiser) | R | LB |
| Auto-fire on/off | G | L3 |
| Charge main gun (again to cancel) | B | X |
| Next / previous target, or click a ship (the hostiles, then the friendly stations and installations within 30 km: those to fly to, never fired on) | T / Shift+T | Y |
| Stop targeting | X | B |
| Aim at the target's weapons, engines or shield generator, in turn, and back to its hull (a new target starts at the hull) | J | Back + L3 |
| Line up on the target, until the guns bear (again, or steer, to stop) | C | A |
| Fly to the target, to its guns' reach, and line up on it there (again, steer or the throttle to stop) | U | |
| Kinetic strike from orbit | Y | |
| Salvage the destroyed target's wreck, the chosen wreck, or the nearest within 30 km; one out of reach is flown to, and salvaged there (again to stop) | Z | Back + X |
| Choose the next wreck, nearest first | Shift+Z | |
| Menu: the targets in range and the wrecks near, nearest first (Enter targets one or salvages a wreck, C lines up or flies to the wreck, U flies to it, Z salvages) | Tab | Back + Y |

**Mining mode (2)**

| Action | Keyboard / mouse | Xbox 360 pad |
|---|---|---|
| Mining laser on/off | Z | A |
| Mineral scan | V | Y |
| Choose the next / previous deposit found, in the menu's order | T / Shift+T | |
| Order the menu's deposits: nearest, most valuable, richest first | O | |
| List only the deposits with one mineral in them (each found in turn, the most valuable first, then all) | F | |
| Fly to the chosen deposit (or the nearest found), until the laser reaches it (again, steer or move the throttle to stop) | C | X |
| Co-op, on ore in the menu: give all of it to the nearest AI wingman within 50 km | G | |
| Cargo hold list / jettison the cheapest ore | I / J | RB / B |
| Menu: the first 20 deposits found in its order (O) and filter (F), then the ore aboard (the wheel or ↑↓ chooses; Enter chooses a deposit for the laser or ejects that ore; C flies to the deposit; Z chooses it and cuts it, or, out of reach, chooses it to fly to; J ejects the ore) | Tab | Back + Y |

**Navigation mode (3)**

| Action | Keyboard / mouse | Xbox 360 pad |
|---|---|---|
| System map: warp to a place | M | R3 |
| Menu: the points of interest here (Enter flies there; K flies there and lands or docks; C sets the course, marked on screen) | Tab | Back + Y (A flies there, X and lands or docks) |
| Fly to the course set / and land or dock there | Tab, then Enter / Tab, then K (the menu opens on it) | A / LB |
| Stop the auto-travel (or just steer) | X | B |
| Cruise on/off | O | X |
| On the map: choose a place / warp / close | Click, arrows or Tab / WARP, double-click or Enter / M or Esc | Left stick, D-pad or LB/RB / A / B |
| On the map: move / zoom / the whole system | Drag, or Shift + arrows or WASD / wheel or + − / Home | Right stick / LT, RT / |
| On the map: the local map (a planet, its moons and their points of interest) / back / fly to a point of interest here / warp there instead | L or LOCAL MAP / L, Esc or BACK / FLY TO or Enter / WARP or Shift+Enter | Y / Y or B / A / X |
| On the local map: move / zoom / fit it again | Drag, or Shift + arrows or WASD / wheel or + − / Home | Right stick / LT, RT / |
| On the local map: a waypoint / warp to it / take it away | Click empty space / WARP, Enter or click it again / Esc or click a point | |
| On the map: a mini-warp to another player or a wingman | Click their ship, then WARP (or double-click it) | |

**Services mode (4)**

| Action | Keyboard / mouse | Xbox 360 pad |
|---|---|---|
| The services screen (docked, or on its pad; it opens by itself on arriving): storage, refining, building, fitting, selling, buying, crew, the shipyard, as the place offers | Tab or U | A |
| In the site's screen: pages / choose / load, store / act / cancel a job / close | Q E / ↑↓ or the wheel / ← → (Shift for all) / Enter / Backspace / Tab, U, Esc or CLOSE | LB RB / D-pad ↑↓ / D-pad ← →, X, Y / A / Y / B |

**Fleet mode (5)**: the player's other ships (see [Fleets](#fleets)). Orders go to the ship chosen in the menu, or all of them.

| Action | Keyboard / mouse | Xbox 360 pad |
|---|---|---|
| Follow me / guard me (protect) / form up on me | F / G / R | A / X / Y |
| Attack my target / hold position | V / Z | RB / B |
| View the next ship of the fleet (and back to mine) | B | LB |
| Menu: the fleet, and the ships berthed at the yards (Enter: orders go to that ship, or all) | Tab | Back + Y |

In combat mode, V sends the fleet after the target and Shift+V forms it up.

**The captain** is chosen on the start menu, and stays in command for the game.

In the web version, use the page's Full screen button rather than F11.

## Project layout

- `Assets/Carrier/Scripts`: game code: ship control, turrets, CIWS, main beam, shield, health,
  breakup, enemy weapons and sound synthesis. Shots and explosions are reused rather than made
  new each time (`Pool`); the warp drive's rules and its look are separate (`WarpDrive`,
  `WarpEffects`); how each kind of hostile flies is in one table (`PilotPresets`)
- `Assets/Carrier/Resources/Data/ground_units.json`: the planets' ground forces' numbers (hull,
  weapons, names, and how their fighters and gunships fly), read as the game runs
- `Assets/Carrier/Data/star_system.json`: the star system's planets, moons and asteroid fields
  (where they are, their size, look, mass, map colour and description), read by the scene
  builder; rebuild the scenes after changing it
- `Assets/Carrier/Scripts/Demo`: input and gamepad support (`CarrierDemoInput`), the HUD
  (`ShipHud`, the ship's console and the captain), the pause menu and system map, camera,
  autopilot, landing and docking. Gameplay code doesn't call the HUD: it posts messages to
  `Notices` and adds what can be targeted to `Targets`, and the HUD reads those
- `Assets/Carrier/Harness`: the self-tests, the autotest and the demo reel recorder, in their own
  assembly (`Carrier.Harness`) so the game can't come to depend on them
- `Assets/Carrier/Resources/Captains`: the five captains' portraits, 26 each
  (`<captain>_neutral.jpg` and `<captain>_<expression>_<step>.jpg`), generated as described
  under The captain
- `Assets/Carrier/Resources/Bridge`: the five bridge officers' portraits, 14 each, made by
  `Tools/Portraits` as described under The bridge officers
- `Assets/Carrier/Shaders`: the shield bubble and planet atmosphere shaders (URP, additive)
- `Assets/Carrier/Editor`: `CarrierBuilder` generates the materials, prefabs, breakup chunks and
  scene; `CarrierPlayerBuild` builds the Windows, web and Linux players; `CarrierCommandWatcher` runs builds from
  a trigger file
- `Assets/Carrier/Models`: custom models (frigate hull, ball turret, CIWS, beam emitter, carrier
  parts, drone, missile)
- `Assets/WebGLTemplates/StarSystem`: the web page (full-window canvas, loader, Full screen
  button) and `xbox360.js`; `Assets/Carrier/Plugins/WebGL` holds the bridge between the game and
  the page
- `Assets/Carrier/Scripts/Net`: co-op: the connection (`CoopClient`, over a WebSocket in both
  the Windows and web versions), the shared world (`CoopWorld`), other players' ships
  (`RemotePlayer`) and the co-op panel (`CoopMenu`)
- `Server/CoopServer`: the co-op server (.NET 8, Windows and Linux), the program around
  `Server/CoopServer.Core`, which holds the rooms and the settings; `Server/CoopServer.Tests` its
  unit and integration tests, which use Core directly
- `Assets/Carrier/Tests`: the game's unit and integration tests (Unity Test Framework). The game's
  code is its own assembly, `Carrier.Game` (`Assets/Carrier/Scripts`), and the editor tools are
  `Carrier.Editor`, so the tests can reference them
- `Tools/Tests`: `run_tests.py`, which runs every test, and the regression baselines
- `Tools/CoopTest`: the co-op server test, the scripted second player and the reel's wingmen
- `Tools/WebTest`: the headless Chrome gamepad test and its stand-in controller
- `Tools/Blender`: the scripts that make those models (frigate conversion from GLB, ball turret,
  CIWS, beam emitter, carrier parts, the refineries, factories and landing pad) and preview
  renders, and the pictures of the refined materials and ship parts (`build_goods.py`)
- `Tools/Textures`: the script that makes the industrial sites' textures
- `Tools/Portraits`: the scripts that make the bridge officers' portraits on an InvokeAI server
- `Assets/Carrier/Scripts/Industry`: the industry: its data, the sites' storage and production
  lines (`IndustryLedger`), the parts fitted to a frigate (`ShipFittings`) and the save
- `Assets/Carrier/Scripts/World`: the world's clock and memory (`WorldState`), the places
  loaded only when near (`StreamedVisual`), positions in doubles (`Double3`), far bodies drawn
  nearer (`ScaledSpace`), and the planets' ground seen from space (`PlanetTerrain`,
  `PlanetMaps`)

## Building

1. Open the project in Unity 6000.6.
2. Run **Tools > Carrier > Build Everything** to generate the materials, prefabs and scene.
3. Run one of these:
   - **Tools > Carrier > Build Star System** for `../Builds/StarSystem/StarSystem.exe`;
   - **Tools > Carrier > Build Star System (Web)** for `../Builds/StarSystemWeb/`;
   - **Tools > Carrier > Build Star System (Linux)** for `../Builds/StarSystemLinux/StarSystem.x86_64`
     (it needs Unity's Linux Build Support (Mono) module): chiefly to run an AI wingman on a
     Linux server, beside the co-op server.

   The deprecated games are under **Tools > Carrier > Deprecated**, for
   `../Builds/CarrierDemo/CarrierDemo.exe` and `../Builds/AsteroidAmbush/AsteroidAmbush.exe`.

The Windows players use DirectX 11, which is the stable choice on hybrid AMD + NVIDIA laptops.

After a Windows or Linux build, `ThirdPartyNotices` puts the third-party licences beside the
player (`THIRD_PARTY_FLITE.txt` for the live voices: Flite and the CMU ARCTIC voices;
`THIRD_PARTY_VOSK.txt` for the offline voice commands: Vosk, its model, and the MinGW runtime
under the GCC Runtime Library Exception; `THIRD_PARTY_PIPER.txt` for the stock voice lines'
Piper voices), Vosk's model (`vosk-model`, 68 MB) from `Tools/Voice/vosk-model`, and the bridge
officers' voices (`flite-voices`, 26 MB) from `Tools/Voice/flite/voices`. The web build has only
`THIRD_PARTY_PIPER.txt` (the stock lines are in every build).

## The web version

The web build of Star System uses WebGPU where the browser supports it and falls back to
WebGL 2 elsewhere. The badge in the corner of the page shows which one is in use.

- **Hosting.** Upload `index.html`, `xbox360.js` and the `Build` folder, keeping the folder
  layout. Serve them over https, because browsers allow WebGPU only on secure pages (or on
  localhost). No special server settings are needed, as the game can unpack its own compressed
  files. Loading is faster if the server sends the `.unityweb` files with the header
  `Content-Encoding: br`.
- **Setting it up on a web server**, step by step:
  1. Unzip `battlecruiser-4000-bc-star-system-web.zip` (the release's) or build it
     (**Tools > Carrier > Build Star System (Web)**, into `../Builds/StarSystemWeb/`). Co-op
     with API keys (step 5) needs the 22 Nov 2026 release or later, or a build from source.
  2. Copy what is in its folder (`index.html`, `xbox360.js`, `Build/`) to the web server's
     folder for the game, keeping the layout.
  3. Serve it over **https** (WebGPU needs a secure page; plain http falls back to WebGL 2, and
     localhost counts as secure). Any static web server will do: nginx, Apache, IIS, GitHub
     Pages, a CDN.
  4. Optional, for faster loading: the `Content-Encoding: br` header above (in nginx:
     `location ~ \.unityweb$ { add_header Content-Encoding br; default_type application/octet-stream; }`).
  5. For co-op from the page: run a co-op server (see [Running the server](#running-the-server))
     with a certificate, so the page can reach it over `wss://`, and give each player an API
     key. A link like `https://<site>/?server=<host>:<port>&name=<name>&apikey=<key>&connect`
     opens the game straight into it. Without `apikey` in the link, the first visit is turned
     away for having no key: the player types it into the co-op panel (the pause menu, Co-op)
     once, and it is kept, for that name, in that browser.
- **Trying it locally.** From the build folder, run `python -m http.server 8080` and open
  `http://localhost:8080`.
- **Gamepads.** Chrome and Edge on Windows report an Xbox 360 pad in the standard layout.
  Firefox on Linux and the macOS 360Controller driver report the raw layout instead, and
  `xbox360.js` translates it so the game still sees a normal gamepad. Rumble works through the
  browser.
- **Quitting.** Quit in the pause menu closes the game, and the page offers Play again.

## Co-op

Up to seven players can fly together in Star System, on Windows or in the web version (and in
the two deprecated games), through a small server that any of them (or a machine elsewhere) runs.

### Joining a game

When the game starts it asks whether to play alone or join a co-op game, with your name, the
server's address and port, and your **API key**. The same panel is under **Co-op** in the pause
menu. While you're connected, a panel at the top of the screen lists the players, who is
hosting, and the round trip to the server.

- **The API key.** A server lets in only players with one of its keys, unless its owner has
  opened it to everyone. Ask the owner for a key (see [Running the server](#running-the-server))
  and paste it into the panel. It shows only its first characters there.
- **Kept for next time.** The Windows version keeps one key with the rest of the panel. The web
  version keeps a key for each player name, in that browser, so people sharing a browser each
  keep their own: typing another name brings up that name's key.
- **Turned away.** Without a key, or with one the server doesn't know (or has revoked), the panel
  says so.

**Which star system.** Each star system is its own room on the server: the players in the
Testing System play together, and those in the Nine Hells together. The players panel at the top
of the screen names the system each player is in when it isn't yours ("Bot (Nine Hells)"). If
everyone else (other players or an AI wingman) is in another system, the co-op panel has a
**Join them in the Nine Hells** button (Enter, or A on the pad) and stays open until you choose
(it closes by itself once you're connected otherwise). It takes your frigate, captain and
connection there, as the pause menu's **Star system** item does. Each system keeps its own
save, so your hold, credits and parts there are that system's.

To skip the question, start the game with `-connect <address>:<port> [-name <name>] [-apikey
<key>]` (and `-system ninehells` to start in the Nine Hells), or open the web version with `?server=<address>:<port>&name=<name>&connect`. A key given
with `-apikey` (or `&apikey=<key>` in the page address, for automated tests) is used but not
kept.

### What is shared

- **Ships.** Each game shows the other players' ships, smoothed, with their names, each as the
  frigate its player flies and in its player's paint (the scheme's code goes with every update
  of the ship; an older game leaves it out, and its ship is shown unpainted). A ship disappears
  while its player is in warp, on a planet or destroyed.
- **Enemies.** Each level has a host: the first player there. The host's game runs the enemies,
  and every other game shows copies that follow them. A hit on a copy goes to the host's game,
  which applies it, so a kill counts for everyone. Enemies go for whichever player is nearest,
  and their hits land on that player's ship.
- **Fire.** Shots, missiles and main-gun beams appear in every game.
- **Tractor beams.** The host's game tells a player's game when its enemies' beams hold that
  player's ship, and that game pulls its own ship; a hold not renewed for 1.5 s lets go. Every
  game shows the beams.
- **Boarding.** A player's crew is in their own game. When the host's pods (or a Fang's ram)
  get aboard another player's ship, the host tells that player's game, which fights the boarders
  and decides whether the ship is taken. Every ship's updates say how many boarders are aboard
  and whether it was captured, so the other games show no explosion. A missile or pod shot down
  by a game's own ships goes down in the others too.
- **Hand-over.** When the host leaves, the next player takes the enemies over where they are.
- **More players, harder enemies.** Every encounter in space is scaled for the number of
  players flying in the level. This covers raiders, ambushes, capital ships and station guns.
  Players who have landed on a planet don't count until they take off again. Each
  player after the first adds 60% to every enemy's hull and shields (shields also recharge
  faster), and 12% to the damage of its guns, missiles and beams. With seven players, enemies
  are 4.6 times as tough and hit 1.72 times as hard. When players join or leave, enemies keep
  how damaged they are. The players panel shows the current scaling, and a message announces
  each change. Fights on a planet's surface are each player's own, so they aren't scaled.
- **The Star System.** Every game runs the orbits on the same clock, so the planets, stations
  and everything round them are in the same places for everyone.
- **Not shared.** Fights down on a planet's surface stay in each player's own game. The pause
  menu doesn't pause the game while you're connected.

### Running the server

Ready-built servers for Windows and Linux are on the
[22 Nov release](https://github.com/beknar/battlecruiser-4000-bc/releases/tag/star-system-2026-11-22): `battlecruiser-4000-bc-coop-server-windows.zip`
and `battlecruiser-4000-bc-coop-server-linux.tar.gz`. The 14 Nov release's servers have no API
keys, and the 3 Nov release's speak co-op protocol 1 and can't host the current game.

The server is in `Server/CoopServer` (.NET 8). It runs on Windows and Linux and needs nothing
else installed when built as below.

```
CoopServer [--port 7777] [--bind 0.0.0.0] [--max-players 7]
           [--allow 192.168.1.0/24,10.0.0.5] [--config coopserver.json]
           [--cert server.pfx --cert-password secret] [--keys coopkeys.json] [--open]
           [--chat-log <folder>]
CoopServer --new-key <name> [--ai]      make an API key, then exit
CoopServer --list-keys                  list the keys made, then exit
CoopServer --revoke-key <name|key>      revoke a key, then exit
```

- **Settings.** They are in `coopserver.json` next to the program, and anything given on the
  command line wins over the file. `CoopServer --help` lists them all.
- **Allow-list.** `allow` (or `--allow`) limits who may connect, by single IPs or CIDR ranges,
  IPv4 or IPv6. Anyone else is refused with HTTP 403. An empty list lets anyone in.
- **Players.** `maxPlayers` (or `--max-players`) is how many can be on at once: seven by
  default. A `coopserver.json` kept from an older copy keeps its own number (4 in those).
- **API keys.** Every player, and every AI player, needs one of the server's keys to join.
  Without one, the server turns them away.
  - Make a key with `CoopServer --new-key Alice` (add `--ai` for an AI player), or type
    `newkey Alice` (`newaikey Wingman`) in the console of a running server. The key is printed
    once: give it to the player, who pastes it into the game's co-op panel. An AI player is
    started with `-apikey <key>`.
  - `--list-keys` (`keys` in the console) lists them, and `--revoke-key Alice` (`revoke Alice`)
    revokes one, by its name, the whole key, or its first characters (as many as the list shows,
    or more; a start that more than one key shares revokes none). A key made or revoked counts at
    once, even while the server runs: within a few seconds the players using a revoked key are
    told and disconnected.
  - The keys are kept in `coopkeys.json` next to the settings (`keysFile`; `--keys <file>` on the
    command line is from the folder it is run in). Only each key's hash is stored, never the key
    itself. The file is changed under a lock, so a key made or revoked beside a running server
    can't be undone by it. If the file can't be read (it was hand-edited and broken), no one gets
    in and no key can be made or revoked until it is mended, so the keys in it aren't lost.
  - The status page shows who is on, but not whose key each came with (anyone the allow-list
    lets in can read it); the console's `status` does.
  - A new server has no keys, so no one can join until one is made: its console says so.
  - `"requireKey": false` (or `--open`) lets in anyone the allow-list does, without a key.
- **Chat log.** `chatLog` (a folder, next to the settings unless a full path; or `--chat-log
  <folder>`) keeps a log of the comms channel, to build a set of conversations for a later AI
  wingman. It is off unless set.
  - **What's logged:** every chat message and every wingman's HUD status ("doing") line, in
    every room. Each line has the time (UTC), the room, the sender's id and name, and whether
    they came with an AI key. A message to one player also has `to`, and the text is kept up to
    2000 characters.
  - **How a message was made (`via`):** a wingman's game tags its messages `order`,
    `personality`, `llm` (said through its API, as Claude's answers are), `fixed`, `paused` or
    `event`. A player's spoken command is tagged `voice`, and a typed message has no tag.
  - **Rooms:** players coming into and leaving rooms are logged too, with who else is there,
    so one conversation can be told from the next.
  - **Files:** one a day, `chat-yyyy-MM-dd.jsonl`, with one JSON object a line. They're written
    on a thread of their own, so the server never waits on the disk.
  - **Floods:** at most 5 of a player's lines a second are logged, so a game flooding the
    channel can't fill the disk. Everything it sends is still passed on.
  - **Players are told:** the welcome says the log is kept, so a player's game shows a notice
    and the wingman mentions it when it greets them.
  - **Making a database:** `python Tools/CoopAI/chat_dataset.py <folder> [--out <folder>]
    [--anonymise]` turns the logs into `conversations.jsonl` and `pairs.jsonl`.
    - `conversations.jsonl` has one line per conversation in a room, from when someone came in
      until it emptied or went quiet for 30 minutes.
    - `pairs.jsonl` has each wingman answer with the player's message it answers, how the
      answer was made, and what the wingman was doing.
    - `--anonymise` replaces the people's names with Player 1, 2 ... in both files.
- **Live changes.** Saved changes to the file's `allow`, `maxPlayers` and `requireKey` take
  effect at once, without a restart.
- **Console.** While the server runs, type `status` for who is on (and whose key each player
  joined with), `newkey <name>`, `newaikey <name>`, `keys`, `revoke <name|key>`, `reload` to
  re-read the settings, or `quit`.
- **Status page.** `http://<server>:<port>/` shows the same status to allowed addresses.
- **Web players.** A web page served over https can only connect to `wss://`, so give the
  server a certificate (`--cert`), or put it behind a proxy that has one. A page served over
  plain http, or from localhost, can use `ws://`. When the page comes from the co-op server's
  own host and the port it was given doesn't answer over `wss://` (the plain 7777, say), the
  game tries the page's own address next, `wss://<host>/coop`, so a proxy there (nginx's
  `location /coop { proxy_pass http://127.0.0.1:7777/coop; ... }`, with the WebSocket upgrade
  headers) works with the default port. Behind such a proxy every player connects from the
  proxy's own address (127.0.0.1), so an `allow` list can't tell them apart: leave loopback
  out of it, or rely on the API keys.
- **Firewall.** Open the port (TCP) on the server's firewall for players on other machines.

#### Setting up a standalone server on Windows

The API keys these steps use need the 22 Nov 2026 release's server or later, or one built from
source (see [Building the server](#building-the-server)).

1. Unzip `battlecruiser-4000-bc-coop-server-windows.zip` somewhere it can stay, say
   `C:\CoopServer`. Nothing else needs installing.
2. Edit `coopserver.json` next to `CoopServer.exe` if needed: the port, the player limit, an
   allow-list, a certificate for `wss://` (give its full path, e.g. `C:\CoopServer\server.pfx`).
3. Make a key for each player and AI player, in a command prompt there:
   `CoopServer.exe --new-key Alice` (`--ai` for an AI player). Send each their key.
4. Let players in through the firewall (as administrator):
   `netsh advfirewall firewall add rule name="Battlecruiser co-op" dir=in action=allow protocol=TCP localport=7777`.
5. Start it: `CoopServer.exe`. Its console shows who joins and takes the commands under
   **Console** above.
6. To start it with Windows, without anyone logged in, in PowerShell as administrator (in its
   own folder, with no time limit, started again if it stops):

   ```
   $a = New-ScheduledTaskAction -Execute "C:\CoopServer\CoopServer.exe" -WorkingDirectory "C:\CoopServer"
   $t = New-ScheduledTaskTrigger -AtStartup
   $s = New-ScheduledTaskSettingsSet -ExecutionTimeLimit ([TimeSpan]::Zero) -RestartCount 3 -RestartInterval (New-TimeSpan -Minutes 1)
   Register-ScheduledTask -TaskName "Battlecruiser co-op" -Action $a -Trigger $t -Settings $s -User SYSTEM -RunLevel Highest
   ```

   Run that way it has no console: its status page (`http://localhost:7777/`) shows who is on.
   Keys can still be made beside it while it runs (`CoopServer.exe --new-key Bob`), and count
   at once.

#### Setting up a standalone server on Linux

As on Windows, the API keys need the 22 Nov 2026 release's server or later, or one built from source.

1. Unpack it: `sudo tar xzf battlecruiser-4000-bc-coop-server-linux.tar.gz -C /opt` (it makes
   `/opt/CoopServer`), and `sudo chmod +x /opt/CoopServer/CoopServer` if needed. It is a single
   self-contained program: no .NET to install.
2. A user for it to run as, owning its folder:
   `sudo useradd -r coopserver && sudo chown -R coopserver /opt/CoopServer`.
3. Edit `/opt/CoopServer/coopserver.json` if needed (`sudo -u coopserver nano ...`).
4. Make the keys, as that user (so the keys file stays theirs):
   `sudo -u coopserver /opt/CoopServer/CoopServer --new-key Alice` (`--ai` for an AI player),
   and `--list-keys` / `--revoke-key` later.
5. Open the port: `sudo ufw allow 7777/tcp` (or your firewall's way).
6. Run it as a service, `/etc/systemd/system/coopserver.service`:

   ```
   [Unit]
   Description=Battlecruiser 4000 BC co-op server
   After=network-online.target

   [Service]
   ExecStart=/opt/CoopServer/CoopServer
   WorkingDirectory=/opt/CoopServer
   User=coopserver
   Restart=on-failure

   [Install]
   WantedBy=multi-user.target
   ```

   then `sudo systemctl enable --now coopserver`. `journalctl -u coopserver -f` follows its
   log. Keys made while it runs (step 4) count at once.
7. For web players on an https page, either:
   - a certificate for the server itself (`certificate` in the settings, its full path); or
   - a reverse proxy with one in front (nginx with `proxy_pass` and the WebSocket upgrade
     headers) forwarding to the server. Then have the server listen on this machine only
     (`"bind": "127.0.0.1"`), don't open its port (skip step 5; open the proxy's 443 instead),
     and leave the allow-list empty: behind a proxy every player seems to come from the proxy's
     address, so it can't tell them apart. The API keys still keep out anyone without one.

#### Building the server

To build it, install the .NET 8 SDK and run this from `Server/CoopServer`:

```
dotnet publish -c Release -r win-x64   -o ../../../Builds/CoopServer/win-x64
dotnet publish -c Release -r linux-x64 -o ../../../Builds/CoopServer/linux-x64
```

Each build is a single self-contained file (about 47 MB) plus `coopserver.json`. On Linux,
`chmod +x CoopServer` first.

### Co-op comms and AI wingman

**Comms.** In a co-op game, press **Enter** to open a line at the foot of the screen, beside the ship's console. Type a message, then
press **Enter** to send it to everyone in your level, or **Esc** to drop it. A line that starts
with a station or an officer of your [bridge crew](#the-bridge-crew) (`Helm, dock`) is the
crew's: it is shown to you alone and never sent. The last few
messages show under it, each wrapped over as many lines as it needs, and fade after about 20
seconds. They scale with the HUD text size. A message that starts with its sender's name (the
wingman's do) doesn't show the name twice. Each message from someone else also goes to the
captain's notices. The server passes chat on like any other game message (type `chat`, field
`text`, 400 characters at most, and `via`, how it was made, for the server's chat log), and
logs it if its chat log is on. The bot's `/say` answers `"cut":true`
when it had to shorten a message.

**The AI wingman.** Any copy of the Star System game can join as an AI player. Start it with
`-coopbot`:

```
StarSystem.exe -coopbot -connect <address>:<port> -name Wingman [-frigate Lancer] [-botport 7781] [-chatmode llm|personality|paused] [-batchmode -nographics]
```

- **On a Linux server**, beside the co-op server: unpack the Linux build (say to
  `/opt/StarSystemBot`), `chmod +x StarSystem.x86_64` (a build made on Windows loses the flag),
  and run `StarSystem.x86_64 -batchmode -nographics -coopbot -connect 127.0.0.1:7777 -apikey
  <an AI key> -name Wingman` as a service (its own user, `HOME` set to a folder it can write,
  `Restart=always`, after the co-op server). It uses about half a CPU core and 340 MB. The sound
  card errors in its log, on a server without one, do no harm.
- It needs no window. It flies the starting frigate unless given another, and never touches
  your save.
- It greets the players, then forms up on the first one to join. If that player warps far
  away, it warps after them.
- It can't land with its leader: each player's planet surface is their own, unseen by the
  others. When its leader lands, it warps to that world's high orbit, says it is holding there,
  and forms up again when the leader takes off. It doesn't follow a player into another star
  system; the bot starts in the system given with `-system`.
- It fights any enemy that comes within 6 km, then goes back to its order.
- Its pilot flies through the same controls a player uses: the autopilot inputs, the throttle,
  the target, the guns, the bow beam, missiles, the warp drive and docking.

To give it orders, start a message with its name (`Wingman, ...` or `@Wingman ...`), after a
`hey` or `ok` if you like (`Hey Wingman, mine`). `all ships`, `everyone` or `wingmen` reaches
every bot. Politeness is left off an order: `Wingman, can you mine some asteroids please?` is
`mine`. It answers each order on the channel.

| Order | What it does |
| --- | --- |
| `follow me` or `follow <name>` | Forms up on that player. `escort` and `form up on` do the same. |
| `regroup` | Forms up on whoever said it. |
| `defend me` | Comes to whoever said it, from wherever it is (a mini-warp if they're more than 15 km off), and fights what's on them: what they have locked, else the nearest enemy within 9 km of them. Then it stays on them as `follow` does. `cover me`, `help me`, `protect me`, `back me up` and `I'm under attack` do the same, and `defend <name>` goes to another player. If it's in a fight of its own and its warp drive won't go (under fire, or hostiles engaged near it), it says "fighting here, coming when clear" and breaks off as soon as the drive will. With only one wingman in the room, `I'm under attack` or `help me` needs no name (a plain `help` still does, and is the help list). |
| `hold` | Stops where it is. |
| `attack [target]` | Fights that target, or the nearest enemy (within 30 km). A name is matched as typed (any part of it), else loosely among the enemies, by sound or a letter or two off, as a recogniser mishears it: `attack Frank Hunter` is the Vrask Fang Hunter, and the answer gives the real name. With no enemy near it but one near its leader (or whoever said it), it goes to the leader's fight. A target far off is warped to. `engage`, `kill`, `fire on`, `shoot` and `take out` do the same. It never attacks a player. |
| `attack my target` | Fights what whoever said it has locked: their game sends its lock with its ship (`tg` in the ship message, an enemy's id, the same in every game; never a player). `my target`, `my lock` and `what I'm shooting at` do the same. It says "you've nothing locked", "that's not an enemy: Thalassa Highport", or, from a game too old to send its lock (`CoopWire.Content` below 3), "your game doesn't say what you've locked". |
| `<target's name>` | A target's name alone (`Wingman, Fang Hunter`) attacks it, the nearest with that name. Only an enemy whose name it is, or has those words in a row, so talk isn't taken for an attack. |
| `where are you` | Says where it is (the nearest place), how far from whoever asked, and what it's doing. `what's your position` does the same. |
| `warp to <place>` | Warps there, then holds. |
| `dock` | Docks at the station it is at. |
| `mine` or `mine at <field>` | Mines asteroids: warps to the field (the one it is at, or the nearest), scans, flies to the nearest deposit and cuts it until the hold is full, then warps to the nearest market (a station or base that buys ore), docks, sells the ore and goes back for more, over and over. `start mining` and `mine asteroids` do the same, and words after `mine` that don't name a field (`mine some rocks`, `mine the nearest asteroids`) mean the nearest. Given again while it's already mining there (for the same rocks), it carries on rather than starting the run over. |
| `mine <mineral>` | Mines the rocks richest in that mineral, in the field it's at or the nearest (`mine gold at the Inner Belt` names one). The laser takes a rock's whole mix, so it's the rocks with the biggest share of it in sensor range (12 km); rocks as rich are taken biggest first, then nearest. A mineral is known by its name or symbol, in any case, singular or plural (`platinum`, `Pt`, `He-3`, `helium 3`, `rare earths`, `diamond`, `ice` for water), and is matched before a field's name. `mine for gold`, `go after helium-3`, `go for gold`, `look for platinum` and `mine at the Inner Belt for gold` do the same. With none of it in the rocks in range it says "no platinum in the rocks here; mining what's worth most" (once each time it reaches a field) and mines the most valuable instead. The answer, the HUD's line and `/status` say what it's after ("mining for platinum in Inner Belt"). |
| `mine the most valuable ore` | Mines the rocks worth most a tonne (the whole mix, at the market's prices) in sensor range, the biggest first among those worth the same. `mine the best rocks`, `mine the richest asteroids`, `go after the most valuable ore` and `hunt for the best rocks at the Outer Drift` do the same. |
| `sell` | Takes the ore aboard to the nearest market now, sells it, then goes back to mining. |
| `salvage` | Strips the wrecks fights leave, with the salvage beam a player has: the nearest within 30 km, warping to it if it's more than 15 km off, then flying in till the beam reaches it (1.5 km and the wreck's size), and holding still in combat mode while the beam takes a sixth of it a second. When it's stripped it takes the next wreck near, and with none left it says so ("nothing left to salvage; 84 t taken") and goes back to the order before (following or defending its leader, mining, or holding). With the hold full it warps to the nearest market, docks, sells everything aboard (steel plate, aluminium sheet, copper wire, parts, any ore) and goes back to the wrecks. A fight near it is fought first, the beam off, then it says "back to salvaging". `scavenge`, `salvage the wrecks`, `salvage that wreck` and `start salvaging` do the same; `salvage the wreck of the Fang Hunter` (or `salvage the Fang Hunter`) starts with that one, matched by name as a target's is. `salvage my target` (`my lock`, `what I'm targeting`) starts with the wreck of what whoever said it has locked (`tg`, as `attack my target` reads it): every game has its own wrecks, so it finds its own, left by that enemy in its game; with the enemy still alive it says "Vrask Skink isn't a wreck yet", and "you've nothing locked" with no lock. With no wreck near it says "nothing to salvage within 30 km". Every game has its own wrecks, so what it takes is never a player's. The HUD's line says which wreck it's on and the tonnes aboard ("salvaging the wreck of Pirate Cruiser: 64 t aboard"), and `/status` has the step, the wreck, what's left in it and the wrecks near. |
| `give me the parts` | Hands the parts aboard to whoever asked (as `give me your ore` does), and from then on keeps the parts it salvages for them rather than selling them, handing them over whenever that player is within 50 km (every 5 s at most; a minute later if their hold was full). Parts kept past half its hold are sold after all, so they can't fill it for ever. With none aboard yet it says it'll keep them. |
| `cargo` | Reports what is in its hold (ore and goods by weight, the most first, then parts), how full the hold is, and its credits. `what's in your hold?`, `how full is your hold?`, `inventory` and `manifest` do the same. |
| `give [N] credits [to <name>]` | Transfers credits from its hold to that player (whoever asked, if no name is given): N (`give me 500 credits`, `transfer 2k credits to Ann`, `give Ann 500 credits`, `pay me 300`), half (`give me half your credits`) or all (`give me all your credits`). Without an amount it asks how many. The player's game adds them to the ship's hold and says so. Credits go only to human players in the same level, and only from a player the server let in with an AI key (on an open server, one that says it is a bot). They come back to the wingman if the player's game doesn't confirm them within 10 s, and a game that only sees them after 6 s refuses them. |
| `give me your ore` | Hands ore from its hold to that player's (whoever asked, unless it's `give <name> ...`): all of it (`give me your ore`, `give me everything`), one mineral (`give me the platinum`, `hand over the iron`), so many tonnes (`give me 100 t of iron`, `give me 50 t of ore`, the most valuable first) or half (`give me half your gold`). Without an amount (`give me some iron`) it asks how much. The player's game loads what fits and says so, and what there's no room for comes back aboard (it says so too). |
| `take my ore` | The player's own game reads its own order as it goes out (typed or spoken) and sends the ore with it: all of it (`take my ore`), one mineral (`take the iron`) or so many tonnes (`take 50 t of nickel`). The wingman says what came, and what there was no room for goes back. With `all ships`, the nearest wingman takes it. Nothing a wingman sends can take ore out of a player's hold: only the player's game sends it. |
| `status` | Reports its hull, shield, missiles, hold, credits, what it is doing and where it is. |
| `chat on`, `chat off`, `chat pause`, `chat resume` | Switches its chat mode (see below) to `llm`, `personality`, `paused`, or back to the mode before the pause. Only its leader or the game's host may switch it. If it has neither, anyone may. `chat mode?` says the mode. |
| `your name is <name>` | Renames it: it asks the server for the name and answers in it ("Ace: Ace it is. Orders by my new name: "Ace, help"."), and from then on answers only to it. `call yourself <name>`, `rename to <name>`, `rename yourself <name>` and `change your name to <name>` do the same. Only its leader or the game's host may, as with the chat mode. The server refuses a name another player has (whatever its capitals), `all ships`, `everyone` or `wingmen`, or one starting with a greeting word (`hey`, `hi`, `ok`, `okay`, `oi`, `right`), and it says why. It keeps the name for its next start, stored under the name it was launched with (as its chat mode is), and a kept name wins over `-name`. On a server too old to rename it says so after 6 s. |
| `help` | Lists these orders, in one message (made from `CoopBot.Help`, the table the [ORDERS list](#the-bridge-crew) shows with an example of each; should the list outgrow a message, the rest are left to the ORDERS list, and it says so). |

**Ore between ships.** Ore goes from a player's hold to an AI wingman's and back, by the orders
above, or with G on a mineral in the mining mode's menu (Tab), which hands all of it to the
nearest AI wingman (the menu's hold heading says who, and how far, when one is near). It works
as credits do, with new messages, `cargo` and `cargook` (`CoopCargo`), which carry the hold's
own item ids, so refined goods and parts can go the same way later:
- **Who.** Only between a person and an AI wingman (an AI player the server let in with an AI
  key, or on an open server one that says it is a bot), in the same level, within 50 km.
- **The sender** takes the items out of its hold and holds them 10 s for a receipt.
- **The receiver** refuses a message older than 6 s, so cargo is never both refunded and
  received. Otherwise it loads what fits and answers with a receipt of what it loaded. The rest
  goes back into the sender's hold, and all of it when no receipt comes. Both games run the
  refund.
- **The save.** The player's game saves the hold at once when cargo goes out and when any comes
  back or in (the hold is otherwise saved 3 s after a change), so closing the game can't keep
  ore that has gone.
- **Not caught.** A receipt that comes after the 10 s, or is lost when the connection drops,
  leaves the cargo both refunded and kept, as with credits. It's rare and left as it is.
- **Tests.** `CoopCargoTests` (EditMode): the orders read, what an order takes out of a hold, a
  partial receipt, a refusal and a refund, who may and how near. The `aibot` stage moves ore
  both ways (below).

The co-op panel (the pause menu, Co-op), opened while connected, lists the AI wingmen, each with
**RENAME**. Type the new name and press OK (or Enter): it goes out on the comms as the order
`<name>, your name is <new name>`, so the wingman's own rule says who may. A name no one may have,
or another player's, is refused in the panel first. The server's `name` message renames a player
and answers `renamed` (`ok`, the name it has now, and `why` when refused) to the one who asked;
everyone gets the roster. A server before it passes `name` on to the room, where no game acts on
it. Windows' keyword phrases follow the roster, so they have the new name the next time you speak.

Several orders can go in one message, separated by `then`, `and`, `,` or `;`
(`Wingman, warp to Heaven, then dock`, `Wingman, attack the Scavenger and then follow me`). It
carries them out one after another, each once the one before it is over: a warp when it arrives,
a dock when it is docked, an attack when the ship it went for is destroyed, mining when the
first load is sold, salvaging when no wreck is left. Reports (`status`, `cargo`, `where are you`), credits and ore go at once. `mine and sell` is just
mining, since mining sells when the hold is full (and `salvage and sell` salvaging). `follow`, `regroup`, `defend` and `hold` go on until told
otherwise, so one of them before another order is dropped (`stop and dock` docks). An order it
can't carry out (a warp refused, nowhere to dock or sell) calls off the rest, and says so. A new
order that takes time replaces what was still to come; a report or credits on the way don't. A message that isn't all orders is taken as one order (or
talk).

It also says when it starts a fight, when the target is destroyed, when it arrives, when it sells a
load (how much, where, and for how much), when it goes back to mining or salvaging after a fight,
when it has no wreck left to salvage, and when it can't do what it was told. What it's doing is always shown on the HUD, over the comms lines, in a
line of its own that doesn't fade ("Wingman: mining in Outer Drift: 34 t of ore aboard"), so an
order isn't lost when its reply has faded.

**Voice commands.** Orders can be spoken instead of typed: turn on Voice commands in the pause
menu, then hold the ` key (or the mouse's back button) and speak, "Helm, dock", "mine at the
Outer Drift" or "Wingman, warp to Heaven then dock". Words for the [bridge crew](#the-bridge-crew)
go to it first, in single player as in co-op, and are never sent. Anything else goes out on the
comms channel to a wingman as if it had been typed, with filler words left out, spoken numbers as figures ("give me two thousand
credits" is `give me 2000 credits`) and the wingman's name put first if it wasn't said. With
several wingmen it goes to the one last spoken to. A mark shows on the HUD while it listens.
- **Windows:** the speech recognition built into Windows. Dictation hears anything said, but it
  sends the audio to Microsoft to recognise it, and needs Settings > Privacy > Speech: Online
  speech recognition. Without it, a short list of orders is heard offline (each order, alone or
  after a wingman's name, "mine" the common minerals and the most valuable ore, and "warp to" or
  "mine at" each place). Windows' recognisers always
  listen on the default recording device: this is "Windows default" in the pause menu's
  Microphone line, and what you get until you choose another.
- **A microphone of one's own (Windows and Linux):** the pause menu's Microphone line picks the
  device (left and right, or click either side): on Windows "Windows default" and then each
  recording device, on Linux the devices only (none chosen, or the chosen one unplugged, is the
  first). With a device chosen, what's said is recognised offline by Vosk (Apache-2.0), on the
  player's machine: nothing is sent anywhere. This is how Linux has voice commands.
  - **Listening:** the device keeps recording while voice commands are on (Windows shows the
    microphone in use), into a 10 s ring. Push-to-talk takes what was said from 0.3 s before
    the key went down to 0.3 s after it was let go, so the first word isn't clipped, and Vosk
    works on it on a worker thread (about 50 ms for an order).
  - **What it listens for:** the phrases of the offline keywords above, "give me ... credits"
    with the usual amounts, "then" before each order, and the bridge crew's stations, names and
    orders (see [the bridge crew](#the-bridge-crew)). It learns from them which words follow
    which, so "warp to Heaven then dock" is heard too. The words go through the same
    corrections as the other recognisers' (below).
  - **The limits:** the small model knows only its own words. About half the places' names
    (Gilgal, Mizpah, Sheol, Jovara, K'rzyn and others) and unusual wingman names aren't among
    them and come out as "[unk]": an order with one where a place goes ("warp to [unk]") isn't
    sent, and a notice says place names may need typing (or, on Windows, Windows default). It
    hears only orders: talk to the wingman needs typing, or Windows default's dictation. Short
    orders are the likeliest to be misheard (with Piper's voice, "Wingman, dock" was sometimes
    heard as "wingman stop").
  - **The size:** the library is in `Plugins/x86_64`: `libvosk.dll` (25 MB) with the MinGW
    runtime it was built with (`libstdc++-6.dll`, `libgcc_s_seh-1.dll`, `libwinpthread-1.dll`,
    26 MB), and `libvosk.so` (25 MB). The model, `vosk-model-small-en-us-0.15` (68 MB, a 40 MB
    download), goes in `vosk-model` beside the Windows and Linux players. It loads on a worker
    thread (in under a second) when a device first starts recording, not when the game starts. The web build has
    neither.
  - **Where they're kept:** Vosk 0.3.45's release binaries, and the model in
    `Tools/Voice/vosk-model`, outside the assets so the web build never takes it in. Both are in
    Git LFS. After a Windows or Linux build, `ThirdPartyNotices` copies the model beside the
    player, with Vosk's licences (`Tools/Voice/VOSK_LICENSE.txt`) as `THIRD_PARTY_VOSK.txt`. In
    the editor the model is read from `Tools/Voice/vosk-model`. Without the model (only Git
    LFS's pointers: `git lfs pull`) the build warns, and the Microphone line says the offline
    recogniser isn't there.
- **The web:** the browser's speech recognition, in Chrome, Edge or Safari, on an https page. It sends
  the audio to the browser's maker, and the browser asks for the microphone the first time.
  Firefox has none.
  - **The best guesses:** the browser's best five guesses come in, and the first that reads as an
    order (the crew's, or a wingman's) is taken.
  - **The microphone:** on Chrome and Edge 135 and later, the pause menu's Microphone line picks
    which one to listen with (left and right, or click either side). It shows their names once the
    browser has been allowed the microphone. Other browsers use their default one, and the line
    says so.
- **Mishearings put right.** What a recogniser hears wrong is put right before it's sent, and a
  notice says what was changed ("Heard "women" as Wingman: sent "Wingman, mine""). The bridge
  crew's stations' names are put right too ("health, dock" is `Helm, dock`: see [the bridge
  crew](#the-bridge-crew)).
  - **A misheard name:** a wingman's name heard as something that sounds like it ("women", "amen",
    "only man", "wing man", or "hey man") is put back. It goes by sound, so other names work too.
    An order's own word ("mine") is never taken for a name.
  - **A misheard order:**
    - Known mishearings of the orders' words are put right, but only when what was heard isn't
      an order already: "cellar" or "cell or" is "sell ore", "pack my target" is "attack my
      target", "duck" is "dock", "statues" is "status".
    - "morning" and "mind" are "mine" only with words after them ("morning at the Inner Belt"),
      so "Wingman, morning" stays talk.
    - Talk is never changed.
- **Off by default.** The pad has no free button for push-to-talk, so it's the keyboard or the
  mouse. `-voicetest` (`?voicetest`) feeds it phrases instead of a microphone and logs what it
  would send (and give the crew).

**The wingman's voice.** What an AI wingman says on the comms channel is also spoken over the
radio in your game, one line after another (a line waiting more than 12 s is dropped). Turn it
off with Wingman voice in the pause menu. The clean text is spoken, not the jammed text shown.
- **One queue for every voice** (`SpeechQueue`): the wingman's and the bridge officers' lines
  wait their turn together, so no two voices talk over each other. Urgent lines (a missile
  inbound, the shields down) go to the front. Who speaks with which voice is in
  `Resources/Data/speakers.json`, which the game and the recording tool both read.
- **The bridge officers' voices:** each officer has a woman's voice of her own, and her own
  pitch and pace, over a light intercom sound (a soft chime, a wider band than the radio's)
  rather than the radio, since she's on the bridge. Turn them off with Bridge crew voice in
  the pause menu (kept, like Wingman voice); their replies still show, on their cards or as text.

  | Officer | Live voice (Flite) | Pitch, pace | Stock voice (Piper) |
  |---|---|---|---|
  | Reyes (helm) | `cmu_us_slt` | 1.0, 0.95 | `en_GB-cori-high` (public domain) |
  | Haddad (tactical) | `cmu_us_axb` | 0.9, 1.1 | `en_US-ljspeech-high` (public domain) |
  | Zhao (flight) | `cmu_us_ljm` | 1.06, 1.12 | `en_US-kristin-medium` (public domain) |
  | Volkova (ops) | `cmu_us_eey` | 0.95, 0.97 | `en_GB-alba-medium` (CC BY 4.0) |
  | Kahale (comms) | `cmu_us_slp` | 1.03, 0.95 | `en_US-kathleen-medium` (CC0, from a CC BY 4.0 base) |

- **Stock phrases:** every line it always says the same way (its personality's lines, its fixed
  replies in `Resources/Data/wingman_replies.json`, and those naming a planet, moon or asteroid
  field; not stations, landmarks or wrecks, which the live voice says)
  was recorded ahead of time by `Tools/Voice/render_stock.py`. That's 171 small Ogg clips
  (2.4 MB) in `Resources/WingmanVoice`, with the radio's sound in them, since the web player has
  no audio filters. The voice is Piper's `en_US-norman-medium`, which is public domain. Run the
  tool again (`--piper <piper.exe> --voice <onnx> --only wingman`) after changing those lines;
  `--check` tells you whether every line has its clip.
  - **The officers' stock lines** are their fixed replies (`Resources/Data/bridge_replies.json`,
    under each station's name), recorded the same way, each in her own Piper voice, into
    `Resources/BridgeVoice/<officer>` with the intercom's sound (which lines, and how many: under
    [the bridge crew](#the-bridge-crew)).
  - **Only Piper voices free to ship are used:** public domain, or CC BY with the credit in
    `Tools/Voice/THIRD_PARTY_PIPER.txt` (which goes beside the players). Each one's model card
    is kept in `Tools/Voice`. Voices that aren't free to ship (such as `en_US-lessac`, whose
    licence is non-commercial) are never used.
  - **Two of them need Piper 1.5 or later** (`en_GB-alba-medium` and `en_US-kathleen-medium`
    were made with merged vowels), which comes as a Python package: give the tool a Python
    with `piper-tts` installed as `--piper-python`, and a folder of the `.onnx` voices as
    `--voices`. `--sample <folder>` records a line from each speaker, to listen to.
- **The live voice:** any other line (numbers, people's names, an LLM's own words) is spoken as
  it comes in.
  - **On Windows and Linux** it uses CMU Flite (BSD-style licence), built as a native library
    (`Plugins/x86_64`, built by `Tools/Voice/flite`; Flite's licence is beside it) with two
    voices in it: the wingman's `cmu_us_kal16` and the female `cmu_us_slt`. The other officers'
    voices (four female CMU ARCTIC voices, 26 MB) are loaded from `.flitevox` files: from
    `Tools/Voice/flite/voices` (Git LFS) in the editor, and from `flite-voices` beside the
    players, put there by the build as Vosk's model is. Without them each officer speaks with
    `slt`, at her own pitch and pace. It runs on a worker thread and takes about 2 ms for one of
    the wingman's lines and 40–70 ms for an officer's, with the radio's or the intercom's sound
    put on in C#.
    - **The size:** the library is 7.5 MB on Windows and 8.6 MB on Linux (it was 4.7 MB with
      kal16 alone). With the voices, the officers add 29.4 MB to a Windows player and 30.5 MB
      to a Linux one (28.1 and 29.1 MiB).
    - **After pulling a new library, restart Unity:** the editor keeps the old one loaded, and
      the game won't call a library that isn't the one it was written for (it asks
      `bctts_version` first, and stays quiet instead).
  - **On the web** it is the browser's own voice (`speechSynthesis`), which adds nothing to the
    download, so it has no radio sound. The game picks the voice by name (`WebVoices`): a man's
    for the wingman, and a woman's for each officer (Aria, Jenny, Zira, Samantha, Karen, Moira,
    Tessa, Fiona, "Google UK English Female" and the like), a different one each where the
    browser has enough. Where it hasn't, they share, each at her own pitch and rate.
  - A line is always spoken whole by one voice, stock or live. Help and the greeting, which
    are lists of orders to read, aren't spoken, and nothing is said while you hold push-to-talk.
  - Flite's licence, with the CMU ARCTIC voices', goes beside the Windows and Linux players as
    `THIRD_PARTY_FLITE.txt`.

A message to it that isn't an order (`Wingman, how's it going?`) is talk. Its **chat mode**
decides who answers talk:

- `llm` (the default): whoever is listening on the channel through its API (see **Talking to the
  wingman** below). When nothing has listened for 90 s, its built-in personality answers.
- `personality`: the built-in personality, always. The LLM is off.
- `paused`: nobody. It says it is standing by, at most once every 30 s.

Orders work in every mode. Switch it with `chat on|off|pause|resume` on the comms, `-chatmode` on
the command line, or the API. It keeps the mode between runs.

**The built-in personality** (`WingmanPersonality`, its lines in
`Resources/Data/wingman_dialogue.json`) makes small talk in the wingman's voice. It knows about
20 topics by their keywords, such as the ship, the hold, the last battle, where it is, the Vrask,
the corsairs, home and the captain, and it tells jokes. Its answers use its live hull, shield,
hold, credits, the place nearest it, the hostiles on its scope and who it is following. Some
answers ask a question with numbered choices (`Long version or short? (1) long (2) short`). The
next line, a number or a word, picks the branch, up to three deep, and what was talked about
changes later answers. Each player's conversation is forgotten after 2 minutes of quiet.

**An AI at the controls.** The bot game answers a small HTTP API on this machine only
(`127.0.0.1`, port `-botport`, 7781 by default):

- `GET /status`: its ship, its order and what it is doing, what is near it, and the players.
- `GET /messages?after=N[&wait=S][&listener=1]`: the comms channel after message N, marked by who each
  message was to. With `wait`, if nothing new has been said, the answer waits up to S seconds (60
  at most) for the next message. `listener=1` tells the bot a listener is answering talk.
- `GET /cargo`: what is in the hold, item by item, how full it is, and the credits.
- `GET /destinations`: the places to warp to, nearest first.
- `POST /say {"text"}`: sends a message on the channel.
- `POST /order {"order","target"}`: gives an order (`give` takes the target `<N|all|half>[ to <name>]`,
  and `giveore`, ore to a player, `<N|all|half> <ore|mineral>[ to <name>]`;
  `defend` and `assist`, attacking what a player has locked, take a player's name, or none for the
  last player to speak; `rename` takes the new name, and the API may always rename it: the server's
  answer is said on the comms, in the new name; `mine` takes the rocks and the field as they'd be
  said, `platinum`, `gold at Inner Belt`, `the most valuable ore`, or a field's name alone).
  While it mines, `/status`'s order has `ore` (the mineral's name, `most valuable`, or empty for
  the nearest rocks), `ore_missing` (none of that mineral in range), and the rock it's at
  (`rock`, `rock_mix`, `rock_t`). Every order has `line`, what the HUD shows it doing.
- `GET /chatmode`: the chat mode, and `listener_seen_s`, the seconds since a listener last read
  the channel. `POST /chatmode {"mode"}` switches it (`llm`, `personality`, `paused`, or `on`,
  `off`, `pause`, `resume`). `/status` and `/messages` say the mode too, as `chat_mode`.
- `POST /quit`: closes the game.

`Tools/CoopAI/coop_ai_mcp.py` turns that API into an MCP server over stdio. It needs no
packages. Its tools are `status`, `read_messages`, `wait_messages` (waits for the next message),
`cargo`, `give_credits`, `give_ore`, `say`, `order`, `destinations`, `get_chat_mode`, `set_chat_mode`,
`launch_bot` (starts the bot game headless and connects it) and `stop_bot`. Claude or any MCP client can then fly the wingman and talk to
the players:

```
claude mcp add coop-ai -- python "<repo>/Tools/CoopAI/coop_ai_mcp.py"
```

The environment variables `COOP_BOT_API` and `COOP_GAME_EXE` point it at another port or
build. See `Tools/CoopAI/README.md`.

**Talking to the wingman.** Players can chat with the wingman, and Claude answers in its voice
through Claude Code:

1. The bot game's API listens on the server's `127.0.0.1` only. Tunnel it to this machine:
   `ssh -N -L 7781:127.0.0.1:7781 root@<server>` (leave it running).
2. Add the MCP server, which then reaches the bot through the tunnel:
   `claude mcp add coop-ai -- python "<repo>/Tools/CoopAI/coop_ai_mcp.py"`.
3. In a Claude Code session, run `python Tools/CoopAI/listen.py` as a background monitor. It
   prints a line for each message addressed to the wingman (`--all` for every player's message), and
   each line wakes the session. Claude reads it, checks `status` or `cargo` if the answer needs
   facts, and answers with `say`. It can also act on what it's asked with `order` or
   `give_credits`. Orders the bot carried out itself are marked `handled` on the channel, and
   `listen.py` doesn't print them, so they aren't given a second time. While a listener is
   reading the channel and the chat mode is `llm`, the bot
   leaves talk to it. In the other modes `listen.py` keeps listening, but prints only the change
   of mode.
4. `Tools/CoopAI/WINGMAN.md` is the voice brief: short radio lines, facts only from its
   instruments, quiet in a fight.

This works only while the session is open. A reply takes a few seconds, and every message costs
tokens.

**Tests.**
- `Tools/Tests/test_coop_ai_mcp.py` (in the tools stage) tests the MCP server without the game:
  its JSON-RPC, and its tools against a stand-in for the API.
- `Tools/Tests/test_chat_dataset.py` (in the tools stage) tests the chat log's database tool:
  conversations split by room, an empty room and a quiet spell; answers paired with what they
  answer; and names made anonymous. The server's `ChatLogTests` test the log itself.
- The test runner's `aibot` stage starts a server and the bot game headless. A test player
  (`Tools/CoopAI/aibot_test.py`) then checks:
  - that the bot greets it and follows it;
  - its orders by name, the API, and the MCP server against the live bot;
  - its chat mode: switched on the comms and through the API, its built-in personality answering
    talk (a branch picked by number), and paused talk answered with "standing by" while orders
    still work;
  - that told to mine it mines a field, and told to sell it docks at a market, sells the ore
    and goes back to mining;
  - that told to mine platinum it says so in its answer, its status and its line, then goes for
    a rock with platinum in it (or says there's none in the rocks there and mines the most
    valuable), and that the API's `mine` takes `the most valuable ore`;
  - that it reports its cargo, and that `give` moves its credits to the test player (with the
    receipt) and refuses more than it has;
  - ore both ways, the test player's ship beside the bot's: cargo it sends is loaded and
    receipted, more than the hold takes is loaded as far as it fits (the receipt says how much),
    cargo sent more than 6 s ago is refused; `give me 100 t of iron` sends it and a partial
    receipt puts the rest back aboard, `give me your ore` hands it all over, and `take my ore`
    is left to the player's game, which sends the ore with it;
  - that `salvage`, after the fight `attack my target` starts (waited for up to 90 s), strips
    a wreck if there is one near (its answer, `/status` and its line say so) or says there's
    nothing to salvage; that `give me the parts` is answered; and that the API's `salvage`
    refuses a wreck that isn't there;
  - that `your name is <name>` renames it (the roster and its answer have the new name), that it
    then takes orders by the new name and not the old, that a name another player has is refused,
    and that it takes its first name back (so the name it keeps for its next start is the one it
    was launched with);
  - that it quits when told.

### Testing co-op

The protocol's version and message names are in one file,
`Assets/Carrier/Scripts/Net/CoopWire.cs`. The game builds it, the server builds the same file
(in `Server/CoopServer.Core`), and the test bots read the version from it. `Server/protocol` holds
a sample of each message the server sends. The server's tests check that it sends nothing that
isn't in the samples, and the game's tests check that it reads every field in them. A field added
on one side but not the other fails a test. Adding fields or messages keeps the protocol version; renaming one never happens,
because released games and servers must keep understanding each other.

Protocol 2 came with the real-size system: a position (a ship, an enemy, a shot, a hit) is sent
from the reach it is in (`rf`: a planet's, moon's, station's or field's, which go round at
several km/s millions of kilometres out, each game drawing them where its own clock has them),
or from the star in open space, in doubles. Games and servers of protocol 1 can't play with it,
so servers need rebuilding (above).

- The Python bots and test players join with the API key in `COOP_KEY` (an environment
  variable). The test suite makes a key for each one with the server's `--new-key`, so every
  co-op stage goes through the key check.
- `Tools/CoopTest/server_test.py <host> <port> [--key <key>] [--allowtest <settings file>]
  [--keytest <server program> <keys file>]` tests a running server:
  - as many players as the server takes (seven by default; it needs to take at least four)
    get in, and one more is turned away;
  - messages reach the right players, and the server's own messages can't be forged;
  - the host hands over when it leaves, and the clock and rooms work;
  - a game speaking another protocol is refused, and the status page answers;
  - with `--allowtest`, addresses off the allow-list are refused, and a saved change lets
    them in;
  - with `--keytest`, a player with no key or an unknown one is turned away; a key made with
    `--new-key` while the server runs gets in at once, and once revoked doesn't; and the keys
    file keeps no key itself.
- `StarSystem.exe -systemtest <dir> -cooptest -connect <address>:<port> -apikey <key>` plays co-op against
  `Tools/CoopTest/bot.py`, a scripted second player. Start the bot first, so it hosts.
  - First the game is a guest. It checks that the bot's ship shows where it is, that an enemy
    goes where the bot puts it, and that the bot's hits and shots arrive. It also checks that
    its own hits on the enemy reach the bot.
  - Then the bot leaves and the game takes the enemies over. The bot comes back as a guest,
    receives the enemies, and its hits land on the real ones.
  - At Corsair Haven the station's guns go for the bot's ship, and the hits reach it.
  - With the bot in the level, it checks that the enemies are scaled for two players: their
    hull is tougher, and an enemy's shot fires at the stronger damage.
  - The ORDERS list opens with F1 (the game not stopped, in co-op), scrolls and closes, and "?"
    and Esc do the same (in the browser too, with `Tools/WebTest/cooptest.sh`).
  - Then it leaves, checking the game carries on alone and the enemies are back to normal.
  - Last (not on the web), it connects again and moves to the Nine Hells the way the pause
    menu's Star system does, checking that it arrives with the same frigate and captain, still
    connected, and that the server has it in the Nine Hells' room. The test suite's coop stage
    also looks for "Tester is in 'NineHells'" in the server's log.
  - `-coopquick` skips the Corsair Haven part. On the web, use
    `?systemtest&cooptest&server=<address>:<port>&connect`.
- `Tools/WebTest/cooptest.sh [build dir]` runs the quick version against the web build in
  headless Chrome, with its own server and bot. It renders in software (WebGL 2), so the GPU
  isn't used; the web version connects the same way under WebGPU.
- These tools need Python's `websockets` package.

### The battle simulator

`StarSystem.exe -batchmode -nographics -battlesim <dir>` fights fleets of the five frigate classes, as built
(default fittings, full crews), against each hostile encounter in space: the raiders, the pirate cruiser,
the corsair patrol, the dreadnought group, the Vrask raiders, Corsair Haven, the Cinder Orbital Battery,
the Vrask siege group and the two strike satellites. Every fleet of 1 to 6 ships drawn from the five
classes (461 of them) meets every encounter twice, with the bow beam (the main gun) and without: 9,220
battles. Each is fought where the encounter waits, the fleet coming in line abreast from 9 km; the
encounter is then put back as it was. The frigates fly as a player would: their guns on one enemy, the
nearest they can see, broadside on for the turrets, bow on to charge and fire the beam in its reach. It
runs as fast as the machine can (a fixed 1/30 s of game time a frame), about 5 s a battle. A line a
battle goes to `<dir>/battles.csv` as it ends (outcome, time, enemies destroyed, frigates lost and
captured, hull and shield left, hits taken), so a run can be stopped and started again: `-simfrom N
-simcount M` runs a batch, skipping cases already in the file; `-simlimit S` caps a battle (600 s);
`-simlist` writes the cases and quits. `docs/frigates-performance.md` is the report on a full run.

`-simduo` runs pairs of frigates instead. Every pair of two different classes, with their main
guns, fights one band (`-simenc`, the Sheol picket by default; run it with `-system ninehells`).
The band can be remade to a mix with `-simmix 2,3,2,3` (a Vrask band's Maws, Snares, Fangs and
Skinks; a Greys band's Scouts, Shrouds, Lances and Reapers; an Imperial band's Assault, Patrol,
Raider and Recon frigates). The Greys and the Empire's bands fight it too (`-simenc "Greys cell"`,
`"Imperial battle group"`, ...). The frigates fight by what their sensors show: a cloaked or
jammed-out ship isn't there to shoot until it is seen. Each pair fights flown both ways, by the
simulator's own pilot and as a section, `-simreps` times each (2 by default; `-simpairs
"Talon+Vanguard"` runs only the pairs named). Results go to `<dir>/duo.csv`, with the tactic and
the mix added. `docs/frigates-section.md` is the report on a run; `docs/frigates-performance.md`
has the runs against the Greys and the Empire.

## Tests

`python Tools/Tests/run_tests.py` runs all of them, one after another, and exits 1 if anything
fails. Add `--build` to build the games first, or `--quick` for the quicker half (about 15
minutes; the whole run takes about an hour). The results go to `../Builds/test_run`. The run
needs:

- the .NET 8 SDK;
- Unity 6000.6, with the editor closed;
- Python 3.8 or later, with the `websockets` package;
- Chrome and Git Bash, for the web stage.

The games run one at a time, in a 1280x720 window.

- **Unit tests.**
  - The game (`Assets/Carrier/Tests/EditMode`): the co-op enemy scaling, the co-op messages
    and the server address, minerals and the cargo hold, Kepler orbits and the Lagrange points,
    comet tails, noise, the captain's portraits and lines, the data files, the frigates
    (every one with its modelled turrets, a CIWS mount or more and one main gun), and the AI
    wingman's chat mode and built-in personality (topics, branches, the timeout, facts in its
    lines, no line twice running, and its dialogue file), and the voice commands (what's heard
    as the order sent; Vosk's grammar, and the recorded orders in `Tools/Voice/testdata` heard
    as those orders, the wingman's and the bridge crew's, skipped without the model or the
    library).
  - The server (`Server/CoopServer.Tests`): the allow-list, and reading and reloading the
    settings.
  - The run's own regression checker (`Tools/Tests/test_regression.py`).
- **Integration tests.**
  - The game's Play mode tests (`Assets/Carrier/Tests/PlayMode`):
    - hull and shield together: damage, death and respawn;
    - co-op scaling and the host's control of the hull;
    - shots flying through the physics world to land on a shield or a hull, missing, sparing
      their own ship and the enemies' own side.
  - The server's hub, driven over real WebSocket connections: joining, the seven-player
    limit, rooms and hosts, passing messages on and what it refuses.
  - The server program end to end (`Tools/CoopTest/server_test.py`).
  - The games' own self-tests (see Command-line modes): the HUD and captain, co-op against
    the scripted bot, the web build's co-op, and the full, landing, orbit and station tests.
- **Regression tests.** Each report is compared with its baseline in `Tools/Tests/baselines`:
  - **Self-test reports:** every check must pass, and no check or verdict in the baseline may
    disappear.
  - **Autotest reports (the deprecated Carrier Demo and Asteroid Ambush):** these have no verdict of their
    own. Every line must keep its shape (with the numbers masked, since combat varies), and a
    set of facts must hold, for example:
    - no shot misses its aim or hits the frigate;
    - the frigate comes back whole after it is destroyed;
    - the main gun fires after its 10 s charge;
    - every sound is there.
  - **Unit tests:** their number may not drop.

  After a deliberate change, `--bless` saves the run's reports as the new baselines. It lists
  how they differ from the old ones first.

`--only` and `--skip` pick the stages:

| Stage | What it runs |
|---|---|
| `tools` | the regression checker's tests |
| `server` | the server's tests |
| `unity` | the game's Edit mode and Play mode tests |
| `build` | the builds (with `--build`) |
| `serverproc` | the server program, end to end |
| `autotest` | the deprecated Carrier Demo and Asteroid Ambush autotests: run only when named (`--only autotest --build`) |
| `hud`, `modes`, `bridge`, `nav`, `services`, `fleet`, `ships`, `water`, `industry`, `crew`, `strike`, `vrask`, `sensors`, `greys`, `empire`, `coop`, `system`, `land`, `orbit`, `station` | the Star System self-tests |
| `web` | the web build's co-op test |

`--quick` runs `tools`, `server`, `unity`, `serverproc`, `autotest`, `hud` and `coop`.

Each part can also be run alone:

- `dotnet test Server/CoopServer.Tests` runs the server's tests.
- Unity runs the game's tests in its Test Runner window (Window > General > Test Runner), or
  in batch mode:

  ```
  Unity.exe -batchmode -nographics -projectPath . -runTests -testPlatform EditMode -testResults results.xml
  ```

## Command-line modes

- `-frigate <id>` (or `?frigate=<id>` on the web), with any game: fly that frigate (Sentinel,
  Lancer, Warden, Talon or Vanguard) without the start menu. A destroyer or a cruiser is flown
  only if the save has it built and in command; otherwise the game starts in the Sentinel. The
  self-tests fly the Sentinel unless told otherwise, and may be given any ship.
- `-paint <scheme>` (or `?paint=<scheme>` on the web), with any game: paint the player's ship.
  The scheme is a paint code (see [Painting your ship](#painting-your-ship)), a preset's name or
  the start of it (`-paint tiger`, `-paint hex-armour`), a preset's number (0 to 9), or `none`
  for the factory finish. It wins over the saved paint until a scheme is chosen in the game.
  The self-tests, reels and AI players are unpainted without it. `-shiptest` paints the ship in
  Tiger stripes with the lettering TEST-01, checks the painted material and takes a picture
  (`ship_paint_<id>.png`), then takes the paint off again.
- `-industrysave <file>`: save the game there instead of the player's data folder. Automated
  runs (tests, reels) save only where they are told to, so they never touch the player's save.
  `-newgame` plays without the save: it neither reads it nor writes over it.
- `CarrierDemo.exe -autotest <dir>` (deprecated game): runs the scripted self-test and writes a report and screenshots
  to `<dir>`. The test covers:
  - handling, attitude and elevators;
  - gun arcs, plus checks that no shot misses its aim or hits the ship's own hull;
  - CIWS targeting;
  - main gun timing and damage;
  - shield hits from every weapon type;
  - enemy breakup;
  - frigate destruction and respawn;
  - every gamepad control, using a virtual pad.
- `StarSystem.exe -systemtest <dir>`: runs the Star System self-test and writes a report and
  screenshots to `<dir>`. The test covers:
  - the system map with a virtual keyboard, mouse and gamepad;
  - warps of different lengths, and that the drive refuses to warp in combat;
  - the pause menu and restart;
  - landing at Thalassa and setting down on the pad;
  - flying on across the planet (areas built ahead and thrown away behind), all the way round it
    east and over both poles, checking the ground comes back the same, then taking off;
  - mining an asteroid, a comet and a vein on a planet (see `-minetest` below);
  - a capital ship battle, checking that both sides land hits;
  - close-ups of the sky alone (`sky_testing_band`, `_along` and `_deep`: toward the galaxy's
    band, along it and away from it), with the game's bloom, to compare by eye.

  Add `-skytest` (or `?skytest` on the web) to take only the sky's close-ups, in whichever
  system is open (with `-system ninehells`, `sky_ninehells_*`; the `-ninehellstest` run takes
  those too).

  Add `-shiptest -frigate <id>` (`?shiptest&frigate=<id>` on the web) to test only the frigate:
  that the level put it in and pointed everything at it, that it has its turrets, a CIWS mount
  or more and one main gun, that its guns fire on a target ahead, to each side, above and astern
  (never off target or through the hull), that its main gun hits, and the start menu; with
  pictures of the ship and the menu.

  Add `-watertest` (or `?watertest` on the web) to test only the sea, at Pelagia: rolling and
  levelling off, splashing down (with spray and foam), sailing (with a wake), diving (the water
  churning), the underwater view and speed, the surface hiding the ship, surfacing, lifting off
  the water and launching from under it, the sea bases and submarines, their torpedoes (no
  flame, bubbles) and the ship's guns hitting a base under the water, and the gunboats: on the
  surface, cruising, going for the ship afloat and firing at it, and remembered when sunk.

  Add `-crewtest` (or `?crewtest` on the web) to test only the crew and the settlements: that
  the pause menu offers no other frigate, that hull damage costs crew and more than 10% lost
  slows the frigate (top speed, turning, shield, guns) while repairs don't bring them back, that
  every installation has its crew but the automated ones and a hostile base's guns slow as it
  loses them, and at each of the ten settlements: arriving, docking or landing on its pad, and
  recruiting ten crew for credits, with pictures of each.

  Add `-streamtest` (or `?streamtest` on the web) to test only the streaming and the world's
  memory: that the heavy places start unloaded, that the Lantern Arcology's looks are loaded on
  arriving and let go (and the texture memory with them) after warping far away, that a ground
  unit destroyed on Cinder is still gone on landing again, that the save holds the world, and
  that once its rebuild time has passed, with nobody there, landing again finds it rebuilt.

  Add `-industrytest` (or `?industrytest` on the web) to test only the industry, with the jobs
  sped up: ore stored and refined at the Belt Smelter (docked on its pad), the steel and
  aluminium carried to the Kestrel Deep Yard, a cargo pod built there and fitted (the hold
  grows) and taken off, the gas works refining only, landing on the pads of Ochre Foundry and
  Mnemos Works (their refinery and factory beside the pad), and the save written and read back.

  Add `-landtest` (or `?landtest` on the web) to test only the landings, with screenshots, on
  every kind of world. On the hostile ones it also checks that the ground forces are there,
  that a battery fires on the frigate, and that near the north pole (where an area can be built
  on both sides of the pole) each area's forces appear only once.
  Add `-minetest` (or `?minetest` on the web) to test only the mining. It warps to the Inner
  Belt in mining mode and scans. It chooses the nearest rock in the mining menu and lets the
  ship fly itself there (C), checks the laser cuts the rock chosen, and mines until the hold is
  full, moving from rock to rock. Then it jettisons the cheapest ore, opens the cargo list, and
  ejects the biggest load from the menu. Next it warps to Comet
  Iskra, checks the tails point away from the star and mines ice. Last, it lands on Ochre and
  mines a vein in the ground.
  Add `-hudtest` (or `?hudtest` on the web) to test the ship's console and the captain:
  - the console sits in the bottom-left corner, and all five captains have all 26 pictures;
  - an expression grows through its steps;
  - there are at least 250 lines, at least 5 for every event, and she speaks about what happens
    during the test, each line in its turn;
  - the captain reacts as she should to:
    - hits on the shield and hull;
    - the bow gun charging and firing, and a scan;
    - a warp, docking and a landing;
    - a fight at Corsair Haven, with contact, hits, firing back and a kill;
    - the ship lost and respawned;
  - she talks with each message and blinks;
  - the captain can't be changed in the pause menu (neither by clicking her portrait nor by
    key), and a click on the HUD size row's < side makes the HUD smaller, on its > side bigger;
  - the ORDERS list opens with F1 (the game stopped), Page Down and End scroll it, F1 closes it;
    "?" opens it and Esc closes it without the pause menu coming up; and the pause menu's Orders
    opens it, Esc going back to the menu.

  The test pictures each captain, then puts the player's own choice back.
  Add `-orbittest` (or `?orbittest` on the web) to test the orbits. It runs a week of them in
  a minute and a quarter and checks every motion, in the system's doubles, against Kepler's laws:
  - the Highport stays geostationary;
  - Thalassa's L1 stays on the line from the star, kept there by station-keeping burns;
  - Jovara's L4 and L5 stay 60° from it, with the Trojans librating;
  - the comet follows its ellipse;
  - the frigate and the posted enemies stay with their places;
  - the map changes, and every launcher launches.

  Then it warps to fast-moving Cinder and to each launcher for pictures, and restarts.
  Add `-striketest` (or `?striketest` on the web) to test the strikes from orbit: the mass driver
  striking Pyrois Domes on its own time with nobody near, the ion satellite watched burning into
  Port Ochre, the frigate's rod on Cinder Fortress (Y) destroying its ground forces, landing there
  to find them gone and the crater in the ground, the rubble at Port Ochre, the ion satellite
  destroyed and striking no more, and the save holding the craters and the satellites' clocks.
  Add `-vrasktest` (or `?vrasktest` on the web) to test the Vrask: their raiders round Comet
  Mirren, all four of their ships there, hostile, armoured, shielded and each with its own
  weapons, the Maw the slowest; the frigate warps there and closes in until they spring; the
  warp drive locked while they fight; each of the four firing on the frigate, ion bolts among
  the hits; the Snares' capture (their ion fire knocking out the
  frigate's shield generator and engines, a tractor lock pulling it in, the warp drive refused
  while held, the beam letting go when its Snare is destroyed); boarding (the Snares' pods at the
  frigate they held, the CIWS shooting pods down, none getting aboard through the shield, a pod
  breaching with the shield down and a full crew repelling its breachers, a crew near its
  survivors overrun and the frigate captured, its cargo seized and its credits kept, the
  prisoners counted, the frigate back at its respawn point; the Fang coming in, launching its
  pods, clamping onto the hull and holding the frigate, then casting off); the Maw's artillery
  (holding its fire with no other Vrask ship near the frigate, then opening fire from beyond
  8 km once a Skink is near it, a nullifier at its shield, the shell landing on it and its blast
  hurting a hulk 300 m off too) and its nuclear missiles (one breaking the whole frigate's shield
  without destroying it, the silos holding two); the Vrask siege over Port Ochre (on station over
  a city on a world with air, its raids on the game's clock and saved, a scripted nuclear strike
  ruining every building in the city for longer than a kinetic strike and killing its people);
  the fleet engagement (the whole group against the frigate, whose crew is too big to be taken:
  the Skinks on picket making contact, the Maw's artillery first while the Snares and the Fang
  hold back, a Skink shooting down a missile the frigate fires at the Maw, the Snares disabling
  the frigate and a tractor holding it, then the Fang boarding; the Maw and both Snares
  destroyed and the rest withdrawing into hiding); each destroyed; and all of them back with the
  spawns, no longer holding off.
  Add `-sensortest` (or `?sensortest` on the web) to test the sensors: a drone next to the
  frigate made hard to see (a twentieth of a ship's signature) is off the screen, the target
  list and the console's count 4 km out, and locks no warp; at 1.2 km it is an unknown contact,
  at 500 m it is named; firing gives it away at 4 km, and it fades again once quiet; without
  a signature it is seen as any ship. Then a cloak: unseen just beyond what the frigate's ECCM
  sees (a Sentinel's: 5.1 km), seen inside it, the cloak dropping when it fires and coming back
  once it is quiet; a targeting laser on the frigate, the HUD naming the painter and its bearing;
  and a warp inhibitor's field refusing the warp. Last a jammer: the frigate jammed (after its
  ECCM), a contact 25 km off lost from its sensors, ghost contacts on them seen through up close,
  and its missile into the jammer's 1.5 km scrambled. Then an EMP burst: charging with the
  frigate in reach (the HUD's warning), its pulse knocking a component out for a time cut by the
  frigate's ECCM (the HUD counting it down), and the component back after. Last a drone bay: it
  launches drones at the frigate 6 km off, the frigate's CIWS goes for them, and called home
  they are stock again.
  Add `-greystest` (or `?greystest` on the web) to test the Greys: their cell in the Outer Drift,
  each of its four ships with its gear (quiet on the sensors, no armour; the Scout's cloak, laser
  and drone bay, the Shroud's jammer and EMP, the Lance's salvo, the Reaper's tractor emitters);
  the Scout, cloaked, unseen from where the frigate warps in; sprung, the Scout painting the
  frigate, the Shroud jamming it and an EMP knocking a component out, the Lances going for it from
  a flank, the Scout calling in the watcher from the Trojans (it drops out of warp by the frigate),
  and with its engines out the Reaper locking its tractor on, the warp refused; the Reaper abducting
  crew (the Greys' prisoners) and a sample, and the band vanishing, the Reaper towing the frigate off.
  Add `-empiretest` (or `?empiretest` on the web) to test the Empire: their task force holding
  Brontes, each of its four ships with its gear (the Assault frigate's ablative armour and plates,
  CIWS, missiles and drone bay; the Patrol frigate's CIWS, marines and warp inhibitor; the
  Raider's guns as point defence; the Recon's targeting laser and inhibitor); sprung, the Recon
  painting the frigate, the drones out, a Raider on the lightest target, the CIWS shooting a missile
  down, a Patrol frigate restocking drones, the warp inhibited, the marines' pods at the frigate
  with its engines out, and under half the band left, falling back in order.
  Add `-modestest` (or `?modestest` on the web) to test the modes of play: a game starts in
  combat mode; 1 to 5 change mode, each with its keys in the controls box; a mode's keys work
  in it and not in another (V scans in mining mode, not in combat); services away from a site
  says to dock or land; the combat menu opens over a game that goes on, lists the targets in
  range and targets the one chosen; lining up (C) turns the ship until its guns bear, and
  steering takes the helm back; a hostile destroyed leaves a wreck, listed in the menu, chosen
  there, and Z strips it into the hold.
  Add `-bridgetest` (or `?bridgetest` on the web) to test the bridge crew, by orders typed as on
  the comms line (Enter opens it in single player for them): `Helm, warp to Lantern Arcology,
  then dock` (the warp, "arrived" once out of it, the docking), `Helm, undock`, a warp to the
  Inner Belt; there `Ops, mineral scan` and `Ops, mine` (the crew's pilot flies to a rock and the
  laser cuts it), stopped by `Bridge, belay that`; `Tactical, target the nearest` on a practice
  raider, `Helm, fire missiles` (tactical takes it: a salvo, or why not on a ship with none) and
  `Tactical, attack` (the pilot at it, the guns firing), until steering takes the helm back
  ("You have the helm."); `Flight, launch fighters` and `recall the wing` (on a ship with no
  hangar, Zhao says so); and `Comms, tell the wingman to mine`, with no one to pass it to. Every
  answer must be on the right officer's card, with her name, said in her voice (a stock clip or
  the live voice), and not a notice as well; once more with the officers as text only, a notice
  instead. Then a practice raider is locked for `attack my target` (typed, and spoken through
  the voice input's routing) and `salvage my target` (alive: "isn't a wreck yet"; destroyed: its
  wreck), first in single player and then, given `-bridgecoop <address:port>` (as the `bridge`
  stage does, with a co-op server and `bot.py` waiting in the Nine Hells), joined to the server
  with the AI wingman in another system: each answer and who gave it is logged, and the crew
  must take them. Pictures of the cards are taken as `bridge_*.png`. It takes about seven
  minutes.
  Add `-fleettest` (or `?fleettest` on the web) to test the fleet: a Halberd and a Rapier berthed
  at the Kestrel Deep Yard; there the Halberd joins the fleet crewed and the Rapier is towed (the
  leader at half speed, its warps twice as long); the fleet mode's menu lists them; the Halberd
  follows on a run, and attacks the leader's target (V, combat mode); the fleet warps with the
  leader to Thalassa; the Halberd destroyed is lost; the Rapier left at the yard is berthed
  there, and the leader's speed and warps are back to normal.
  Add `-servicestest` (or `?servicestest` on the web) to test the services mode: docking at the
  Highport puts the game in services mode; its SELL page lists what's aboard and its BUY page
  what's for sale, each on its own; the ore sells at its worth, a part is bought at the markup
  and sold back; ten crew are dropped off and recruited back; undocking goes back to the mode
  before; and the Belt Smelter's SELL page buys minerals and nothing else, with no BUY page.
  Add `-navtest` (or `?navtest` on the web) to test the navigation mode: which places are
  places and which are points of interest at them; the map stepping through places only; the
  local map at Thalassa (its moons and points of interest, the high orbit off the disc, Esc back
  to the system map), a warp from it to Selene's high orbit, and FLY TO from there to a point of
  interest at Selene, the trip still going after the map (opened from combat mode) has closed,
  with WARP offered beside FLY TO; the local map zoomed in to about 200 km across about the
  pointer, and Home fitting it again; a warp to each point on it dropping out clear of the planet
  and moons; a
  waypoint off Selene, a plain transform, warped to and dropped out within 1.5 km of; at
  Thalassa, the menu listing its points of interest; auto-travel to the Highport to dock, flown
  with no warp; auto-travel to the launch loop to land, flown and then taken down by the
  auto-lander; a course set (C) marked but not flown; and X stopping a trip.
  Add `-approachtest` (or `?approachtest` on the web) to test the real-size system and flying
  down to it: the planets' sizes and distances, the world drawn round the frigate after a warp
  of millions of kilometres, the far bodies drawn nearer, Ochre's ground seen from orbit, the
  auto-lander from orbit down through the air onto Port Ochre's pad, the climb back to orbit,
  and a descent by hand onto airless Selene and back up.
  Add `-stationtest` (or `?stationtest` on the web) to test only the stations, bases and
  installations. It warps to each one. It docks at every berth, checking the repair, the sale
  and that the warp drive and landing are locked while docked. It flies in on Corsair Haven and
  the orbital battery until their guns open up, fights, destroys a gun and a platform, and
  leaves until they stand down. It lands at both surface bases, checking their buildings and
  ground forces; at Cinder Fortress, that its LAVs drive and a mobile launcher stops, raises
  its launcher and fires. It checks the garbage is collected on every landing, take-off and restart.
- `CarrierDemo.exe -reel <dir>` (or `AsteroidAmbush.exe` / `StarSystem.exe`): records a demo reel
  (60 s, 76 s for the ambush or about 215 s for the star system) at 30 fps as JPG frames plus a WAV
  soundtrack, then quits. Add `-features` to `StarSystem.exe -reel <dir>` for the feature reel
  (about 310 s: mining, combat, landing and mini-warps), `-orbits` for the orbits and stations
  reel (about 210 s), `-vrask` for the Vrask reel (about 4 minutes: flown docking, ships keeping
  clear, components, the Vrask and the siege of Port Ochre), `-frigates` for the start menu and the five frigates, `-sea` for the sea
  reel (about 200 s: each frigate comes down from orbit onto Pelagia's sea, sails in on an island
  base, dives on a torpedo base and launches out of the water), or `-all` for everything in one reel. That includes:
  - the ship's console and the captain
  - every ship on the start menu, each frigate close up, and the cruiser and destroyers firing
    missile salvoes
  - the real-size worlds and the auto-lander flying down from orbit to a pad
  - refining, building and fitting a part on the sites' screen, and a cruiser laid down and built
    at the Kestrel Deep Yard's shipyard, then taken command of
  - the crew (losses, the frigate slowed, recruiting) and the ten settlements
  - the orbital strikes (the ion satellite over Port Ochre, a kinetic rod on Cinder Fortress, and
    Port Ochre's ruins)
  - a run on Pelagia's sea

  Add `-reelcoop <address>:<port>` to `-all` for its co-op scene: two scripted wingmen
  (`Tools/CoopTest/wingman.py <server url> <name> <right,up,forward>`, started first, named
  `Kestrel 2` and `Kestrel 3`) wait on that server and fly in formation with the frigate. With
  `-reelbot` as well, the scene goes on to the AI wingman: start a bot game (`StarSystem.exe
  -batchmode -nographics -coopbot -connect <address>:<port> -name Wingman`) once the reel's game
  has joined, so the reel's game hosts. The reel holds the bot where it is, brings the frigate up
  behind it, and orders it on the comms channel. `-reelscenes Intro,ShipsMenu,...` records only
  the scenes named (the names in `DemoReel.All.cs`), to try them out.
  Join the frames and sound with ffmpeg:

  ```
  ffmpeg -framerate 30 -i <dir>/f%05d.jpg -i <dir>/reel.wav -c:v libx264 -crf 18 -pix_fmt yuv420p -c:a aac reel.mp4
  ```

Add `-screen-fullscreen 0 -screen-width 1920 -screen-height 1080` to run any of these modes in a
window.

The web version has two test modes, added to the page address:

- `index.html?systemtest` runs the Star System self-test and logs to the browser console.
- `index.html?padtest` logs every gamepad control as the game reads it.
  `Tools/WebTest/padtest.sh` runs this in headless Chrome with a stand-in Xbox 360 controller,
  in five layouts (standard, Linux wired, Linux wireless, a third-party pad and macOS). It
  renders in software, so the GPU isn't used.

## Deprecated games: Carrier Demo and Asteroid Ambush

The first two games, Carrier Demo (the frigate against a cruiser and drones in open space) and
Asteroid Ambush (an ambush in an asteroid field), are deprecated. Star System has everything
they had: the same frigates and weapons, fights in open space, and ambushes in its asteroid
fields, along with everything else. Only Star System is built and shipped now, for Windows
(`StarSystem.zip`) and the web (`StarSystemWeb.zip`).

- Their last downloads stay on the
  [release page](https://github.com/beknar/battlecruiser-4000-bc/releases/tag/demo-reel-2026-11-03),
  but are no longer updated.
- Their scenes and code are still in the project, and **Tools > Carrier > Deprecated** builds
  them.
- The test suite no longer builds or tests them unless asked: `run_tests.py --only autotest
  --build` builds them and runs their autotests.

## Missing third-party assets

`Assets/Carrier/Kit` is not in this repo. It holds marketplace packs from an Unreal asset export:
Spaceship_Kit, CargoShip, Mega_City, MC_Environment, Megastructure_Fallen_City,
Sci-Fi_Flying_Cargo_Ship and StylizedShieldsVol1, and for the settlements SpaceColony2086, Starship,
Volstok_District, Monolith_megastructure, OrbitalBase, Tropical_Scifi_City, SciFi_Cliff,
SilentZonePack, RMG_Crane, Industrial_Pipe_Rack and Desert_Outpost (staged by
`Tools/stage_carrier_assets.py`). Those packs are licensed and can't be redistributed. Without them
the settlements are built with only the project's own pieces.

Two sets of files are made from those packs, so they are left out too: the enemy cruiser's breakup
meshes and `Models/ShieldHex.fbx`.

Without the packs, these are missing: the cruiser model, the engine plumes, the sky's nebula
(CargoShip's `TC_Space`) and its galaxy (OrbitalBase's `T_StarsMasks01/02`: the sky is then the
shader's own stars alone), some hull textures and the shield mesh. To restore them, put your own
copies of the packs in `Assets/Carrier/Kit` and run **Tools > Carrier > Build Everything**.

The guns' muzzle flashes and impacts come from the Unity Asset Store pack **Realistic Gun VFX**
(Hivemind), in `Assets/Carrier/Kit/GunFX`. They are used on the turrets' rounds (every frigate,
destroyer and cruiser), the CIWS point defence and the enemy cannons, and only for those. The beams,
blasters and Vrask weapons keep their own look. To restore them:
1. Download the pack in **Package Manager > My Assets** (Download, not Import).
2. Run `python Tools/stage_gunfx.py`. It copies the URP effects the game uses, with everything they
   need, into the Kit.
3. Build, or run **Tools > Carrier > Rebuild Gun FX**.

`CarrierBuilder.GunFx` makes the game's own versions in `Kit/GunFX/Game`:
- **Size:** each effect is scaled to the round's calibre.
- **Playback:** it plays once and goes back to the pool (`GunFx`). A muzzle flash follows its muzzle
  while it plays.
- **Removed:** gravity, collisions and the pack's decals.
- **Impacts:** metal sparks on ships and missiles, rock on anything else. None show under the water,
  where the old splash of bubbles stays.

Without the pack, the guns show the bolts' own glow and the small explosion, as before.

The fires come from the Unity Asset Store pack **Realistic Fire VFX** (Hivemind), in
`Assets/Carrier/Kit/FireFX`. They are VFX Graph effects (the Visual Effect Graph package is in the
manifest for them):
- **Wrecks:** a wreck's two biggest pieces burn for four minutes, sized to the wreck.
- **Settlements:** a building struck from orbit while the ship is down there burns for ten
  minutes, then smoulders. Rubble from an earlier strike smoulders.

To restore them:
1. Download the pack in **Package Manager > My Assets** (Download, not Import).
2. Run `python Tools/stage_firefx.py`. It copies the three effects the game uses (about 50 MB), with
   everything they need, into the Kit.
3. Build, or run **Tools > Carrier > Rebuild Fire FX**.

`CarrierBuilder.FireFx` makes the game's own versions in `Kit/FireFX/Game`, and the `FireKit` that
the game loads them by in `Kit/FireFX/Resources`. At most 40 fires burn at once, and none are drawn
beyond 9 km. VFX Graph needs compute shaders, so the web game on WebGL 2 (the fallback when the
browser has no WebGPU), the battle simulator and the AI wingman show none. Without the pack nothing
burns, as before.

`Assets/Carrier/Resources/CarrierAudio` (the sound effect library and the music) is licensed
too and not in the repo. Without it, the sound effects are synthesised in code and there is no
music.
