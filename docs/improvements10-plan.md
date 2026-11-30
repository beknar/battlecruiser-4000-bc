# Improvements 10: the bridge crew

The request: give orders to the bridge crew of the player's own ship, and have the crew answer and
then carry the orders out.
- **Stations:** the player speaks to separate stations, each with its own officer.
- **Voices:** every officer has a female voice of her own.
- **Portraits:** every officer is named and has a portrait.

It is made in six PRs, in the order below. PRs 2 and 3 are independent and are written in parallel;
PR 4 can be written alongside them.

## What was found

### What already exists
- **An AI pilot for a player's ship.** `Wingman` (`Scripts/Demo/Wingman*.cs`) flies a ship through
  the same controls a player has: `CarrierDemoInput`'s autopilot inputs, the throttle, the target,
  the guns, the bow gun, missiles, the warp drive and docking.
  - **Its orders:** Hold, Follow, Attack, Goto, Dock, Mine (with a chosen ore or the most valuable),
    Salvage and Defend. It fights back when an enemy comes close.
  - **What ties it to co-op:** 11 places in `Wingman*.cs` read `LeaderId` or `CoopClient`. Only
    Follow and Defend need a leader; the rest work on any ship.
- **An order reader.** `CoopBot.ParseOrder(string)` is static and reads every wingman order. It
  copes with the ways people say things ("can you mine please", "go after helium-3", "salvage the
  wreck of the Fang Hunter"). `CoopBot` also runs chained orders ("mine, then sell").
- **The player's own actions.** `CarrierDemoInput` has the rest as public methods:
  - **Weapons and targets:** `FireGuns`, `ToggleAutoFire`, `FireMissiles`, `ChargeMainGun`,
    `NextTarget`, `ClearTarget` and `SelectTarget`.
  - **The hangar:** `LaunchFighters`, `LaunchDrones`, `LaunchDropships`, `WingAttack`,
    `WingEscort` and `WingReturn`.
  - **Mining and cargo:** `ToggleMiningLaser`, `MineralScan`, `ToggleManifest` and `Jettison`.
- **The player's travel.**
  - `NavigationMode.TravelTo(WarpPoint, Then)` covers flying there, landing and docking.
  - `Docking.Dock` / `Undock`, `PlanetLanding.Land` / `TakeOff`, `WarpDrive.CanWarp` and
    `Engage` do the rest.
  - **Taking the controls back:** the pilot steering takes them back from an autopilot
    (`CarrierDemoInput`), and `StopAutopilotsBut` stops the others.
- **Voice input.** `VoiceInput` hears speech through the browser or through Vosk (Windows and
  Linux), with a chosen microphone and push-to-talk. `VoiceCommand` corrects mishearings.
  - **Today it sends only to an AI wingman,** over the co-op comms channel. Without a wingman in
    the game it says "no AI wingman in the game to give it to".
- **Speech.** `WingmanVoice` queues the lines, plays clips recorded ahead of time and falls back to
  the live voice for anything else.
  - **The live voice:** Flite's male `cmu_us_kal16` in `libbctts` (`Tools/Voice/flite/bctts.c`)
    on Windows and Linux, and the browser's `speechSynthesis` (a male voice picked by name) on the
    web.
  - **The stock lines:** recorded by `Tools/Voice/render_stock.py` with Piper's male
    `en_US-norman-medium`, which is public domain.
- **Portraits.** The captain's portrait (`CaptainPortrait`, `Captain`) has 26 pictures each for
  five captains, animated through expressions, blinking and talking.
  - **How they were made:** with the InvokeAI server on 192.168.1.35:9090 (version 6.9.0, up).
    Juggernaut XL v9 made the base face, FLUX.1 Kontext dev made each expression as an edit of
    it, and OpenCV lined each picture up with the base.
  - **The scripts** are in the session scratchpad (`invoke/invoke.py`, `captains.py`,
    `align.py`), not in the repo.

### What it means
- **The crew's flying is the wingman's flying.** A `Wingman` on the player's own ship does the
  helm's and tactical's work. There's no new pilot to write: only a way to run it without a
  co-op leader, and to stop it cleanly when the player takes the controls.
- **Voice orders must not need co-op.** The crew is aboard the player's own ship, so its orders
  are handled in the player's game: in single player as in co-op, and never sent over comms.
- **Female voices are needed at both ends:** live (Flite and the browser) and stock (Piper).
- **The captain stays as she is.** She is in command and remarks on events; the officers answer
  orders. Their lines carry no title for the player ("Aye. Course laid in for Gilgal."), so
  nothing clashes with the captain being in command.

## The design

### The stations and their officers
Five stations, each with its own officer. The names are chosen not to sound like the five
captains' names (Vasquez, Okafor, Tanaka, Lindqvist, Raman).

| Station | Called by | Officer | What she does |
|---|---|---|---|
| Helm | "Helm", "Navigation", "Nav" | Lieutenant Sofia Reyes | Warp to a place, fly to it, dock, undock, land, take off, full stop, hold, come about to the target, follow a wingman |
| Tactical | "Tactical", "Weapons", "Guns" | Lieutenant Commander Zara Haddad | Target (nearest, next, named, the wingman's), attack, fire missiles, charge and fire the bow gun, guns free or hold fire |
| Flight | "Flight", "Hangar", "CAG" | Lieutenant Mei Zhao | Launch fighters, drones or dropships, send the wing to attack, escort or return |
| Ops | "Ops", "Operations", "Science" | Lieutenant Nadia Volkova | Mineral scan, mine (an ore, the most valuable), the mining laser, salvage, sell the ore, the cargo report, jettison |
| Comms | "Comms", "Communications" | Ensign Leilani Kahale | Pass a message to the wingman or everyone ("tell the wingman to mine"), read the last message out, the status report |

- **Other ways to call them:** each officer also answers to her name ("Reyes, warp to Gilgal"), to
  her rank and name ("Lieutenant Reyes") and to "Bridge" or "Bridge crew".
  - **"Bridge" alone** sends the order to the station that does that kind of order.
- **An order for another station** goes to that station, and its officer answers. "Helm, fire
  missiles" is answered by Haddad: "Tactical has it. Missiles away."
- **What they say back:**
  - **Before acting**, the officer acknowledges ("Aye. Laying in a course for Gilgal.").
  - **Afterwards**, she reports the outcome ("We've arrived at Gilgal.").
  - **When she can't**, she says why ("Can't warp yet: the drive's still charging.").
- **"Belay that", "as you were", "cancel" and "I have the helm"** stop what the crew is doing. So
  does the player steering, which the helm acknowledges ("You have the helm.").
- **Chained orders:** "Helm, warp to Gilgal, then dock" works as the wingman's chains do.

### Where an order comes from
- **Spoken:** `VoiceInput` passes what it hears to `BridgeCrew` first.
  - **Addressed to the crew:** it's handled in the player's game, and nothing is sent over comms.
  - **Anything else** goes to a wingman as now. "No AI wingman in the game" is said only when the
    words weren't for the crew either.
- **Typed:** a line on the comms line that starts with a station or an officer ("Helm, dock") is
  taken the same way. It's shown on the comms line locally, marked as to the bridge, and isn't
  sent.
- **The Vosk grammar** gets the station words, the officers' names, the new orders and the
  places' names. `VoiceCommand` gets the likely mishearings of the station words ("health" or
  "elm" for "helm", "tactful" for "tactical", "hops" for "ops").

### How they carry orders out
- **`BridgeCrew`** is a new component on the player's `CarrierDemoInput`. It reads orders
  (`BridgeOrders`), sends each to its station and keeps one `Wingman` on the player's own ship for
  the flying.
- **Running `Wingman` without a co-op leader:**
  - **A crew mode:** in it, no co-op leader is needed. Follow and Defend take a ship (the wingman
    to follow) instead of a player id.
  - **It stays off when it isn't flying:** it's disabled when the crew has nothing to fly, so it
    never fights the player for the controls.
  - **Stopping it:** the player steering, or "belay that", stops it, and `StopAutopilotsBut`
    stops the other autopilots.
- **Orders that don't fly the ship** call `CarrierDemoInput`'s own methods directly: the scan, the
  hangar, the bow gun, the missiles, the manifest and jettison. A crew order does exactly what the
  key would.
- **Getting there:** helm orders use `NavigationMode.TravelTo` and `Docking` / `PlanetLanding`,
  the same as the system map's buttons, so arriving, landing and docking work as they do now.
- **A line on the HUD** shows what the crew is doing ("HELM: warping to Gilgal") while it has the
  controls.

### The voices
- **One shared queue.** `WingmanVoice` becomes a speech queue that knows who is talking (a
  wingman, or an officer), so no two voices talk over each other.
  - **Urgent reports** (missile inbound, shields down) go to the front.
  - **A line waiting more than 12 s** is dropped, as now.
- **The live voice (Windows and Linux):** `libbctts` gets more than one voice.
  - **The voices:** `cmu_us_slt` (female, compiled in) and four female CMU ARCTIC voices loaded
    from `.flitevox` files: `clb`, `ljm`, `lnh` and `eey`, or `slp` or `axb` if one of those
    sounds poor. They go beside the player, as Vosk's model does.
  - **Telling them apart:** each officer gets her own voice and her own pitch and pace.
  - **The library's interface:** `bctts_init` gains a voice to load, and `bctts_speak` gains which
    voice to use.
  - **Licences:** Flite's and CMU ARCTIC's are BSD-style. They go beside the player in
    `THIRD_PARTY_FLITE.txt`.
  - **The size budget is 30 MB.** The PR measures it. Without the `.flitevox` files, the
    officers share `slt`, each at her own pitch and pace.
- **The live voice (web):** the browser's female voices, picked by name (for example Zira, Aria,
  Jenny, Samantha, Karen, Moira, Tessa, Fiona and "Google UK English Female").
  - **Each officer gets a different one** where there are enough, and her own pitch otherwise.
