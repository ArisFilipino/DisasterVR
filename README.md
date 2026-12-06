# DisasterVR (v0.7)

A virtual reality disaster preparedness and NPC rescue built in Unity with the Meta XR Interaction SDK.

---

## SECTION 1: v0.7 STATE

### Current Functionalities

- [x] **Earthquake & Aftershock Simulation**: Environmental tremors accompanied by SFX, with randomized aftershocks.
- [x] **Interactive Objects**: Hand/controller touch interaction to interact with scene objects with proper audio and visual feedback.
- [x] **NPC Callout & Follow Player**: NPC primitive in bathroom calls out for help until player locates them, and follows player.
- [x] **Smoke Visual Transition**: Visual smoke transition during earthquake.
- [x] **Player Guide UI**: A UI guides the player into what they need to do.
- [x] **Exit Triggers**: Player is brought back to the house when they try to leave prematurely. Exit is only successful when the NPC is following the player.

---

### Not Yet Implemented

- [ ] **NPC Refinement**: NPC asset.
- [ ] **NPC Panic Meter**: Panic Meter HUD on upper right of screen to show NPC's panic meter (max = faint).
- [ ] **NPC CPR**: CPR mechanic where when NPC faints, continuous CPR motion must be applied to wake up NPC.
- [ ] **Dynamic Hazards**: Hazards that appear while player tries to get through a level (e.g. falling debris).

---

## SECTION 2: FOR DEVELOPERS

### How to Commit Changes
1. **Pull `main` First:** Always pull the latest changes from the `main` branch (`git pull origin main`) before starting work to ensure your files are up to date.
2. **Verify & Organize Files:** Test your changes in Play Mode to confirm everything works properly without errors, and organize all new assets into their appropriate folders:
   - **Audio / SFX:** `Assets/Sounds`
   - **Prefabs:** `Assets/Prefabs`
   - **Materials:** `Assets/Materials`
   - **Scripts:** `Assets/Scripts`
3. **Use Your Personal Branch:** Commit and push your changes to the branch named after you rather than pushing directly to `main`.

---

## SECTION 3: FOR PLAYTESTERS

### How to Test Latest Build Before Submission
1. **Pull the Latest Build:** Pull the `main` branch (`git pull origin main`).
2. **Launch the Scene:** Open the project in Unity, open **`RoomScene2`**, and hit **Play**.
3. **Expected Functionalities:**
   - Earthquake simulation and accompanying SFX trigger properly.
   - NPC "Help, help!" call out SFX plays at random intervals and stops when player is in close proximity to NPC.
   - Interactable objects display hover/select highlights.
   - Interacting with objects (grabbing/dropping) plays SFX.
   - Doors open and close when touched with your hand/controller.
