# Mystery Train Game Skeleton

This setup gives you a full gameplay skeleton in one scene:

- player movement and room transitions
- interactable clues
- clue popup with image + close
- clue journal to review found clues
- accusation terminal to pick a murderer
- centralized game rules (minimum clues, key clues, win/lose)
- auto-bootstrap reference lookup with one-time setup warnings

## Scripts Added

- `PlayerController.cs` (updated input lock behavior)
- `ClueData.cs`
- `SuspectData.cs`
- `GameCaseConfig.cs`
- `IInteractable.cs`
- `PlayerInteractor.cs`
- `InteractionPromptUI.cs`
- `ClueInventory.cs`
- `CluePopupUI.cs`
- `ClueInteractable.cs`
- `ClueJournalItemView.cs`
- `ClueJournalUI.cs`
- `AccusationTerminal.cs`
- `AccusationSuspectItemView.cs`
- `AccusationUI.cs`
- `GameFlowManager.cs`
- `SceneAutoBootstrap.cs`

## Scene Wiring Checklist

1. **Managers**
   - Create `GameFlowManager` object and add `GameFlowManager` component.
   - Create `ClueInventory` object and add `ClueInventory` component.

2. **Player**
   - On player object, add `PlayerInteractor`.

3. **UI Canvas**
   - Add popup panel and wire to `CluePopupUI` fields.
   - Add journal panel and wire to `ClueJournalUI` fields.
   - Add accusation panel and wire to `AccusationUI` fields.
   - Add interaction prompt text and wire to `InteractionPromptUI`.
   - Add end panel and wire `endPanel`, `endTitle`, `endBody` in `GameFlowManager`.

   The system now auto-finds common references (`PlayerController`, `PlayerInteractor`, `CluePopupUI`, `AccusationUI`) if not assigned.
   You will also get one-time warning logs for missing required wiring.

4. **Data Assets**
   - Create clues: `Create -> Game -> Clue Data`
   - Create suspects: `Create -> Game -> Suspect Data`
   - Create case: `Create -> Game -> Case Config`
   - Assign suspects, murderer id, and clue requirements in case config.

5. **Clues in World**
   - Add collider to clue object.
   - Add `ClueInteractable`.
   - Assign `ClueData`.

6. **Accusation Cart**
   - Add `AccusationTerminal` to an object in that cart.
   - Assign your `AccusationUI` reference.

## Input Defaults

- Interact: `E`
- Toggle journal: `Tab`

## Note

This is a framework skeleton for rapid iteration. You can now focus on level design, clue writing, suspect logic, and art/audio polish.