- **The stock lines:** the officers' fixed replies (`Resources/Data/bridge_replies.json`) are
  recorded ahead of time by `render_stock.py`, with a female Piper voice for each officer.
  - **Only voices free to ship are used:** public domain, or CC BY with the attribution in
    `THIRD_PARTY_PIPER.txt`. The likely candidates are `en_US-ljspeech`, `en_US-kristin`,
    `en_GB-cori`, `en_US-hfc_female` and `en_GB-jenny_dioco`. The PR reads each model card and
    keeps it beside `piper_en_US-norman-medium_MODEL_CARD.md`.
  - **Voices that aren't free to ship are never used** (for example `en_US-lessac`, whose
    licence is non-commercial).
- **A light intercom sound** goes over the officers, not the radio's, since they're on the bridge
  with the player. The wingman keeps the radio sound.
- **Pause menu:** a "Bridge crew voice" setting turns it on or off, kept like Wingman voice. When
  it's off, the replies still show as text.

### The portraits
- **14 pictures for each officer:** calm, three steps each of smiling, determined and alarmed,
  and two steps each of blinking and talking.
  - **How:** they're made the way the captains' were: Juggernaut XL v9 for the base face, FLUX.1
    Kontext dev for every step, and OpenCV to line them up.
  - **Where:** `Resources/Bridge/<officer>_<mood>_<step>.jpg`.
  - **The look:** each officer wears her station's colour on the same uniform as the captains',
    with the same lighting and framing, so they look like one crew.
