<!-- Markdown Docs: https://docs.github.com/en/get-started/writing-on-github/getting-started-with-writing-and-formatting-on-github/basic-writing-and-formatting-syntax -->
## Name: Xander Faison
### Module: 010

<!-- Repeat the below as needed-->
### Date: [11/30/2026

#### Goals for this Module
<!-- Example Template (include the brackets to make a checklist, fill them in with an "x" to check them off
- [ ] Goal 1
- [ ] Goal 2
- [ ] Goal 3
-->
- [x] Distinguish actor rule states from visible representations (sprites, 3D models, and armatures)
- [ ] Implement actor perception rules and finite state machine (FSM) behavior transitions
- [ ] Outline the digital-prototype presentation deck covering build evidence, revision rationale, and remaining risks pending goal
#### Progress
- **What I accomplished**:
  - Summarize completed tasks or progress made.
  > Analyzed how game actors separate underlying rule states from visual representations like sprites, models, and rigged armatures.
  >  <!--Your entry here or N/A if not applicable for this entry-->
- **Challenges faced**:
  - Describe blockers, bugs, or issues encountered.
  > Ensuring non-player actors rely
  strictly on permitted perception rules rather than omniscient coordinate data, and preventing them from getting stuck in pursuit states when sight is broken. <!--Your entry here or N/A if not applicable for this entry-->
- **Solutions**:
  - Detail how you addressed challenges or your thought process.
  > Implemented line-of-sight obstacle checks, stored last-observed positions in memory
  rather than tracking hidden locations, and added unseen-turn counters to transition cleanly back to patrol routes. <!--Your entry here or N/A if not applicable for this entry-->

#### Learnings
- Key insights, techniques, or concepts explored.
> Digital-Prototype Decks should remain separate from the physical-prototype record, explicitly distinguishing
implemented build evidence from untested plans and remaining risks.
> Sprites, 3D models, and hidden armatures communicate state to the player, while underlying rule facts govern permitted actions.
> Defined events trigger mode transitions, and remembered locations differ fundamentally from active line of sight. <!--Your entry here or N/A if not applicable for this entry-->

#### Free Thinking
- Brainstorm or reflect on design ideas, architecture patterns, or potential improvements.
>  Considered how separating behavior logic (FSM or behavior trees) from navigation data (grids or navmeshes) makes debugging much
easier—allowing visual overlays to display current modes, sight cones, and calculated routes independently of final character animations. <!--Your entry here or N/A if not applicable for this entry-->

#### Next Steps
- Tasks or experiments to focus on during the next session.
>  Draft the digital-prototype presentation deck using physical-prototype feedback and the Game Design Document (GDD),
and test an actor's FSM and pathfinding loop in the browser prototype ahead of the Module 14 Project Showcase. <!--Your entry here or N/A if not applicable for this entry-->
