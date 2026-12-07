# GDIM 31 Final: 3D
## Devlogs
### Milestone 1
1. One problem I encountered was the unintended double jump issue. I came up with the idea of using the contact normals to identify whether the player was grounded, thinking that this could solve the problem. However, when I tested it, I found that the player could still double jump, even without colliding with anything in the air.

   I realized that there was probably a problem with the boolean `_isGrounded`. I found that the `OnCollisionStay()` method, which was used to detect whether the player was grounded, could still set `_isGrounded` to `true` during the short period after the player pressed the spacebar and the linear velocity was set, but before the player had actually left the ground. My solution was to add another condition based on the player's vertical linear velocity when determining whether the player was grounded. Thus, once the player jumps, its vertical linear velocity is set to `_jump`, preventing `_isGrounded` from being set to `true` while the player is moving upward, even if the player is still in contact with the ground.
2. 1. The movement system allows the player to move in different directions, rotate the camera, and jump over obstacles. The character animations respond to movement and jumping, with a short delay before switching back to the idle animation to prevent frequent animation switching. One potential issue is that the player may still be considered grounded after walking off the edge of a platform. I would suggest testing this situation and checking whether the jumping and flying animations respond correctly.
   2. The main mechanic of collecting objects and gradually increasing the size of the Katamari provides a sense of progression. Colliding with obstacles causes the player to lose a randomly selected item, which adds a challenge to the collection process. I would suggest placing smaller objects near the starting area and larger objects in more challenging locations. Displaying the player's current score and providing clearer feedback when an object is too large to collect could also improve the gameplay experience.

### Milestone 2
1. One technical problem I encountered was that the player could sometimes clip through buildings. Initially, the buildings used `MeshColliders`. I thought the problem might be related to how the player moved, so I tried reducing the movement speed, increasing the size of the player's collider, and moving the `transform.Translate()` logic from `Update()` to `FixedUpdate()` in the Player class. However, none of these solutions worked particularly well.

   Eventually, I realized that I could simply replace the `MeshColliders` on the buildings with `BoxColliders`. Instead of following the complex geometry of the buildings, `BoxColliders` provide solid, simple collision volumes. This successfully prevented the player from clipping into the buildings without requiring further changes to the player's movement logic.
2. 1. Chasing the NPCs around is pretty fun, especially when the ball gets bigger and I can finally catch them. I like the background music too lol. It would be interesting if different NPCs had different movement speeds so that some were harder to catch than others.
   2. I like how the Katamari grows as more items are collected and shrinks when it hits obstacles. However, it is sometimes difficult to tell whether an item is small enough to collect. Adding a visual indicator for collectable items could make the game more intuitive.

## Playtesting Reports
### Milestone 1
#### Report 1
TODO.

#### Report 2
TODO.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)