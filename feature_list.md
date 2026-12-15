### Phase 1 Recap: Battlefield and Mobile Camera Foundation

Goal:

Create the first functional battlefield foundation for Damnation, including the procedural node board, mobile gesture input, and a bounded top-down camera.

Scripts Created / Edited:

- BattlefieldGenerator.cs
- BuildingNode.cs
- BuildingNodePreview.cs
- MobileInputReader.cs
- MobileCameraController2D.cs

Implemented:

- Added a procedurally generated 8x8 battlefield containing 64 building node tiles.
- Battlefield generation is controlled through configurable width and height values.
- Generated tiles are positioned as a centred square grid under a dedicated battlefield parent.
- Added visible spacing/outline treatment so individual node tiles remain distinguishable.
- Added a basic water background around the battlefield.
- Added BuildingNode as the data representation of a battlefield tile.
- Each BuildingNode stores:
  - Unique node ID
  - Row
  - Column
- Added BuildingNodePreview as the visual connection between a generated tile GameObject and its BuildingNode data.
- BattlefieldGenerator stores the connection from each BuildingNode to its generated GameObject.
- BuildingNodePreview exposes the connected BuildingNode, allowing future tile interactions to retrieve node data from the visual object.
- Added MobileInputReader as the central input-reading component.
- MobileInputReader supports:
  - Short one-finger taps
  - One-finger panning
  - Two-finger pinch zoom
  - Mouse click, drag, and scroll-wheel equivalents for Editor testing
- Tap recognition uses a maximum duration and a DPI-aware movement threshold.
- Input that begins over UI is ignored.
- Touches involving more than two fingers are ignored.
- After a pinch ends, the remaining finger is ignored until every finger is released, preventing accidental taps or camera movement.
- MobileInputReader publishes input through TapPerformed, PanPerformed, and ZoomPerformed events.
- Added MobileCameraController2D as a separate subscriber to mobile input events.
- Camera panning converts screen-pixel movement into world-space movement based on the current orthographic size.
- Camera movement follows mobile map-dragging behavior: the camera moves opposite the finger so the battlefield follows the drag.
- Camera zoom is focused around the midpoint of the pinch gesture instead of always using the centre of the screen.
- Camera zoom is limited to an orthographic size range of 8 to 33.
- Camera pan sensitivity is set to 4.
- Camera zoom speed is set to 75.
- Camera bounds are set from X -32 to 32 and Y -32 to 32.
- Camera clamping accounts for the current orthographic size and screen aspect ratio.
- When the visible camera area becomes larger than the battlefield on an axis, the camera is centred on that axis instead of allowing invalid movement.
- The camera starts at the maximum orthographic size of 33, presenting the complete battlefield and surrounding water.
- Final pan, zoom, gesture separation, and camera values were tested through Unity Remote on a mobile device.

Important Technical Note:

Phase 1 separates raw input, camera behavior, node data, and node visuals. MobileInputReader only recognizes gestures and publishes events; it does not move the camera or interact with battlefield nodes. MobileCameraController2D subscribes to the pan and zoom events and converts them into bounded world-space camera behavior. BuildingNode remains a non-MonoBehaviour data class, while BuildingNodePreview connects that data to its generated GameObject. This separation allows the same tap event and node connection to support start-node selection in Phase 2 without placing selection rules inside the input or camera scripts.

Scope Note:

This phase only establishes the functional greybox battlefield, node data foundation, mobile input reader, water background, and mobile camera controls. The current primitive tile and background visuals are intentional development placeholders. Final battlefield art, environmental polish, effects, and other presentation work are deferred. Start-node selection, two disabled starting lines, and their visual states are intentionally deferred to Phase 2.

Result:

Damnation now opens on a complete 64-node battlefield that can be inspected through mobile pan and pinch gestures. The camera provides both a full strategic overview and a bounded close view while preventing movement outside the playable battlefield. Every generated visual tile is connected to persistent node data, and the event-based input foundation is ready to support node selection in the next phase.

Phase 1 Verdict:

**Locked.** ✅ - 08.25.26

---

### Phase 2 Recap: Deployment-Line Rules and Starting-Node Selection

Goal:

Implement the first deployment interaction for Damnation: roll two unavailable battlefield lines, prevent deployment on their nodes, allow the player to choose a valid starting node, and confirm that choice through reusable UI.

Scripts Created / Edited:

- DeploymentSelection.cs
- NodeInteraction.cs
- BuildingNode.cs
- BuildingNodePreview.cs
- ConfirmationMenu.cs
- Notification.cs
- NotificationManager.cs
- BattlefieldGenerator.cs

Implemented:

