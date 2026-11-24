## Name: Xander Faison
### Module: 08

<!-- Repeat the below as needed-->
### Date: [11/23/2026]

#### Goals for this Module
<!-- Example Template (include the brackets to make a checklist, fill them in with an "x" to check them off
- [ ] Goal 1
- [ ] Goal 2
- [ ] Goal 3
-->
- [x] Understand responsibilities, data flow, and the game loop in a small game
- [x] Identify engine services, rendering costs, and action mapping
- [x] Distinguish hard vs. soft architecture and data-driven design
- [ ] Compare engine web-export options and execute an early smoke test

#### Progress
- **What I accomplished**:
  - Summarize completed tasks or progress made.
  > Reviewed core game responsibilities (Input, Rules, State, Presentation, Persistence) and how a game loop drives updates.
  > Studied cohesion, coupling, interfaces, and how the five SOLID principles apply to game design.
  > Explored engine rendering features, simulation services (collision, physics, navigation), asset pipelines, and editor tools.
  > Compared engine browser-export paths (Godot, Unity, Phaser, GDevelop, etc.) and learned how to verify a build with a smoke test. <!--Your entry here or N/A if not applicable for this entry-->
- **Challenges faced**:
  - Describe blockers, bugs, or issues encountered.
  >  Distinguishing between hard architecture (platform/engine services) and soft architecture (game rules and configurable behavior).
  >  Understanding platform limitations for web builds (such as Godot C# constraints or Compatibility rendering). <!--Your entry here or N/A if not applicable for this entry-->
- **Solutions**:
  - Detail how you addressed challenges or your thought process.
  > Used the book's analogies (restaurant tasks for SOLID principles) to clarify module separation.
  > Consulted official tool documentation and utilized browser Console/Network panels to troubleshoot asset paths and input focus. <!--Your entry here or N/A if not applicable for this entry-->

#### Learnings
- Key insights, techniques, or concepts explored.
> Architecture is the organization of a program's parts, data, and interactions; keeping one single source of truth prevents conflicting copies of game state.
> A working editor preview does not guarantee that a hosted web build works;
early smoke testing is essential for verifying input, relative paths, and browser delivery. <!--Your entry here or N/A if not applicable for this entry-->

#### Free Thinking
- Brainstorm or reflect on design ideas, architecture patterns, or potential improvements.
>  Evaluating whether a lightweight browser-native framework or a visual editor best fits a specific project's workflow and performance constraints. <!--Your entry here or N/A if not applicable for this entry-->

#### Next Steps
- Tasks or experiments to focus on during the next session.
>  Set up a small smoke test project featuring input, a visible state change, and a hosted web build to validate the player path early. <!--Your entry here or N/A if not applicable for this entry-->
