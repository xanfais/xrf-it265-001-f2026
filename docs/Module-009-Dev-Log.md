<!-- Markdown Docs: https://docs.github.com/en/get-started/writing-on-github/getting-started-with-writing-and-formatting-on-github/basic-writing-and-formatting-syntax -->
## Name: Xander Faison
### Module: 009

<!-- Repeat the below as needed-->
### Date: [11/30/2026]

#### Goals for this Module
<!-- Example Template (include the brackets to make a checklist, fill them in with an "x" to check them off
- [ ] Goal 1
- [ ] Goal 2
- [ ] Goal 3
-->
- [x] Separate entity identity from changing properties, state, and visual presentation
- [ ] Implement readable control methods, layouts, framing, and interface overlays
- [ ] Design layered level data using tilemaps, parallax depth, and 2D geometry

#### Progress
- **What I accomplished**:
  - Summarize completed tasks or progress made.
  > Explored game problem domains, separating identity, properties, state, and behavior using entity-component-system (ECS) and composition concepts.
  > Analyzed spatial level design, comparing tilemaps, parallax motion layers, 3D meshes, and independent collision shapes.
  > Reviewed control mappings, screen layouts, and interface feedback mechanisms to support player decisions. <!--Your entry here or N/A if not applicable for this entry-->
- **Challenges faced**:
  - Describe blockers, bugs, or issues encountered.
  >  Keeping visual art and spatial collision rules properly aligned when they serve separate presentation and gameplay functions. <!--Your entry here or N/A if not applicable for this entry-->
- **Solutions**:
  - Detail how you addressed challenges or your thought process.
  > Maintained clear responsibility boundaries by separating art layers, collision masks, and gameplay states to ensure predictable interactions. <!--Your entry here or N/A if not applicable for this entry-->

#### Learnings
- Key insights, techniques, or concepts explored.
> Identity determines which individual thing an entity is, whereas state records its current condition and values.
> Visual presentation (such as painted doorways or lighting) must be verified against actual collision and state rules to avoid confusing the player. <!--Your entry here or N/A if not applicable for this entry-->

#### Free Thinking
- Brainstorm or reflect on design ideas, architecture patterns, or potential improvements.
>  N/A <!--Your entry here or N/A if not applicable for this entry-->

#### Next Steps
- Tasks or experiments to focus on during the next session.
>  Build a small browser prototype integrating tilemap collisions, custom colliders, and persistent HUD overlays to test these architectural concepts in practice. <!--Your entry here or N/A if not applicable for this entry-->