- Added DeploymentSelection as the controller for the player deployment sequence.
- Deployment begins once and is protected from duplicate initialization through a deploymentStarted state.
- Added two independent random deployment-line rolls.
- Each roll first chooses between row and column and then selects a valid index for that line type.
- Both rolls are intentionally allowed to select the same line.
- DeploymentSelection evaluates the generated battlefield data and identifies every node belonging to either rolled line.
- Added deployment-blocked state to BuildingNode through BlockDeployment and UnblockDeployment operations.
- Blocked deployment nodes receive a distinct dark visual state through BuildingNodePreview.
- Blocked nodes remain interactive so tapping one can explain why it cannot be selected.
- Added NodeInteraction as the bridge between the mobile tap event and battlefield-node interaction.
- NodeInteraction converts the screen-space tap position into world space and uses a node LayerMask with Physics2D.OverlapPoint to identify the tapped tile.
- The tapped BuildingNodePreview is published through OnNodeTapped instead of placing deployment rules inside the input reader.
- DeploymentSelection rejects blocked nodes and publishes OnDeploymentBlocked when one is tapped.
- Valid nodes can be selected and receive a distinct highlighted visual state.
- Added a reusable ConfirmationMenu with configurable text and confirm/cancel callbacks.
- Cancelling selection restores the node's normal visual state and allows another node to be selected.
- Confirming selection stores the chosen BuildingNode as stable board data rather than storing only its visual GameObject.
- Confirmation clears the deployment-only blocked states and visual treatment so those nodes remain normal playable buildings after deployment.
- Confirmation-menu button listeners are removed after each decision so callbacks do not accumulate between uses.
- Added a reusable notification prefab controlled through Notification.
- Notifications use a CanvasGroup coroutine to fade in, remain visible, fade out, and report completion through OnNotificationFinished.
- Reusing a notification stops its previous coroutine and resets its text and alpha before starting a new lifetime.
- Added NotificationManager to subscribe to deployment-blocked events and display the corresponding player message.
- NotificationManager limits the display to three notification objects.
- Available notification objects are stored in a Queue for reuse instead of being repeatedly instantiated and destroyed.
- Active notifications are stored in an ordered List so the oldest notification can be found while any specific completed notification can be removed safely.
- When the three-notification limit is exceeded, the oldest active notification is immediately reused for the newest message.
- Reused notifications are moved to the first sibling position so the Vertical Layout Group presents them in the intended newest-first order.
- Completed notifications become transparent and return to the available pool while retaining their reserved layout space.
- The complete disabled-line, blocked-tap notification, valid selection, cancellation, confirmation, overflow, fade, and pooling flow was tested successfully.

Important Technical Note:

Phase 2 keeps input recognition, physical node detection, deployment rules, node state, presentation, confirmation UI, and notification lifetime in separate components. MobileInputReader continues to publish a generic tap position; NodeInteraction determines which visual node was tapped; DeploymentSelection decides whether the connected BuildingNode is legal; and the UI components only present the resulting request or warning. The notification system also separates active-object tracking from the available-object pool: the active List supports removal by exact object identity, while the available Queue only needs first-in/first-out reuse. Unity sibling order is updated separately because logical notification order does not automatically change the order used by a Vertical Layout Group.

Scope Note:

This phase only implements the player's initial deployment-line restrictions and confirmed starting-node choice. The two line rolls may produce the same line by design. Player-unit spawning, AI deployment, revealing other teams, hot-drop detection, combat, and normal movement turns are deferred to later phases. The current confirmation and notification visuals remain reusable development UI rather than final presentation art.

Result:

Damnation can now begin a deployment sequence, independently roll two unavailable rows or columns, communicate those restrictions visually, and reject blocked selections with pooled corner notifications. The player can select a valid node, cancel and choose again, or confirm it through a reusable confirmation panel. The resulting BuildingNode is preserved for Phase 3, while all deployment-only restrictions are removed from the battlefield after confirmation.

Phase 2 Verdict:

**Locked.** ✅ - 09.01.26

---

### Phase 3 Recap: Unit Foundation and Movement Orders

Goal:

Create the six player units, implement mobile group and individual unit selection, allow adjacent movement orders to be previewed and edited, and resolve the first player-only simultaneous movement turn.

Scripts Created / Edited:

* DeploymentSelection.cs
* BattlefieldGenerator.cs
* BuildingNodePreview.cs
* MatchManager.cs
* UnitManager.cs
* UnitCard.cs
* VerticalSwipeReader.cs
* CommandMenu.cs
* DecisionManager.cs
* DecisionMenu.cs
* TurnManager.cs

Implemented:

* Added six distinct player units that spawn on the starting building confirmed during Phase 2.
* Added MatchManager as the central registry for created units.
* Every registered unit receives:

  * A stable unique unit ID
  * A team ID
* Added UnitManager as the authoritative runtime component for each unit.
* Each unit stores:

  * Unit name
  * Unit ID
  * Team ID
  * Alive state
  * Current building
  * Previous building
  * Planned target building
  * Current and maximum Resistance
  * Current and maximum Strength
  * Current and maximum Agility
  * Current and maximum Intelligence
* Added clamped operations for changing Resistance, Strength, Agility, and Intelligence without exceeding their valid ranges.
* Added Agility as an additional unit stat for later combat turn-order logic.
* Added team-colour presentation for unit heads and bodies.
* Added separate Unit Slots and Preview Slots to every battlefield node.
* BuildingNodePreview separately tracks:

  * Units currently occupying the node
  * Units previewed as moving toward the node
  * Whether the node is occupied
  * Whether the node contains movement previews
  * Which team currently occupies it
  * Whether it is the original node of an active command
