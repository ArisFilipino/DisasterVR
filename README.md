# DisasterVR (v0.2)

A virtual reality disaster preparedness and NPC rescue built in Unity with the Meta XR Interaction SDK.

---

## SECTION 1: v0.2 STATE

### Current Functionalities

- [x] **Earthquake Simulation:** Environmental tremors accompanied by earthquake sound effects.
- [x] **Interactive Doors:** Hand/controller touch interaction to open and close doors.
- [x] **Living Room Prop Interaction:** Interactable objects in the living room with hover and select highlights.
- [x] **Interaction SFX:** Sound effects triggered when grabbing, dropping, and interacting with objects.

---

### Not Yet Implemented

- [ ] **NPC Integration & States:** Callout, follow player, panic, injured, and healed behaviors.
- [ ] **NPC Callout Audio:** Voice lines and audio cues for NPC states.
- [ ] **Scene Destruction:** Structural and environmental damage triggered upon earthquake impact.
- [ ] **Radial UI Menu:** In-VR radial menu for player actions and tools.
- [ ] **Dynamic Hazards:** Hazards that appear while player tries to get through a level (e.g. falling debris).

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
1. **Pull the Latest Build:** Switch to and pull the `Pat` branch (`git checkout Pat && git pull origin Pat`).
2. **Launch the Scene:** Open the project in Unity, open **`RoomScene2`**, and hit **Play**.
3. **Expected Functionalities:**
   - Earthquake simulation and accompanying SFX trigger properly.
   - Interactable objects display hover/select highlights.
   - Interacting with objects (grabbing/dropping) plays SFX.
   - Doors open and close when touched with your hand/controller.
