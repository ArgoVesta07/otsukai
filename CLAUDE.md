# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

# Claude Code Game Studios -- Game Studio Agent Architecture

Indie game development managed through 49 coordinated Claude Code subagents.
Each agent owns a specific domain, enforcing separation of concerns and quality.

## Otsukai project guide

Project-specific rules (language, workflow with Oput, pixel standard, systems, town plan, localization) — these
take priority for this game:

@docs/otsukai-guide.md

## Working on Otsukai (commands and architecture)

**Commands.** Unity runs only on Oput's Windows machine (paths from `project.yaml`); a cloud session cannot open the Editor or play the game, so Oput tests in Unity and pushes.
- Build: `"C:/Program Files/Unity/Hub/Editor/6000.6.4f1/Editor/Unity.exe" -batchmode -quit -projectPath . -buildTarget StandaloneWindows64 -buildWindows64Player Builds/Win64/otsukai.exe`
- EditMode tests: same exe with `-batchmode -runTests -projectPath . -testPlatform EditMode -testResults test-results/editmode.xml` (add `-testFilter <Name>` for one test). Tests live in `Assets/Tests/EditMode/Editor/` (no asmdef: the Editor folder puts them in Assembly-CSharp-Editor, which can see the game scripts). Pure logic only (e.g. `ErrandAssigner`, `ErrandData`, `NpcRegistry`); the same files also run outside Unity with `dotnet test` and small UnityEngine stubs.
- Compile check without Unity: copy `Assets/Scripts/**/*.cs` into a scratch `net8.0` class library, `dotnet build`, and diff the errors against the same build of `HEAD`, ignoring CS0246/CS0234 (no UnityEngine). It catches syntax slips, not everything; Oput's Unity Console is the real check.
- Town layout: `python3 Design/town-v2/town_map.py Design/town-v2` (matplotlib) rewrites `Town_Map_v2.csv`, `_ground.csv` and the PNG, and fails on overlaps or doors off the road; it then runs `render_town.py`, which owns every ground-tile rule and writes `Town_Map_v2_tiles.csv` (what Paint Ground And Roads paints) plus `preview_town.png`.
- Blockout sprites: `node Design/sprites/buildings.js` (preview sheet), `... export` (writes `Assets/Art/Buildings`, `Assets/Art/Interior` + json), `... interior` / `... signpost` (previews).

**Architecture (the parts that span files).**
- One gameplay scene, `MainScene`: town plus every interior. Rooms sit outside the 96×64 map; `Door` (Stay In Scene) fades and moves the player to a NavTarget id (`<id>/In`, `<id>/Out`), `RoomArea` gives the camera its bounds. Managers (`QuestManager` + `InventoryManager`, `WorldClock`, `ClassicManager`, `ChallengeManager`, `TimeManager`, `SceneTransition`) are DontDestroyOnLoad singletons.
- Everything connects by **string ids**: `ErrandData` step `targetId` ↔ `ErrandSpot` / `NPC.targetId` ↔ `NavTarget.targetId` (HUD arrow, spawn points) ↔ `NpcRegistry`. `"Giver"` resolves to the NPC that gave the errand. Renaming an id means changing all of them.
- Data is ScriptableObjects in `Assets/Data` (errands, items, `InteriorPlan`). New errands and items must also be added to `errandLibrary` / `itemLibrary` on the QuestManager object in `MainScene`, or saves and inventory cannot find them.
- Content pipeline: `town_map.py` → CSV → **Otsukai > Town** menu tools (`Assets/Scripts/Editor`) → scene. `Town Layout` and `Interiors` are rebuilt by those tools (Build Interiors deletes and recreates `Interiors`), so lasting hand edits go into the data (CSV, `InteriorPlan`) or outside those roots.
- Player-facing strings are `[GameText]` fields read through `Loc.T` / `Loc.F`; the English text is the localization key, so changing wording means editing the table, not the field.

**Repo workflow.** Oput commits with GitHub Desktop, often to the same branch: fetch and merge his pushes before pushing. Claude works on its session branch and opens a PR when asked; Oput merges. A Stop hook expects a clean, pushed tree. Generated `*.csproj` / `*.slnx` and `production/session-logs/` are not tracked.