* Node occupant queries are encapsulated through BuildingNodePreview rather than exposing the slot hierarchy to the menus.
* Added a two-dimensional battlefield-node collection indexed directly by row and column.
* Added BattlefieldGenerator.GetNode to retrieve a BuildingNode through its board coordinates.
* Added UnitCard as a reusable visual representation of one unit inside selection menus.
* Unit cards display:

  * Unit name
  * Team-coloured icon
  * Resistance
  * Agility
  * Strength
  * Intelligence
  * Selected or unselected background state
* Added CommandMenu for selecting units from a friendly occupied node.
* CommandMenu opens only when a player-controlled occupied node is tapped.
* Between one and six active unit cards are populated from the units occupying that node.
* Every displayed unit begins selected.
* Individual cards can be tapped to include or exclude units from the command.
* Hidden card slots are ignored so stale units cannot enter later selections.
* Confirmed selections are cleared and rebuilt for every command.
* Empty unit selections cannot be confirmed.
* Card event subscriptions are removed whenever the menu closes.
* Added VerticalSwipeReader as a reusable UI gesture component.
* The swipe reader:

  * Tracks one active pointer
  * Moves the panel vertically with the pointer
  * Converts screen-pixel movement through the Canvas scale factor
  * Limits maximum panel travel
  * Rejects horizontally dominant gestures
  * Uses a panel-height percentage as its confirmation threshold
  * Resets the panel before publishing an event
  * Recovers safely if the panel is disabled during a drag
* Swiping CommandMenu upward confirms the selected unit group.
* Swiping CommandMenu downward closes it without creating a command.
* Added DecisionManager to control destination selection after CommandMenu confirmation.
* DecisionManager copies the confirmed unit group into its own active selection.
* Orthogonally adjacent nodes are found through their row and column coordinates.
* Board-edge checks prevent coordinates outside the battlefield from being requested.
* Legal adjacent destinations are highlighted green.
* Only highlighted adjacent nodes can receive the active movement decision.
* A red cross allows the active destination-selection attempt to be cancelled.
* Cancelling destination selection restores neighbour colours and clears the active decision state.
* Confirming a destination assigns that BuildingNode as the selected units' planned target.
* Neighbour collections, selected-unit collections, highlights, and the red-cross state are reset after every completed or cancelled decision.
* Assigning a movement order does not immediately change the unit's authoritative current building.
* The ordered unit is temporarily removed from the source node's commandable occupant collection.
* Its source representation becomes white to communicate that it has already received an order.
* A separate ghost representation appears in the corresponding Preview Slot on the target node.
* Target nodes retain references to the units represented by their ghosts.
* Added DecisionMenu for inspecting and editing units ordered toward a previewed target node.
* DecisionMenu displays the units whose planned target is the tapped node.
* Units remain selected by default, representing orders that will be kept.
* Deselecting a card marks that unit's order for cancellation.
* Swiping upward applies the cancellations to the deselected units.
* Swiping downward closes DecisionMenu without applying its temporary card changes.
* Cancelling a unit's order:

  * Clears its target building
  * Removes its target ghost
  * Returns it to its original node's occupant collection and visual slots
  * Restores its team colour
* Added TurnManager as the initial turn-resolution spine.
* Ending the turn advances the turn counter and publishes the turn-ended event.
* Every UnitManager subscribes to the turn-ended event.
* Units without movement orders remain at their current buildings.
* Units with movement orders:

  * Remove their target ghosts
  * Move their actual visual objects into the destination Unit Slots
  * Store their old current building as their previous building
  * Promote the planned target to their current building
  * Clear the resolved target reference
* Original-node command markers are cleared during turn resolution so they do not persist into later turns.
* All player movement orders are planned before the turn ends and resolve from the same turn-ended signal.
* The complete spawning, card selection, swipe confirmation, adjacent highlighting, ghost preview, order cancellation, red-cross cancellation, and turn-resolution flow was tested successfully.

Important Technical Note:

Phase 3 maintains a distinction between actual unit location and planned movement. UnitManager.currentNode remains the authoritative location throughout planning, while targetNode stores the proposed destination and BuildingNodePreview presents that proposal through separate Preview Slots and preview-unit collections. The actual unit only changes buildings when TurnManager publishes the turn-ended event. CommandMenu handles source-unit selection, DecisionManager handles legal destination selection, and DecisionMenu handles editing orders already represented on target nodes. This prevents UI selection and ghost visuals from becoming the authoritative gameplay state.

Scope Note:

This phase implements the first player-only movement loop. AI teams, hidden information, building ownership, capture, encounters, combat, hot-drops, retreat, regeneration, zone damage, permanent progression, and final presentation remain deferred. The current slot-pointer implementation is accepted for the tested Phase 3 command flow. Validation that prevents unsupported future `MoveUnitHere` call patterns, generalized slot compaction, and more complex occupied-destination behavior will be added when those movement and encounter cases enter the playthrough. The current unit, ghost, card, and menu visuals remain functional development placeholders.

Result:

Damnation now supports a complete player movement turn. Six registered units spawn at the confirmed deployment node, can be selected together or divided into subsets through a mobile swipe menu, can receive legal adjacent movement orders, and display those orders as target-node ghosts without prematurely changing their actual locations. Planned orders can be inspected and cancelled before the turn ends, while turn confirmation resolves the remaining orders, updates unit locations, removes their previews, clears temporary decision state, and prepares the battlefield for the next planning turn.

Phase 3 Verdict:

**Locked.** ✅ - 09.17.26

---

### Phases 4–5 Recap: Shrinking Zone and Match-State Presentation

Goal:

Implement Damnation's complete turn-driven shrinking-zone system and provide the player with clear visual feedback for turn progression, zone stages, impending shrinkage, unsafe battlefield nodes, and important match-state transitions.

Scripts Created / Edited:

* TurnManager.cs
* TurnOrchestrator.cs
* ZoneManager.cs
* ZoneBuilder.cs
* NodeSafety.cs
* UnitManager.cs
* MatchManager.cs
* BuildingNodePreview.cs
* HUDManager.cs
* MessageMenu.cs
* TapOrchestrator.cs
* NodeInteraction.cs

Implemented:

* Expanded the turn system into an explicitly ordered turn-resolution pipeline.
* Added TurnOrchestrator as the central coordinator for turn-end operations.
* Every completed turn now resolves systems in the following order:

  * Confirm planned unit movement
  * Apply zone damage to units
  * Advance the zone stage or shrinking process
  * Refresh the HUD
* This ordering ensures units first arrive at their authoritative destination, then receive damage according to that destination, before the zone advances and the player-facing HUD is updated.
* Added ZoneManager as the gameplay controller for zone timing, stage progression, damage, countdowns, and shrinking state.
* Added five successive zone stages.
* New zone borders are generated when turns 1, 9, 16, 22, and 28 begin.
* Zone shrinking begins on turns 5, 12, 18, 24, and 30.
* Each shrinking sequence advances through four turn-based steps.
* The five shrinking sequences therefore occur across:

  * Turns 5–8
  * Turns 12–15
  * Turns 18–21
  * Turns 24–27
  * Turns 30–33
* ZoneManager exposes the current zone stage, current shrinking state, stage countdown, shrinking countdown, shrinking-bar progress, and active zone damage.
* Zone damage increases with the stage, beginning at one damage during Stage 1 and reaching five damage during Stage 5.
* Final-stage countdown and fill calculations are handled separately so the last shrink can complete correctly despite there being no subsequent zone stage.
* Added ZoneBuilder as the visual and physical constructor for the shrinking zone.
* The zone uses four independently positioned border objects:

  * Left border
  * Right border
  * Top border
  * Bottom border
* The damaging zone uses four corresponding coloured outer objects that grow inward from the battlefield edges.
* ZoneBuilder stores an initial half-extent of 32 and successive target half-extents of 24, 20, 16, 12, and 8.
* Each new target zone receives a randomized focus within its permitted range.
* Every newly calculated boundary is clamped against the current boundary so the safe region can only become smaller and can never expand outward.
* The four independently clamped boundaries allow the safe regions to remain nested without requiring every stage to form a perfect square.
* At the beginning of each shrinking sequence, ZoneBuilder calculates the distance between every damaging edge and its corresponding target border.
* Each distance is divided into four equal chunks.
* On every shrinking turn, the damaging edge's position and scale advance by one chunk toward its target border.
* Added NodeSafety to every battlefield node.
* NodeSafety detects contact with colliders belonging to the damaging zone.
* Once touched by the zone, a node permanently changes from safe to unsafe.
* Permanent unsafe state is valid because the zone only contracts and never releases previously consumed territory.
* Unsafe nodes receive a dark-red danger colour.
* BuildingNodePreview stores the danger colour as the node's new base colour.
* Temporary command, selection, and neighbour highlights can therefore still override an unsafe node, while ResetColor correctly returns it to red afterward.
* Nodes are coloured according to the same collider interaction that determines gameplay damage, ensuring visual warnings and mechanical danger cannot disagree.
* UnitManager checks the safety state of its authoritative current node during the zone-damage phase.
* Units on unsafe nodes lose Resistance equal to the current zone damage.
* Resistance remains clamped between zero and its maximum value.
* Units reaching zero Resistance are marked dead before publishing their death event.
* Dead units are removed from their node's occupant collection.
* Nodes that lose their final occupant clear their occupied state and occupying-team value.
* MatchManager removes dead units from the central registered-unit collection.
* The dead unit's GameObject is destroyed after its gameplay state and registrations have been cleaned up.
* Added continuous zone information to HUDManager.
* The HUD now displays:

  * Current turn
  * Current zone stage
  * Turns remaining before shrinking begins
  * Turns remaining during active shrinking
  * A fill bar representing progress through the current four-step shrink
* The turn-confirmation button remains hidden during Turn 0 and becomes available once normal match turns begin.
* HUD updates occur after zone processing so every displayed value represents the newly established turn state.
* Added MessageMenu as a reusable blocking match-state panel.
* MessageMenu uses one persistent panel rather than repeatedly instantiating and destroying message objects.
* The panel remains visible until the player deliberately taps the screen.
* MatchManager uses MessageMenu to announce the beginning of the battle and request the player's deployment location.
* ZoneManager uses MessageMenu to announce:

  * The beginning of each zone stage
  * The number of turns before the next shrink
  * The beginning of every shrinking sequence
