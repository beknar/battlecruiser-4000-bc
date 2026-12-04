# Improvements 10b: co-op system choice, the crew and your target, the local map, the orders list

From `docs/improvements10.txt` (the user's notes after playing the improvements 10 build, deployed
on 30 November 2026). Six items:

1. In the Windows client, joining the game server, there is no way to choose the Testing System or
   the Nine Hells.
2. Telling the bridge crew to "attack my target", they say they can't.
3. Telling the bridge crew to "salvage my target", they say they can't.
4. The local map can't be zoomed in or out.
5. There should be a list of the bridge crew's and the wingman's orders, on the web and Windows.
6. The player should be able to warp to a chosen destination on the local map.

(Named 10b: `improvements10-plan.md` is the bridge crew's plan, written before these notes.)

## What was found

**1. The system, joining a server.** The start menu (`StartMenu`) offers the system before the
co-op panel comes up (`CoopMenu.Start` waits while `StartMenu.WillOpen`; `StartMenu.Launch` then
calls `coop.Offer()`), and both scenes are in the Windows build. The gap is everything after that:
once the game has started nothing changes the system. The start menu shows once a run
(`FrigateChoice.Chosen` is static), the pause menu (`GameMenu`) has no system item, and Restart
reloads the same scene. A player who started in the Testing System, connected, and found the
server's AI wingman in the Nine Hells (coopbot runs with `-system ninehells`) has to quit the game
to get there. And before connecting, a player can't see where the others are: the roster exists
only once connected, and the co-op panel closes itself 1.2 s after connecting. The roster shows
levels as raw scene names ("NineHells", "StarSystem").

**2. "Attack my target".** (Changed after review: the first guess, a lock on a child transform,
is wrong: every lock is an entry of `Targets`, each with its own hostile `TargetInfo`.) The likely
causes, most likely first:
- **(a) Co-op routing.** In co-op, a line that doesn't start with a station or an officer isn't the
  crew's (`BridgeCrew.Take`: `alone = !CoopClient.Active`). "Attack my target" goes out on comms,
  and the AI wingman answers it (`CoopBot.Assist`); with the wingman in another system it says
  "can't see your ship from here". So item 2 is tied to item 1.
- **(b) Voice.** The crew's voice grammar is built from `BridgeOrders.Help` (`VoiceCommand`), which
  has "attack" but not "<station> attack my target" or "salvage my target", so spoken they are
  misheard.
- **(c) The pilot drops the order.** After the crew acknowledges, a "can't" comes from the pilot
  leaving `Order.Attack` (`Doing = "target destroyed"` when its target is gone, `Wingman.cs`), which
  the crew's task reads as a failure.
- **(d) "Nothing hostile on the scope"**: the lock is dead (an installation waiting to respawn) or
  friendly, and nothing hostile is near.

**3. "Salvage my target".** `BridgeOrders` passes the words through ("salvage", arg "my
target"); `BridgeCrew.SalvageOrder` looks for a wreck *named* "my target" (`Wingman.WreckNamed`),
finds none and says "there's no wreck of my target to salvage". Nothing reads the lock. Wrecks
can't be locked: they are rows of the combat menu, chosen as `Salvage.Chosen`, and must stay out
of `Targets` (the guns, `LockWire`, `NearestHostile` and the target display all go by it).

**4. The local map's zoom.** `SystemMap` zooms the system map (wheel, +/-, the triggers), but
the local map is fixed: `pxPerM` is set to fit the outermost moon, `zoom` and `view` are ignored
there, and the wheel, the keys and the stick are all skipped when `local`. Points close to a
planet (a station in low orbit, a wreck, the planet's surface sites) sit on top of each other.

**5. The orders list.** The crew answers "help" with a spoken summary
(`BridgeOrders.Help` items), the wingman answers "help" in comms, and the controls box lists
keys, but nowhere shows every order you can give, with examples, on screen.

**6. Warping on the local map.** WARP on the local map warps to a moon or a point of interest
(`WarpDrive.Engage(WarpPoint)`), and FLY TO flies to a point of interest at the place the ship is
at. There is no way to warp to a spot of the player's own choosing. Read with item 4, the user
wants to zoom in and warp to where they click: beside a station, short of a moon, near a wreck.
`WarpDrive.EngageTo(Transform, name)` already warps to a transform (the allies use it).

## The design

### PR 2: the crew and your target (items 2 and 3)
(Changed after review: the cause is mostly co-op routing, not the lock; wrecks are not added to
the lock.)
- **First, the repro.** Add `-bridgetest` checks that give "attack my target" and "salvage my
  target" with a real lock, typed and through the voice path (`BridgeCrew.Hear`), in single player
  and with a co-op client up (`CoopClient.Active`), logging who answered and the crew's `LastLine`.
  Fix what they show; the items below are the expected fixes.
- **Co-op routing.** An unaddressed line the crew understands is the crew's when there is no AI
  wingman in this level (none in the roster with `p.level` this scene); with a wingman here it
  stays the wingman's, as now. Whoever takes it, the reply says who it is (the officer's card, or
  the wingman's comms line). "Bridge, ..." or a station's name always goes to the crew.
- **Voice.** Add "attack my target" and "salvage my target" (and "salvage it") to
  `BridgeOrders.Help`, so the voice grammar has them; check `VoiceCommandTests`.
- **Attack.** A tidy-up: the lock's `TargetInfo` with `GetComponentInParent`. With a lock that isn't
  hostile, say its name and side; with nothing locked, the nearest hostile, and the reply says it's
  the nearest.
- **The attack task ends right.** If the pilot drops the attack because the target is gone (died,
  out of sensor range, warped out), the crew says which, not "can't: target destroyed"; a target
  destroyed is the order done.
- **Salvage "my target".** `BridgeOrders` turns "my target", "my lock", "it", "that" and "the
  target" for salvage into a lock arg (like `AttackArg`). `SalvageOrder` resolves it in this order:
  1. the wreck chosen in the combat menu (`Salvage.Chosen`) or being worked (`Salvage.Working`);
  2. a dead lock's wreck, matched exactly with `w.From == lock.GetComponent<Health>()` (`Wreck.cs`);
  3. a live lock: "the <name> isn't a wreck yet";
  4. nothing: "nothing chosen to salvage".
- **The wingman too.** "salvage my target" to the co-op wingman uses the speaker's lock (`tg`, as
  "attack my target" does). Wrecks are per game, so the bot finds its own wreck from the locked
  entity's `Health` (`EntityTransform(tg)`), not a shared id.
- **Tests.** EditMode: parsing ("salvage my target", "salvage it", "salvage the wreck of X"), the
  routing rule. PlayMode: salvage with a wreck chosen, a dead ship locked, a live ship locked,
  nothing. Self-test: the checks above; bless the baseline.

### PR 3: changing the system during a game, and joining the others (item 1)
(Changed after review: the start menu already offers the system before connecting; the gap is
after it, so the choice goes in the pause menu and the co-op panel offers to join the others.)
- **The pause menu** gets "Star system: <name>" (`GameMenu`): choosing it cycles the systems in
  this build, then asks "Move to the Nine Hells? Your hold, credits and parts there are that
  system's save" and, confirmed, keeps the choice (`StarSystems.Keep`) and opens the scene
  (`StarSystems.Open`). The frigate and captain go with it (they are statics: `FrigateChoice`,
  `Captain.Index`), and `CoopClient` outlives the load and sends `LevelMsg`. Works solo and in
  co-op.
- **The co-op panel, once connected**: if the other players (or the AI wingman) are in another
  system, a "Join them in the Nine Hells" button, and the panel doesn't close itself while it is
  offered. The roster shows system names (`StarSystems.Find(p.level).name`), not scene names.
- `-connect` with `-system` keeps working as now.
- **Tests.** EditMode: the roster's system names; the join offer from a roster. A harness hook
  (the "coop" stage runs `-cooptest`, where the menus never open) that calls the move, and a
  check that the client ends in NineHells and the server sees `level: NineHells`. HUD stage: the
  pause menu item draws.

### PR 4: the local map, zoomed and warped about (items 4 and 6)
- **Zoom and pan on the local map**, with the same controls as the system map (wheel about the
  pointer, +/-, drag, Shift+arrows, the triggers and the right stick; Home fits it again). The
  local view keeps its own zoom and offset (`localZoom`, `localView`), relative to the planet so it
  follows the planet as it goes round, from the whole moon system in to about 200 km across. The
  title shows "zoom Nx   Home: fit".
- **Warp to any spot on the local map.** A click on empty space (not on a point) puts a
  destination marker there; WARP (Enter, A, double-click) warps to it. (Changed after review: not a
  `WarpPoint`, which would join `WarpPoint.All` and so the place lists, "where are we", the voice
  grammar and `CoopBot.Place`.) The marker is a plain Transform parented to the planet (so it
  follows the orbit and the origin shift), at the clicked spot in the planet's orbital plane, and
  WARP uses `WarpDrive.EngageTo(marker, "Waypoint")` (or a small `EngageAt` overload in
  `WarpDrive` if `EngageTo`'s ally offset and minimum distance don't suit). Too close to the ship
  says "already there"; inside a planet or moon's body it's moved out to a safe height. Clicking a
  point, or Esc, clears the marker.
- **WARP for the local points.** Check WARP works for every point the local map lists (moons,
  stations, sites, wrecks), and where FLY TO is offered (a point at the place the ship is at), offer
  WARP as well (FLY TO for real time, WARP to jump).
- The controls line under the map lists the new keys.
- **Tests.** EditMode (`SystemMapTests`): local zoom clamps and keeps the point under the pointer;
  a click on empty space makes a waypoint at the right world position; a waypoint inside a body is
  moved out. PlayMode or the "nav" stage: warp to a waypoint arrives within the drive's arrival
  distance of it.

### PR 5: the orders list (item 5)
- **An ORDERS panel** listing every order you can give, by who takes it: the five stations (Helm,
  Tactical, Flight, Ops, Comms), each with its officer, and the AI wingman (in co-op), with an
  example of each ("Helm, warp to Gilgal", "Wingman, salvage"). It's built from the parsers' own
  tables (`BridgeOrders.Help`, and a matching list in `CoopBot` for the wingman's orders) so it
  can't drift from what they understand; a test checks every example parses to the order it
  names.
- **Opened** from the pause menu (ORDERS button), by F1 in the game, and by the crew's "help"
  order (which still answers in speech). (Changed after review: a browser may take F1 for its
  own help, so the web stage checks it, and "?" (Shift+/) opens it too.) The wingman has no order
  table today (its "help" is a reply string in `CoopBot`), so this PR adds one, and the bot's help
  reply is built from it. The controls box (`ShipHud`) gets an "F1 orders" line. It scrolls (wheel, the stick), and closes with Esc, B or
  F1. It shows the typed form (Enter opens the order line) and notes that the same words can be
  spoken where voice commands are on.
- **Web and Windows**: IMGUI, so the same on both (and Linux). On the web, where there's no
  microphone voice input, it says orders are typed.
- **Tests.** EditMode: every example parses to its order and station; the panel's text lists
  every station. HUD stage: the panel opens and closes without errors. Web stage: it opens in the
  browser.

### PR 6: the shipping build
After PRs 2 to 5 are merged and the full test run passes: the shipping build (Windows, web,
Linux) from main, and the web quit test on 192.168.1.61. Not deployed unless asked.

## Review
Reviewed against the code before any PR was written; the changes it made are marked
"Changed after review" above.

## Order and parallel work
- PR 1 is this plan.
- PRs 2, 3, 4 and 5 are written at the same time, each in its own worktree. Their overlaps
  (Changed after review): PRs 2 and 5 both touch `BridgeOrders.Help`, `CoopBot` and the voice
  phrases (`VoiceCommandTests`); PRs 3 and 5 both touch `GameMenu`; PR 5 touches `ShipHud`; PR 4
  may touch `WarpDrive`. So PR 5 is merged last and rebased onto 2 and 3, and the edits in the
  shared files are kept small.
- Tests run one at a time on the laptop, and the PRs are tested and merged in order: 2, 3, 4, 5.
- Each PR: rebase onto main, run its stages, fix, commit the new `.meta` files and blessed
  baselines, revert generated churn, push, open the PR, merge (squash).

| PR | Stages |
|---|---|
| 2 | unity, build, bridge, aibot |
| 3 | unity, build, coop, hud, modes |
| 4 | unity, build, nav, hud |
| 5 | unity, build, hud, bridge, web |
| final | every stage, then the shipping build |