- **The scripts go into the repo** (`Tools/Portraits/`), so the pictures can be made again.
  They work against any InvokeAI server (`--host`).
- **On the HUD:** when an officer speaks, her card shows above the ship's console.
  - **The card:** her portrait, her name, rank and station, and her line typed out.
  - **The animation:** reused from `CaptainPortrait`. She mouths the line and blinks, and smiles,
    is determined or is alarmed with the news.
  - **Timing:** the card stays up while she talks and fades a few seconds after.
  - **When officers talk in turn,** their cards take turns as well.
- **Pause menu:** a "Bridge officers" setting (shown, or text only) is kept like the captain's
  setting.
- **The pictures aren't licensed assets.** They were made on the user's own server, as the
  captains' were, so they're committed to the repo.

## The PRs

### PR 1: this plan
- `docs/improvements10-plan.md`.

### PR 2: the voices
- **`libbctts` gets more than one voice:**
  - the new interface;
  - `slt` compiled in;
  - the `.flitevox` voices loaded at runtime;
  - the Windows and Linux builds (`Tools/Voice/flite/build_*.sh`);
  - `test_tts.py` speaking each voice.
- **The voice files** go in `Tools/Voice/flite/voices`, outside the assets. `ThirdPartyNotices`
  copies them beside the players with their licences, as it does Vosk's model.
- **`WingmanVoice` becomes `SpeechQueue`:**
  - every line has a speaker;
  - one queue for everyone, with urgent lines first;
  - the intercom sound for the officers, the radio for the wingman.
- **The web voice picker** chooses per speaker (`CarrierSpeech.jslib`).
- **`render_stock.py` gets speakers:** each speaker has its own Piper voice and its own folder
  (`Resources/BridgeVoice/<officer>`).
- **The model cards and licences** of the Piper voices chosen.
- **Tests:**
  - **EditMode:** the queue's order and dropping; choosing the web voice by name; every speaker
    has a voice.
  - **PlayMode:** each officer's live voice makes sound.

### PR 3: the portraits
- **The scripts:** `Tools/Portraits/` (`invoke.py`, `officers.py`, `align.py`), from the
  scratchpad's captain scripts, made general.