* Added TapOrchestrator between MobileInputReader and battlefield-node interaction.
* TapOrchestrator distinguishes between mutually exclusive UI and battlefield tap ownership.
* When a tap begins while MessageMenu is open, the orchestrator snapshots that state, publishes the UI-dismissal event, and immediately returns.
* The same tap therefore cannot both close MessageMenu and interact with the battlefield behind it.
* When no blocking message is open, the tap is forwarded to NodeInteraction for normal node detection.
* NodeInteraction now receives permitted battlefield taps from TapOrchestrator instead of subscribing directly to the raw tap event.
* This establishes the reusable rule that one physical tap receives one owner and performs one action.
* The complete zone-stage, border-generation, four-step shrinking, collider-warning, escalating-damage, unit-death, HUD-countdown, stage-message, tap-dismissal, and input-blocking flow was tested successfully.

Important Technical Note:

Phases 4–5 introduce two different forms of orchestration. TurnOrchestrator represents an ordered pipeline in which every phase must run: movement resolves first, zone damage evaluates the resulting unit locations, the zone then advances, and the HUD finally reads the completed state. TapOrchestrator instead represents exclusive input routing: it snapshots whether blocking UI owns the tap, sends the tap to that owner, and returns before any lower-priority battlefield action can occur. In short, one turn executes every ordered phase, while one tap receives exactly one owner. This prevents both event-subscription order from changing turn results and a dismissed message from producing a Same-Tap Cascade on the node behind it.

Scope Note:

These phases implement the complete player-facing shrinking-zone loop for the current single-player-unit foundation. The generated safe areas are intentionally allowed to become nested axis-aligned rectangles rather than being forced into perfect squares. Because the zone only contracts, unsafe-node state is intentionally irreversible during a match. AI teams, fog of war, enemy deployment, hot-drops, encounters, combat rounds, retreat, building capture, regeneration, scoring, match completion, permanent nation progression, and sacrifice systems remain deferred to later phases. MessageMenu currently supports the match-state transitions required by the existing playthrough; queuing multiple simultaneous announcements can be added if future systems begin publishing several blocking messages during the same state change. Zone borders, danger overlays, HUD elements, and message-panel visuals remain functional development presentation rather than final art, animation, audio, or effects.

Result:

Damnation now contains a complete environmental-pressure loop. After deployment, the match enters Turn 1, displays the first future safe-zone boundary, counts down toward each shrink, advances four damaging edges inward over successive turns, warns the player exactly which nodes have become unsafe, and applies increasingly severe Resistance damage to units left outside the safe region. Units killed by the zone are removed cleanly from their nodes and the match registry. The HUD continuously communicates turn, stage, countdown, and shrinking progress, while blocking match-state messages announce battle start, new stages, and active shrinking without allowing their dismissal taps to affect the battlefield. The zone backend and its required player feedback now function as one complete tested system.

Phases 4–5 Verdict:

**Locked.** ✅ - 09.28.26

---

### Phase 6 Recap: AI Teams Initialization

Goal:

Create the three AI teams and their unit rosters at match start, while preserving the existing player deployment and turn flow.

Scripts Created / Edited:

- MatchManager.cs
- AITeam.cs
- UnitManager.cs
- DeploymentSelection.cs

Implemented:

- MatchManager creates three AI teams with team IDs 1, 2, and 3. The player remains team 0.
- Each AITeam creates six UnitManager instances and keeps its own unit roster.
- MatchManager registers all 18 AI units in its central unit collection and assigns each a unique unit ID and team ID.
- MatchManager initializes every AI team before starting deployment. This ensures the teams receive the deployment-rule event.
- Each AI team randomly selects a starting node outside the two blocked deployment lines.
- MatchManager records each AI unit’s selected node and assigns it to the unit.
- UnitManager subscribes and unsubscribes from turn events regardless of its initial team ID. Its current movement-confirmation and zone-damage handlers return for AI units, keeping those player-only operations from acting on AI units during this phase.

Important Technical Note:

AI units now have preliminary starting-node data, but they are not added to BuildingNodePreview’s occupant slots and do not yet participate in movement or zone damage. Phase 8 must connect AI deployment to the full battlefield state and establish one authoritative way to maintain unit locations as AI units begin moving.

Scope Note:

This phase establishes AI team identities, rosters, registration, and preliminary starting positions. Win conditions, points, complete AI deployment, information available to AI teams, movement decisions, and team separation remain deferred to Phases 7–10.

Result:

Damnation now initializes four team IDs and registers six units per team once the player deploys. The three AI teams are created before deployment rules are applied, while the existing player turn flow remains separate from unfinished AI behavior.

Phase 6 Verdict:

**Locked.** ✅ - 10.12.26

---

### Phase 7 Recap: Win Conditions and Points System

Goal:

