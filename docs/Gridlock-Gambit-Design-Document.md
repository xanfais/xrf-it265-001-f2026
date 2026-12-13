# Game Design Document: Gridlock Gambit

## Overview

### Game Concept

**Gridlock Gambit** is a fast-paced, two-player tactical micro-game that blends deterministic spatial board control with high-stakes psychological bluffing. Played on a tight 5×5 grid, each player commands five Vanguard pieces with the goal of infiltrating the opponent's back-row Target Zone or eliminating their forces. Because standard movement is completely open information, tension erupts whenever two opposing pieces meet: combat is resolved not by unit stats, but by a secret 50/50 coin flip and a bluffing declaration.

* **Ultimate Vision:** A sleek, cross-platform digital tabletop strategy title featuring online matchmaking, ranked ladders, customizable tabletop arenas, AI opponents with distinct bluffing personalities, and tournament modes.

* **Current Prototype Deliverable:** A local two-player ("pass-and-play") PC prototype built in Unity 3D using primitive GameObjects, a Finite State Machine turn controller, and a full-screen Privacy Curtain UI to preserve hidden information on a shared monitor.

### Genre

* Tactical Board Game / Abstract Strategy

* Social Deduction & Bluffing Micro-Game

### Target Audience

* **Primary Audience:** Fans of quick, cerebral head-to-head games (e.g., *Chess*, *Onitama*, *Stratego*, *Skull*, and *Coup*) looking for a deep tactical experience that resolves in 3 to 5 minutes.

* **Play Context:** Friends, roommates, or tabletop enthusiasts sharing a single PC for quick pass-and-play matches, as well as casual strategy players who want zero-setup, fast-paced sessions.

### Game Flow Summary

The player moves through a lightweight, single-scene loop designed to eliminate friction and keep focus on mind games:

1. **Match Launch:** The game opens directly onto the 5×5 board with both teams arrayed on their starting rows and a top HUD banner announcing Player 1's turn.

2. **Turn Loop (Movement vs. Contest):**

   * The active player clicks one of their unlocked pieces.

   * They either click an adjacent empty square (forward or sideways) to advance, immediately passing the turn, or click an adjacent enemy piece to trigger a **Coin Contest**.