- **The pictures:** 5 officers × 14, made on 192.168.1.35. The lead looks at every picture before
  committing.
- **The code:**
  - **`Officer`:** the roster (name, rank, station, colour, voice).
  - **`OfficerCard`:** the HUD card, sharing the portrait animation with `CaptainPortrait`. The
    shared parts move into a helper both use.
  - **Settings:** the pause-menu setting and its place in `HudSettings`.
- **Tests:**
  - **EditMode:** every officer has all 14 pictures; the roster's names are unique.
  - **PlayMode:** a card shows and fades.

### PR 4: the bridge crew's orders
- **`BridgeOrders`:**
  - who an order is for (station, name, rank and name, "Bridge");
  - which station does it;
  - the order itself, using `CoopBot.ParseOrder` for the orders the wingman knows, plus the
    crew's own orders;
  - chains, and "belay that".
- **`BridgeCrew`** carries the orders out:
  - `Wingman` in crew mode for flying and fighting;
  - `CarrierDemoInput`'s methods for the rest;
  - `NavigationMode` for travel;
  - the comms relay;
  - handing the controls back when the player steers.
- **`Wingman` crew mode:** without a co-op leader, and following or defending a ship.
- **`Resources/Data/bridge_replies.json`:** the acknowledgements, the outcomes and the "can't"
  lines for each station.
  - **At least three ways to say each line,** so they don't repeat.
  - **The officers' manner:** Reyes calm, Haddad clipped, Zhao brisk, Volkova precise, Kahale
    warm.
- **Typed orders** on the comms line, the HUD line, and the help text for the orders.
- **In this PR the replies are shown as text** (Notices and the comms line). PR 5 gives them
  their voices and cards.
- **Tests:**
  - **EditMode** (`BridgeOrdersTests`):
    - who an order is for, and which station does it;
    - every order in the help text reads as itself;
    - chains;
    - "belay that";
    - talk that isn't an order.
  - **PlayMode:** warp to a place and arrive; dock; launch fighters; target the nearest and fire
    missiles; the player steering takes the helm back.

### PR 5: speaking to the crew, and the crew speaking back
- **Voice input:** `VoiceInput` hands what it hears to `BridgeCrew` first. This works in single
  player.
- **The Vosk grammar:** the station words, the names and the crew's orders.
- **Mishearings:** `VoiceCommand`'s table gets the station words' mishearings.
- **Replies are spoken** in each officer's voice, with her card on the HUD. The fixed lines are
  recorded as clips by `render_stock.py` for each officer.
- **Test recordings:** `render_test_orders.py` records the crew's orders (in a male voice and a
  female one) to `Tools/Voice/testdata`, and Vosk must hear them right.
- **The README:** a "Bridge crew" section, the stations' orders, and the pause-menu settings.
- **Tests:**
  - **EditMode:** spoken words to the right station, with mishearings corrected; the crew comes
    first, then a wingman.
  - **Vosk:** the recorded orders are heard as their orders.

### PR 6: the self-test
- **A `bridge` stage** in the in-game self-test (`SystemTest.Bridge.cs`, run by
  `Tools/Tests/run_tests.py --only bridge`). It plays a run through every station by typed
  orders:
  - warp, dock and undock;
  - target and attack an enemy;
  - launch the wing and call it back;
  - scan and mine;
  - pass a message to the wingman.
- **What it checks:**
  - each outcome;
  - each officer's card shown with her name;
  - each reply's clip or live voice played;
  - screenshots of the cards, for a look.
- **Then:** every stage is run (unity, build, hud, modes, industry, nav, approach, coop, aibot,
  system and the new bridge stage). A shipping build is made only if asked.

## Order of work
1. **PR 1** (this plan).
2. **PR 2 (voices), PR 3 (portraits) and PR 4 (orders),** written at the same time by three
   agents in their own worktrees. The lead tests and merges them one at a time, in that order.
   - **Testing them:** the lead runs one Unity at a time in the main tree.
   - **PR 3's pictures** are made on the .35 server meanwhile, which uses that machine's GPU,
     not the laptop's.
3. **PR 5**, on top of all three.
4. **PR 6.**

## Open choices, with what's assumed
- **The player's title:** the officers use none, because the captain is in command. If one is
  wanted, a "title" field in `bridge_replies.json` can add it.
- **The officers' names and manner:** as in the table. They're easy to change before PR 3 makes
  the pictures, and hard after.
- **The officers' Flite voices:** if fewer than five sound acceptable, they share voices, each
  with her own pitch and pace.