Establish building ownership, territory points, elimination order, survival placement, and the score that determines the yearly winner.

Scripts Created / Edited:

- BuildingNode.cs
- BuildingNodePreview.cs
- OwnershipChecker.cs
- MatchManager.cs
- EncountersManager.cs
- TurnOrchestrator.cs
- HUDManager.cs
- UnitManager.cs

Implemented:

- Building ownership is stored on the authoritative BuildingNode. An owned building remains owned when its units leave.
- OwnershipChecker claims occupied buildings during the ownership step and recounts every team's owned buildings. Each owned building contributes one territory point; points are counted from current ownership rather than accumulated each turn.
- The ownership toggle displays player-owned buildings and enemy-owned buildings included in the player's known-node list. Its flags are separate from ordinary movement and zone colours.
- The current encounter pipeline registers attackers separately from a node's occupants. After the encounter resolves, MoveWinner removes losing units and places the winning attackers. CheckOwners then runs on the resulting occupancy.
- MatchManager tracks living units per nation and assigns survival placements from fourth to first as nations are eliminated.
- If the player is eliminated, the remaining AI nations are ranked by surviving-unit count. Equal counts are ordered randomly. If all AI nations are eliminated first, the player receives first survival placement.
- Placement bonuses are 5, 2, 1, and 0 points for first through fourth. At match end, each nation's final score is its placement bonus plus the buildings it owns.
- The highest final score determines the yearly winner, regardless of survival placement. The scoring logic also detects when two or more nations share the highest score and announces a tied year with no winner.
- TurnOrchestrator stops later turn stages when the match becomes endable. It refreshes ownership, territory counts, and the HUD before requesting final scoring. Later orchestration calls return once the match has ended.
- MatchManager guards final scoring against a repeated end call. A basic message announces the winner or a tie.

Important Technical Note:

CheckOwners uses the first occupant because the current movement and encounter pipeline keeps attackers pending outside the node's occupant list until an encounter has a winner. This assumption must be reviewed when Phase 8 integrates shared deployment buildings and hot drops. The known-node list is an initial visibility gate; timestamped ownership observations and rules for stale information belong to the later knowledge system.

Scope Note:

Encounter winners are temporary random outcomes while combat is deferred. Equal surviving-unit counts currently use Unity's random source; seeded replay remains future work. Phase 7 calculates scores and displays a basic winner-or-tie message, but does not yet retain a complete immutable yearly result, display a detailed four-nation results screen, or apply progression and sacrifices. In the agreed tie rule, nations tied for the highest final score will be exempt from sacrifice; that consequence will be implemented with the later year-management layer. Full AI deployment, AI zone-damage integration, and nation-specific information remain later work.

Result:

Damnation now has a working ownership and territory foundation, survival placements, final-score calculation, and a match-end decision. Territory can outweigh the survival bonus, and a shared highest score produces a year without a winner.

Phase 7 Verdict:

**Locked.** ✅ - 10.20.26

---

### Phase 8 Recap: AI Deployment and Knowledge Foundation

Goal:

Complete legal AI deployment, reveal the committed starting positions, and establish separate knowledge for each AI team before strategic decisions begin.

Scripts Created / Edited:

- AITeam.cs
- KnowledgeSource.cs
- DeploymentPositions.cs
- DeploymentSelection.cs
- MatchManager.cs
- BuildingNodePreview.cs
- TurnOrchestrator.cs
- UnitManager.cs
- ZoneBuilder.cs
- OwnershipChecker.cs

Implemented:

- Each AI team independently selects one random building from those permitted by the two deployment-line restrictions. A selection does not reserve the building, so multiple teams can drop together.
- MatchManager records every team's confirmed starting building. AI selections remain hidden from the player until the player confirms deployment.
- All AI units enter authoritative node occupancy when their deployment is uncontested. Units arriving at an occupied building are registered as pending encounter attackers instead.
- Player units dropping onto an AI-occupied building also register for the encounter. Hot-drop units avoid a second registration during turn confirmation.
- The existing temporary encounter resolver determines the winner. Winning player units enter node occupancy correctly and clear their pending hot-drop target; losing units are removed through the established death flow.
- DeploymentPositions displays colored unit-count badges on enemy starting buildings. Two or three AI teams sharing a building receive separate numbers on the same badge.
- Deployment badges disappear at the next turn transition. A badge on a building won by the player disappears as soon as that encounter resolves.
- Each AI team records the other teams' revealed starting buildings as position observations containing team ID, building ID, starting unit count, observation turn, and source.
- Deployment sightings do not create enemy ownership observations. They remain historical records rather than references to the enemy's live location.
- AITeam maintains separate collections for its claimed buildings, enemy-position observations, enemy-territory observations, and unit snapshots. Observation types support unknown identity or count and mark superseded position or territory information where appropriate.
- OwnershipChecker updates each AI team's exact claimed-building list after encounter resolution and ownership checks, including removal when another team takes one of its buildings.
- AI units now receive zone damage according to the safety of their authoritative current node, using the same unit damage and elimination flow as player units.
- ZoneBuilder exposes whether a future safe area has been revealed and whether a building lies inside its revealed borders. Node safety, zone state, and team territory points are available for later AI decisions.