**Standing decisions (keep following these).**
- No new scenes for buildings: every interior is a room in `MainScene` (Build Interiors / `InteriorPlan`); doors use Stay In Scene + NavTarget spawn ids.
- `InteractionState.TryUseInteract()` (one action per E press) is called only when the object really acts, so stacked components (ErrandSpot + ShopItem) still work.
- Pixel art goes through the codixel skill: preview PNG first, export game files only after Oput approves. New import rules (`BuildingSpriteImporter`) must be committed before the PNGs they cover.
- New player-facing text: add a `Key,en,ja` CSV in `Design/localization/` (keys copied from the assets) for Oput to import with Otsukai > Localization > Import CSV; Oput may revise the Japanese.
- Editor tools must be safe to re-run (update in place, rename by id or number, never duplicate) and support Undo where they stay inside one scene.
- Commits: the Stop hook wants a clean, pushed tree, so commit and push after each finished step even though the template says to ask first; never force-push or `rm -rf` (denied by the template).

## Technology Stack

- **Engine**: Unity 6000.6.4f1
- **Language**: C#
- **Version Control**: Git with trunk-based development
- **Build System**: Unity Build Pipeline
- **Asset Pipeline**: Unity Asset Import Pipeline + Addressables

> **Note**: Engine-specialist agents exist for Godot, Unity, and Unreal with
> dedicated sub-specialists. Use the set matching your engine.

## Project Structure

@.claude/docs/directory-structure.md

## Engine Version Reference

<!-- ENGINE-REFERENCE-IMPORT: the line under this comment is engine-specific,
     and there is none until an engine is set. /setup-engine, the grow's record
     step and /project-settings (engine.name) write
     @docs/engine-reference/<engine>/VERSION.md here for the chosen engine. Skills
     that need the pinned version read that file on demand either way. -->
@docs/engine-reference/unity/VERSION.md


## Technical Preferences

`project.yaml` at the repo root is the primary config store — engine, specialists,
naming, platform, performance, modes. Skills resolve it via `resolve_config`
(see `.claude/docs/config-resolution.md`).

`.claude/docs/technical-preferences.md` is the **legacy fallback**, read on demand
when a key is absent from `project.yaml`. It is not imported here: before
`/setup-engine` runs it is almost entirely `[TO BE CONFIGURED]` placeholders, and
after it runs `project.yaml` holds the real values.

## Coordination Rules

@.claude/docs/coordination-rules.md

## Collaboration Protocol

**User-driven collaboration, not autonomous execution.**
Every task follows: **Question -> Options -> Decision -> Draft -> Approval**

- Agents MUST ask "May I write this to [filepath]?" before using Write/Edit tools
  (exempt: `active.md` appends, agent memory, a subagent's new file at the path
  its orchestrating skill named; see `.claude/rules/agent-memory.md`)
- Agents MUST show drafts or summaries before requesting approval
- Multi-file changes require explicit approval for the full changeset
- No commits without user instruction
- A skipped or dismissed question is not an answer: act on nothing, re-ask in
  plain text and wait
- Started outside this file's folder? Warn first: hooks, deny rules and the
  ask-first mode load only when Claude Code starts here

See `docs/COLLABORATIVE-DESIGN-PRINCIPLE.md` for full protocol and examples.

> **First session?** Say "make me a game" (`/prototype`), or run `/start` to begin
> the guided onboarding flow.

## Coding Standards

@.claude/docs/coding-standards.md

## Context Management

Read `.claude/docs/context-management.md` on demand — it is a reference, not
session context. Two of its conventions are load-bearing and cited by name
elsewhere in the repo, so they are restated here rather than lost:

- **`production/session-state/active.md` is the session checkpoint.** The file is
  the memory, not the conversation. Read it first after any compaction, crash, or
  `/clear`.
- **Helpers in `.claude/scripts/` emit observations, never verdicts.** A script
  that scores or judges will eventually contradict a mode or override it cannot
  see. (Cited by `artifact-check.sh` and `adr-dep-graph.sh`.)
