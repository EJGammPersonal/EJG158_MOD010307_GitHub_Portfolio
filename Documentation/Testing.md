# Testing and Debugging

This document records representative evidence of testing and debugging across the microgame collection.

Testing should focus on meaningful risks, behaviours and edge cases rather than producing a large generic checklist.

## Testing Overview

| Microgame / System | Test Focus | Technique Used | Result |
|---|---|---|---|
| RCPlaneGame | Debug Logging | Debug.Log | Debug.Logs used when experimenting with new Voids and overhauling features alongside Breakpoints to find how the game was processing the speedController Slider |
| ClawMachineGame | Debug Logging | Debug.Log | Logs used in the 2D Variation of the Game to tests when collision was made with Game Objects|
| SlotMachineGame | Debug Logging | Debug.Log | Logging used to find when the Slot had been pulled, the results had been sent and used to find where the Script had stopped |
| RussianRoulette | Debug Logging | Debug.Log | Debug.Log used at the end of Coroutines and start of voids to track when the issue was with the Void being called or an Error with the Coroutine|
| RCPlaneGame | IDE Testing | Breakpoint | When the Plane's slider was set to a certain speed it would stop applying momentum in Mid air, using a breakpoint allowed the game to pause once the clamp in rcPlaneControl had been triggered and allow for a proper inspection of the issue  |
| Claw Machine Game | IDE Testing | Breakpoint | When Ascending, Colliding with the Rail or reaching the drop zone in the 2D Version of the game, The Speed would be effectively multiplied, causing the claw to completely lose control, Breakpoint was used to pause at the instant of the Rail collision to see what had been set to true and find the culprit of the acceleration, which was a misplaced else statement that only applied to the "canAscend" script|
| SlotMachienGame | IDE Testing | Breakpoint | Cylinders failing to despawn when called following a second repetition of the Games core loop, Breakpoint used to compare the states when resetting the game between the first loop and the second, which revealed an error in the SlotMachine2 and 3 Script which caused the destroy function to now be called on a second loop
| RussianRoulette | IDE Testing | Breakpoint | Player would refuse to lose when Coroutine for PlayerDeath was called, causing the game to enter an infinite loop where the Player and AI kept passing turns back and forth with no way to lose, as the Turncount had long since passed the BulletChamber value, Breakpoint revealed that the void was calling both the turn pass and player loss at the same time, causing an issue where the States would override and the earlier State (Passing to the Enemy turn) would be defaulted to|
| RCPlaneGame | Playtesting | Game Fails to End & Rings give incorrect values | When the Player collides with the RingMid, instead of gaining 3 points, they would sometimes gain up to 9 points, and often cause the game to go into negative values, where it should have ended but failed to. This was the result of the Plane Prefab having multiple Colliders as well as the MicrogameBehaviour for the Plane game not correctly linking pointsLeft and pointsRemaining, causing one to correctly count the values, while the other would mimic the incorrect values| 
| ClawMachineGame | Playtesting | Claws break against the ground or Plushies| When the Player collided against the floor, the Claws became stuck into the floor and would no longer move, this created an issue where the game was no longer playable. This was due to the claws not being a child object of the object they were attached to, this was fixed by adding a Trigger that prevented the Claw from hitting a point where it would go too far down and collide with the ground | 
| SlotMachineGame | Playtesting | Slot machine game can be easily beaten by Holding Space and Reset key | If the player held Space and R at the same time, they would roll every FixedUpdate, creating an easy way to beat the game with just two inputs, this was fixed via creating an Enum system for the Pull script| 

Techniques may include structured playtesting, Unity Console / engine diagnostics, IDE breakpoints, watches, logging, assertions, automated tests, unit tests, device testing and peer testing.

## Debugging Examples
- For a full list of Debugging and Issues, See the Issues section for a full breakdown on Completed Issues, Persistent issues and the various solutions attempted 

## Evaluation
Briefly evaluate the testing techniques you used.

- Debug.Log was by far the most useful tool for Debugging when testing my game, as initially 3 of my Microgames used a form of turn based systems, and helped greatly with things such as the Movement Scripts for the 2D Version of the ClawMachine game, where the cause of the script failing would become obvious thanks to the lack of a Debug.Log message upon the void being triggered

Debug.Log further helped with testing the triggering of scores, as applying Debug.Log messages to both the Scoring script, the collision detection and the main game Object, if Two of the results triggered, I could easily identify where the issue was with the third script or how it had been referenced. If only one triggered or none triggered, I knew that there was likely an issue with how I had created the method fundamentally, e.g. incorrect use of a boolean to trigger scoring which meant it would flick between scoring and not scoring the same Objects.

**Relevant evidence:**
- Media for Testing can be found at [Testing Media](Evidence/Media) & [Issue Media](Evidence/Media/Issues)