Important Technical Note:

Shared drops keep attackers outside settled node occupancy until the encounter has a winner. The existing random encounter winner remains a temporary prototype rule while combat is deferred. The deployment-position badges are a short-lived player display; an AI's turn-stamped deployment observation is a separate historical knowledge record and does not silently follow later hidden movement.

Scope Note:

This phase establishes deployment and knowledge storage. Intelligence detection rolls and detailed encounter observations are not yet connected, although their observation methods are prepared. Selecting the latest relevant observation, combining public zone and score information with knowledge, deriving relative information for candidate moves, and choosing AI movement belong to Phase 9. Team separation belongs to Phase 10. The player ownership overlay still needs a later historical-knowledge presentation pass; a known node must not reveal a hidden ownership change through its live owner.

Result:

All four teams can commit starting buildings, shared drops enter the encounter flow, and the player sees the revealed AI starting positions. AI units participate in zone damage and each AI retains its own deployment sightings and claimed territory. The information foundation is ready for decision logic without making hidden enemy movement automatically visible.

Phase 8 Verdict:

**Locked.** ✅ - 11.03.26

---

### Phase 9 Recap: AI Neighbouring-Node Selection

Goal:

Let each active AI nation choose probabilistically between holding and moving its whole squad to a legal neighbouring building, using information that nation is allowed to know.

Scripts Created / Edited:

- AITeam.cs
- BattlefieldGenerator.cs
- BuildingNodePreview.cs
- UnitManager.cs
- TurnOrchestrator.cs
- MatchManager.cs
- EncountersManager.cs

Implemented:

- BattlefieldGenerator supplies orthogonally adjacent buildings, giving each AI its current building and legal neighbours as movement candidates.
- Each active AI makes one destination choice for its surviving squad. Choosing its current building issues no movement order; eliminated teams issue no order.
- Candidate weights account for current node safety, the revealed future safe area, the AI's own claimed buildings, remembered enemy ownership, and the count and age of remembered enemy positions.
- Historical enemy observations are read from the AI's own knowledge. Hidden live enemy positions, other teams' territory totals, and unconfirmed orders are not used.
- Candidate scores are clamped to positive final weights and sampled with a weighted random roll, so stronger choices are more likely without becoming mandatory.
- MatchManager initializes Unity's random source from an inspector-set match seed before deployment and logs that seed.
- Decision logs include each candidate's safety, points, and enemy components, its final clamped weight, the roll and total weight, and the selected building.
- TurnOrchestrator obtains all AI orders before MatchManager examines player and AI destinations. Contested destinations enter the existing temporary encounter resolver; uncontested units move through their established unit operations.
- Ownership, territory points, zone damage, and match-end checks remain in the central turn sequence after movement and encounter resolution.

Important Technical Note:

The seed controls Unity's shared random sequence. Repeating a match requires the same seed, player actions, and sequence of events that consume randomness. The movement decision uses each AI's latest unsuperseded observations for a candidate; deployment sightings remain historical rather than tracking hidden movement.

Scope Note:

AI nations cannot compare their current territory ranking because opponents' territory totals are hidden. Evaluating the next turn's movement routes is deferred to Phase 10. Teams remain together in Phase 9; splitting and regrouping belong to Phase 10. Intelligence rolls and detailed encounter observations are still awaiting their later integration. Encounter winners remain temporary random outcomes until combat is implemented. Unity behaviour testing remains scheduled for the end of the hand.

Result:

All active AI nations can make weighted, information-limited whole-squad movement decisions before the shared resolution step. The match seed and candidate logs make those decisions inspectable and repeatable under the same sequence of inputs.

Phase 9 Verdict:

**Locked.** ✅ - 11.10.26

---

### Hand 2 V1 Recap: Whole-Squad Strategic Movement

Goal:

Complete V1 strategic movement with every surviving warrior of a nation traveling as one group. Phase 10 team separation remains deferred.

Scripts Created / Edited:

- CommandMenu.cs
- DecisionMenu.cs
- DecisionManager.cs

Implemented:

- Player commands include every displayed surviving unit instead of selecting individual strategic movers.
- A group with an existing target must cancel that order before choosing another destination.
- A second decision cannot start while destination selection is already active.
- Cancelling a preview clears the whole group's target, including when the destination contains enemy units.
- With no target, the group holds. AI nations continue using their Phase 9 whole-squad movement choices.
- Unity checks passed for shared movement, cancellation and hold, cancellation followed by a new destination, duplicate-start prevention, and cancellation from an enemy-occupied target.

Important Technical Note:

The player interface prevents repeated target assignment through the existing preview-slot system. Future systems that set targets directly must preserve one active preview per unit.

Scope Note:

Phases 6–9 retain their documented prototype boundaries. The random encounter winner remains temporary until combat replaces it. Strategic splitting and regrouping from Phase 10 remain post-V1.

Result:

All four nations use one strategic traveling group each in V1, while individual warriors remain distinct for combat and progression.

Hand 2 V1 Verdict:

**Closed for V1. Phase 10 deferred.** ✅ - 11.16.26

---

