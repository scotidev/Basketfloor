# Basketfloor

Basketfloor is my first 3D game developed as an academic project for UNINTER. A 3D platformer game where you control a basketball that must paint other balls and navigate through an environment with breakable floors.

You can play Basketfloor by accessing itch.io: **[Basketfloor](https://scotidev.itch.io/basketfloor)**

## Preview

![Game representative gif](/sample/sample.gif)

## About the Game

Basketfloor is a 3D platformer game with painting mechanics and environment destruction. The player controls a basketball that must:

- **Paint balls**: Collide with basketballs to paint them with tennis ball texture.
- **Destroy floors**: Breakable floors lose HP when touched, changing color and eventually being destroyed
- **Collect final item**: Only after painting all balls, the victory item is unlocked
- **Avoid falls**: Falling below a certain height results in automatic restart

## How to Play

1. **Movement**: Use WASD to move the ball
2. **Jump**: Press SPACE to jump
3. **Paint balls**: Collide with basketballs to paint them
4. **Destroy floors**: Touch breakable floors to destroy them
5. **Objective**: Paint all balls to unlock the victory item (star)
6. **Avoid falls**: Don't fall below the minimum height

## Implemented Mechanics

### **Movement System**

- **Smooth movement**: WASD controls for horizontal and vertical movement
- **Realistic physics**: Uses Rigidbody for physics with applied forces
- **Jump system**: Space bar to jump with configurable force

### **Painting System**

- **Collision detection**: Detection system between player and ball
- **Texture change**: Balls change texture when colliding with the player
- **Persistent state**: Verification system to track painted balls

### **Environment Destruction System**

- **Breakable floors**: Floors with HP system that decreases when touched
- **Visual feedback**: Progressive color change (blue → yellow → red)
- **Automatic destruction**: Floor is removed when HP reaches zero

### **Progression System**

- **Objective verification**: System that checks if all balls have been painted
- **Progressive unlocking**: Victory item only appears after completing objectives
- **Scene transitions**: Scene management system for menu, game and victory

## Tech Stack

[![My Skills](https://skillicons.dev/icons?i=cs,unity)](https://skillicons.dev)

## Credits

- **Developer**: Gabriel Scoti de Oliveira
- **Institution**: UNINTER - Digital Games
- **Assets**: Unity Asset Store
- **Engine**: Unity 2022.3 LTS