3. **Pass-and-Play Contest Loop:**

   * A full-screen **Privacy Curtain** covers the 3D board so the defender cannot see the screen.

   * The defender looks away while the attacker flips and peeks at a secret 50/50 coin result (`HEADS` or `TAILS`).

   * The attacker publicly declares either `HEADS` or `TAILS` (truthfully or as a bluff).

   * The defender looks back and chooses to **Yield** (retreating one square backward) or **Challenge** (revealing whether the attacker lied, destroying the loser's piece).

4. **Victory & Reset:** As soon as one player locks two pieces in the enemy Target Zone or reduces the opponent to a single piece, the Game Over banner announces the winner and offers a one-click match restart.

### Look and Feel

* **Visual Style:** Clean, tactile tabletop minimalism. High-contrast team colors (Red vs. Blue) sit atop a crisp, recessed-grid board so spatial relationships and Target Zones read at a glance.

* **Prototype Aesthetic:** Built with 1×1×1 Unity Cube tiles and thick, poker-chip-proportioned Cylinder tokens (`0.7 × 0.15 × 0.7` scale) lit from an overhead tabletop angle.

* **Ultimate Aesthetic:** Warm, tactile physical materials—brushed metal coins, weighted clay poker chips, carved wooden or slate boards, subtle depth-of-field, and dramatic lighting shifts during Coin Contests.

## Gameplay and Mechanics

### Gameplay

#### Game progression

Matches are self-contained, 3-to-5-minute tactical duels. Progression within a single match moves from **Opening Positioning** (advancing pieces forward and contesting central lanes), to **Mid-Game Gridlock** (creating "Retreat Traps" where an enemy has no empty space behind them), to **End-Game Infiltration** (pushing a second piece into the Target Zone while defending your own back row).

*(In the full vision, meta-progression includes unlocking board themes, chip materials, and climbing ranked tiers.)*

#### Mission/challenge Structure

Each match presents a symmetrical, zero-luck starting board where every piece has identical movement rules. The core challenge comes from reading your opponent's risk tolerance: knowing when to bluff with a weak board position, when to yield territory to preserve a piece, and when to corner an enemy so they are physically forced to challenge.

#### Puzzle Structure

Every turn functions as a spatial micro-puzzle:

* Because pieces **cannot move backward voluntarily**, every forward step permanently commits territory.

* Players must position units behind their frontline pieces to block enemy retreats or create supporting lanes, turning spatial positioning directly into bluffing leverage.

#### Objectives

A player wins immediately upon achieving either of two victory conditions:

1. **Infiltration Victory:** End a turn with **2 friendly pieces** occupying tiles inside the opponent's 3-tile Target Zone.

2. **Elimination Victory:** Destroy **4 enemy pieces**, leaving the opponent with only 1 unit remaining (making a 2-piece Infiltration Victory mathematically impossible).

#### Play Flow

1. **Select:** Active player clicks an available friendly unit.

2. **Decide:** Player evaluates open forward/lateral squares versus adjacent enemy threats.

3. **Execute:**

   * *If moving to an empty tile:* Unit snaps to the new tile; check Target Zone lock; check victory; pass turn.

   * *If initiating a Contest:* Privacy Curtain engages; Attacker flips/peeks coin; Attacker claims Heads/Tails; Defender Yields or Challenges; Privacy Curtain closes; check victory; pass turn.

### Mechanics

#### Physics

* **Prototype:** Deterministic grid-based positioning on the horizontal `XZ` plane (`x: 0–4`, `z: 0–4`). Pieces rest flush on top of 1×1×1 tile cubes at `Y = 0.65` (lowering slightly to `Y = 0.58` when locked in a Target Zone). No rigidbody physics simulation is used during turns, ensuring zero accidental piece knock-overs.

* **Ultimate Vision:** Cosmetic physics animations for coin tosses, chip slides, and piece captures while keeping underlying board state strictly grid-locked.

#### Movement

* **Orthogonal Only:** Pieces move exactly 1 tile per turn horizontally (`dx = ±1`) or vertically (`dz = ±1`). Diagonal movement and jumping are prohibited.

* **No Voluntary Retreat:** Pieces may only move **forward** toward the opponent's back row (`+Z` for Player 1, `-Z` for Player 2) or **sideways** (`±X`). Moving backward (`-Z` for Player 1, `+Z` for Player 2) is blocked during normal movement and attacks.

* **Forced Retreat (Yielding):** The *only* way a piece moves backward is when it is the defender in a Coin Contest and chooses to **Yield**, pushing it 1 tile straight back toward its own home row.

* **Target Zone Locking:** Once a piece enters any of the 3 Target Zone tiles on the opponent's back row, it becomes **locked** (`isLockedInTarget = true`). Locked pieces cannot move again and cannot be targeted or contested by the opponent.

#### Objects 

* **Grid Tiles (25 Cubes):** Arranged from `(0, 0, 0)` to `(4, 0, 4)`. Each tile tracks its `(x, z)` coordinates, whether it is currently occupied, and whether it belongs to Player 1's Target Zone (`(1,4), (2,4), (3,4)`) or Player 2's Target Zone (`(1,0), (2,0), (3,0)`).

* **Vanguard Chips (10 Cylinders):** 5 Red pieces for Player 1 (starting on row `z = 0`) and 5 Blue pieces for Player 2 (starting on row `z = 4`). Selected and interacted with via left-mouse clicks (`OnMouseDown`).

* **The Coin (Digital Randomizer):** A 50/50 randomizer (`Random.value > 0.5f`) triggered exclusively when a Coin Contest begins.

#### Actions

* **Click Friendly Piece:** Selects the unit as the active piece for the turn.

* **Click Empty Adjacent Tile (Forward/Sideways):** Moves the selected piece to that square and ends the turn.

* **Click Adjacent Enemy Piece (Forward/Sideways):** Initiates a Coin Contest against that enemy unit.

* **UI Contest Buttons:**

  * `FLIP & PEEK COIN`: Generates the 50/50 result and reveals it solely to the attacker.

  * `CLAIM HEADS` / `CLAIM TAILS`: Records the attacker's public declaration, hides the secret result, and transitions to the defender's prompt.

  * `YIELD (RETREAT)`: Pushes the defender 1 tile straight backward and advances the attacker into the vacated tile.

  * `CHALLENGE`: Resolves the truth of the attacker's claim and destroys the losing piece.

#### Combat

Combat is modeled entirely through the **Coin Contest** system:

1. **Trigger:** An attacker selects one of their pieces and clicks an orthogonally adjacent (forward or sideways), unlocked enemy piece.

2. **Hidden Flip:** Under the Privacy Curtain, the attacker generates a random `HEADS` or `TAILS` result.

3. **Declaration:** The attacker declares `HEADS` or `TAILS`. The attacker may tell the truth or bluff regardless of the actual result.

4. **Defender Choice:**

   * **Yield:** Valid *only* if the tile directly behind the defender (`z - 1` for P1, `z + 1` for P2) is within the 5×5 board and unoccupied. The defender retreats 1 square and the attacker takes the contested square.

   * **The Retreat Trap:** If the tile behind the defender is off the board edge or occupied by another piece, the UI blocks yielding—the defender is trapped and **must Challenge**.

   * **Challenge:**

     * *Attacker told the truth (`actualCoin == claimedCoin`):* Defender's piece is destroyed; attacker advances onto the tile.

     * *Attacker bluffed (`actualCoin != claimedCoin`):* Attacker's piece is destroyed; defender holds their position.

#### Economy

* **Unit Economy:** Each player begins with a fixed pool of 5 pieces. There are no unit reinforcements, resource nodes, or purchasing mechanics—every piece lost permanently reduces tactical coverage and brings the player closer to Elimination defeat.

* **Positional Economy:** Forward movement is an irreversible investment, making open tiles behind friendly units a critical spatial resource for safe retreats.

#### Screen Flow

```
[Movement Phase HUD]
  ├── TopBanner displays active player & instructions
  ├── Player clicks friendly piece -> clicks empty tile -> [Turn Ends / Next Player]
  └── Player clicks friendly piece -> clicks adjacent enemy
         │
         ▼
[Privacy Curtain: Step 1 - Flip]
  ├── Full-screen opaque PrivacyPanel blocks 3D board & raycasts
  ├── Prompt: "Defender, look away! Attacker, click to flip."
  └── Attacker clicks [FLIP & PEEK COIN]
         │
         ▼
[Privacy Curtain: Step 2 - Declare]
  ├── Displays secret result ("HEADS" or "TAILS") to Attacker only
  └── Attacker clicks [CLAIM HEADS] or [CLAIM TAILS]
         │
         ▼
[Privacy Curtain: Step 3 - Respond]
  ├── Secret result hidden; displays Attacker's claim to Defender
  ├── Defender clicks [YIELD (RETREAT)] -> Validates retreat tile -> Moves pieces -> [Close Curtain]
  └── Defender clicks [CHALLENGE] -> Evaluates truth/bluff -> Destroys loser -> [Close Curtain]
         │
         ▼
[Victory Check] ──(Win Condition Met)──> [Game Over Banner + Restart]

```

### Game Options

* **Current Prototype:** Fixed standard ruleset (5×5 board, 5 chips per side, 2-piece infiltration / 4-piece elimination).

* **Ultimate Vision:** Configurable match timers (Blitz 10-second turn clocks), optional "Best of 3" match series, audio/music volume sliders, and colorblind-accessible piece patterns/shapes.

### Replay and Savings

* **Replayability:** Driven by human psychology, bluffing reads, and varied spatial openings rather than randomized maps.

* **Saving:** Because matches last 3–5 minutes, mid-match saving is unnecessary. *(Ultimate vision saves match history, win/loss records, and bluff success statistics to local player profiles.)*

### Cheats and Easter Eggs

* **Prototype Debug:** Inspector access to `GameManager` state variables and `Console` logs for verifying piece counts and tile coordinates.

* **Easter Eggs (Planned):** Secret coin skins (e.g., flipping a miniature 3D poker chip or retro arcade token) triggered by winning a match without ever telling the truth during a Contest.

## The Story, Setting, and Character

### Story and Narrative

*Gridlock Gambit* is an abstract tactical game with minimal narrative framing. Rather than a linear campaign, the "story" of every match emerges organically from the psychological duel between the two players—desperate last-stand bluffs, calculated retreats, and bold infiltrations across a contested no-man's-land.

### Game World

#### General look and feel of the World

A clean, sunlit tabletop arena floating in a neutral, distraction-free void. The aesthetic evokes an elevated modern board game café: crisp geometry, high-contrast team colors, and tactile shadows that ground every token onto the grid.

#### Areas

* **The 5×5 Grid Arena:** The sole playable environment, consisting of 25 square tiles (`0,0` to `4,4`).

  * **Home Rows (`z = 0` and `z = 4`):** Starting deployment lines for Player 1 and Player 2.

  * **Target Zones:** The three center tiles on each player's back row (`(1,4), (2,4), (3,4)` for Player 1 to capture; `(1,0), (2,0), (3,0)` for Player 2 to capture), highlighted with distinct team-tinted floor materials.

  * **The Contested Midfield (`z = 1` to `z = 3`):** Neutral territory where pieces maneuver, block retreat lanes, and clash in Coin Contests.

### Characters

* **Player 1 Vanguards (Red Chips):** Five identical tactical tokens representing Player 1's forces.

* **Player 2 Vanguards (Blue Chips):** Five identical tactical tokens representing Player 2's forces.

* *(Ultimate Vision: Cosmetic faction themes—such as Cyber Agents, Royal Guards, or Syndicate Operatives—that alter chip engravings and coin visuals without changing symmetrical gameplay balance.)*

## Levels

### Playing Levels

* **Standard 5×5 Arena (Active Prototype):**

  * **Synopsis:** Symmetrical 25-tile board with 5 units per side and 3-tile Target Zones on opposite back edges.

  * **Critical Path:** Advance at least two units across 4 rows into the enemy Target Zone while using remaining units to screen flank lanes and trap enemy defenders against edges or friendly blockers.

* **Variant Arenas (Ultimate Vision):**

  * *Chokepoint Grid:* 5×5 board with 1 impassable center pillar tile to force flank engagements.

  * *Grand Grid (6×6):* Expanded 6-chip variant for longer 8-to-10-minute tactical matches.

### Training level

* **Prototype:** On-screen dynamic prompt banner (`PromptText`) guides players step-by-step through valid clicks, movement restrictions, retreat traps, and contest turn handoffs.

* **Ultimate Vision:** A 3-step interactive tutorial scenario teaching (1) Orthogonal Forward/Lateral Movement, (2) Bluffing & Challenging under the Privacy Curtain, and (3) Executing a Retreat Trap.

## Interface

### Visual System

* **Camera Model:** Fixed high-angle tabletop perspective (`Screen Space - Overlay` UI layered above a static 3D camera framing the entire 5×5 grid).

* **HUD (`TopBanner`):** Anchored top-stretch (`Height: 130`), displaying active turn ownership, movement instructions, and validation feedback (e.g., blocking backward moves or locked Target Zone clicks).

* **Modal Overlay (`PrivacyPanel`):** Full-screen opaque panel (`Alpha: 255`, `Raycast Target` enabled) that completely conceals the 3D board during Coin Contests and swaps between `RevealCoinButton`, `ClaimButtonsGroup`, and `DefenderButtonsGroup`.

### Control System

* **Input Device:** Single shared PC Mouse (Left-Click only).

* **Board Controls:**

  * Left-click a friendly cylinder to select it.

  * Left-click an adjacent empty cube (forward/sideways) to move.

  * Left-click an adjacent enemy cylinder (forward/sideways) to initiate a Contest.

* **UI Controls:**

  * Left-click modal buttons (`FLIP & PEEK COIN`, `CLAIM HEADS`, `CLAIM TAILS`, `YIELD`, `CHALLENGE`) to advance through the Coin Contest state machine.

### Audio, Music, Sound Effects

* **Prototype:** Silent visual prototype focused on core mechanics and UI state flow.

* **Ultimate Vision:**

  * *SFX:* Crisp ceramic clack when placing chips, metallic coin spin and catch sound during flips, subtle low-pass thud when the Privacy Curtain closes, and distinct stingers for successful bluffs versus caught lies.

  * *Music:* Minimalist, low-tempo ambient electronic/lo-fi percussion that builds subtle tension when either player reaches 1/2 Target Zone progress.

### Help System

* **Contextual Prompting:** `GameManager` dynamically updates `PromptText` whenever a player attempts an invalid action (e.g., clicking a locked Target Zone piece, trying to move backward, or attempting to Yield when trapped with no open retreat tile behind them).

## Artificial Intelligence

### Opponent and Enemy AI

* **Prototype:** None (designed specifically for local 2-player human vs. human pass-and-play).

* **Ultimate Vision (Single-Player Mode):** Minimax / Monte Carlo Tree Search spatial evaluation combined with a probabilistic bluffing model (e.g., "Cautious Tactician" who rarely bluffs vs. "Reckless Gambler" who bluffs aggressively when cornered).

### Non-combat and Friendly Characters

* None.

### Support AI

* **Grid & Physics Validation:** Automated coordinate mapping (`Awake()` rounding world `X, Z` positions to integers), downward raycasting on `Start()` to link pieces to underlying tiles, and algorithmic checks for orthogonal adjacency, forward-only movement vectors, Target Zone locking, and valid retreat spaces.

## Technical

### Target Hardware

* **Prototype:** Windows / macOS Desktop or Laptop PC (16:9 display, `1920 × 1080` reference resolution, mouse input).

* **Ultimate Vision:** PC (Steam), WebGL browser builds, and iOS/Android tablets (ideal for face-to-face tabletop pass-and-play).

### Development Hardware and Software (including game engine)

* **Game Engine:** Unity 3D (Universal Render Pipeline / Standard 3D).

* **Programming Language:** C# (`GameManager.cs`, `UnitPiece.cs`, `GridTile.cs`).

* **UI Framework:** Unity UI (`Canvas` with `Scale With Screen Size`) and `TextMeshPro`.

### Network requirements

* **Prototype:** None (100% offline local pass-and-play on a single machine).

* **Ultimate Vision:** Lightweight client-server relay (e.g., Unity Netcode for GameObjects or Photon) transmitting small JSON/struct turn payloads and server-authoritative RNG coin flips to prevent client-side cheating.

## Game Art

### Key Assets & Intended Style

* **Current Prototype Assets:**

  * `GridTile` Prefabs: 1×1×1 Unity Cubes with high-contrast neutral and team-tinted Target Zone materials.

  * `UnitPiece` Prefabs: Scaled Unity Cylinders (`0.7, 0.15, 0.7`) with Red and Blue team materials.

  * `UI Elements`: Clean flat-shaded panels and TextMeshPro buttons configured for high readability.

* **Intended Production Style:**

  * Custom low-poly 3D beveled board tiles with recessed chip sockets and glowing inlaid Target Zone trim.

  * Weighted, beveled 3D poker-style tokens with embossed team emblems.

  * Animated 3D flip coin asset for the Contest reveal sequence.