### Phase 11 Recap: Encounter Queue and Board Resolution

Goal:

Resolve contested hot drops and movement destinations before the board advances, using temporary encounter outcomes while combat is deferred.

Scripts Created / Edited:

- AITeam.cs
- DeploymentSelection.cs
- DeploymentPositions.cs
- DecisionMenu.cs
- EncountersManager.cs
- MatchManager.cs
- TurnOrchestrator.cs
- UnitManager.cs
- OwnershipChecker.cs

Implemented:

- Shared deployment buildings and contested movement destinations register encounters by building and participating nation.
- Encounters resolve in queue order with a temporary random winner. Losing units are removed before surviving units move into authoritative occupancy.
- All encounters registered for the turn resolve before ownership, territory points, and final scoring, including when an earlier encounter eliminates the player.
- Uncontested units and encounter winners complete their movement after the queue empties. Turn 0 then advances to Turn 1; later turns resume the ordered board sequence.
- Player deployment and movement remove destination ghosts and clear resolved targets. Initial AI placement runs once and clears its target.
- Deployment badges show AI starting positions. AI-only hot-drop outcomes do not alter those historical badges, while a player-won hot drop suppresses the badge on that building.
- Encounters, movement, and hot drops were checked in Unity.

Important Technical Note:

The encounter roll uses the match's seeded Unity random sequence. Winners retain their existing destination orders; encounter resolution removes losers, and movement commits the survivors after the queue is empty.

Scope Note:

Random winners remain a temporary board-integration rule until combat is connected. The full encounter pause, encounter steps, player encounter selection, Battle results, and retreat chains remain under the Hand 3 plan. Phase 10 team separation remains deferred from V1.

Result:

Hot drops and contested movement now finish through the encounter queue, after which occupancy, ownership, points, and match results reflect the completed turn.

Phase 11 Verdict:

**Locked.** ✅ - 11.17.26

---

### Phase 12 Recap: Player Battles, Turn Order, Sword, and Hammer

Goal:

Play encounters involving the player on a separate battlefield, with individual warrior turns and working Sword and Hammer attacks.

Scripts Created / Edited:

- EncountersManager.cs
- BattleManager.cs
- WarriorManager.cs
- WarriorInteraction.cs
- AIWarrior.cs
- Sword.cs
- Hammer.cs
- AttackMode.cs
- AttackState.cs
- CombatDirections.cs
- HitType.cs
- OrderRoulette.cs
- OrderCard.cs
- BattleHUD.cs
- HitEffect.cs
- MobileCameraController2D.cs
- TapOrchestrator.cs
- HUDManager.cs
- MatchManager.cs
- UnitManager.cs
- UnitCard.cs
- BuildingNodePreview.cs
- DeploymentPositions.cs

Implemented:

- An encounter involving the player pauses board resolution and opens a separate Battle. AI-only encounters continue to receive temporary random winners.
- Battle creates one Warrior for each participating unit, carrying over its identity, nation, name, current Resistance, Strength, Agility, and armor. The camera moves between the battlefield overview and a selected target, then returns to the board when Battle ends.
- Agility determines each warrior’s first and later activation times. The earliest living warrior acts next, with equal times chosen uniformly through the match’s seeded random sequence.
- The horizontal roulette displays previous, current, and upcoming warriors. It updates as turns pass and removes eliminated warriors from the visible order.
- On a player activation, Sword and Hammer allow enemy-warrior selection, direction choices, and cancellation. AI warriors currently choose weapons, targets, attack directions, and defenses at random; the player receives direction controls when defending.
- Sword applies the established miss, normal-hit, and critical-hit outcomes. A critical deals 1.2× normal damage and can continue the exchange on the same target, up to three hits in one activation.
- Hammer attacks and defenses use Left, Center, and Right. Matching choices hit for 0.4× normal Strength-scaled Sword damage; the target’s existing armor reduces that hit before one armor pip breaks. Armor cannot fall below zero.
- Player and AI attacks use the same damage calculation: Sword raw damage is `7 + 0.7 × Strength`, with each remaining armor pip reducing weapon-hit damage by 16%.
- Results show damage, misses, critical hits, defender directions, and armor changes. Brief flashes and the Sword critical counter make exchanges visible before the roulette advances.
- At Battle’s end, remaining Resistance and armor return to the corresponding board units, eliminated units are removed, and the encounter sequence continues.
- Sword, Hammer, and player defense interactions were checked in Unity.

Important Technical Note:

Battle uses Unity’s random source initialized from the match seed. Repeating its random outcomes requires the same seed and sequence of choices and random-consuming events. Warriors are temporary Battle objects; their corresponding units retain the board state after results are applied.

Scope Note:

This lock covers the playable Sword-and-Hammer Battle. AI-only encounters still use temporary random winners, and AI choices inside player Battles are random. Flail, Bow, Bleeding, retreat, timed decisions, Battle summaries, full combat AI, and the remaining full-design Battle requirements are still open.

Result:

Player-involved encounters can now play through individual warrior turns and melee exchanges before returning their results to the board sequence.

Phase 12 Verdict:

**Locked.** ✅ - 12.15.26