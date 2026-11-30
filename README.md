# GDIM 31 Final: 3D
## Devlogs
### Milestone 1
One problem I encountered was the unintended double jump issue. I came up with the idea of using the contact normals to identify whether the player was grounded, thinking that this could solve the problem. However, when I tested it, I found that the player could still double jump, even without colliding with anything in the air.

I realized that there was probably a problem with the boolean `_isGrounded`. I found that the `OnCollisionStay()` method, which was used to detect whether the player was grounded, could still set `_isGrounded` to `true` during the short period after the player pressed the spacebar and the linear velocity was set, but before the player had actually left the ground. My solution was to add another condition based on the player's vertical linear velocity when determining whether the player was grounded. Thus, once the player jumps, its vertical linear velocity is set to `_jump`, preventing `_isGrounded` from being set to `true` while the player is moving upward, even if the player is still in contact with the ground.

### Milestone 2
TODO.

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