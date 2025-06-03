# Assignment A11 - Breakout Game

## Student Information

- Giacomo Bjerregaard, ldh587
- Thor Winther, lst124
- Adrian Timothy Chandler wbt340
- **GitHub Repository:** [https://github.com/DIKU-SU/exam-team-6-group-1-breakout](https://github.com/DIKU-SU/exam-team-6-group-1-breakout) 

## Instructions to Run the Program and Tests

### 1. Clone the repository locally:

Navigate to the chosen directory and clone the repository.
```bash
git clone https://github.com/DIKU-SU/exam-team-6-group-1-breakout.git
```

### 2. Navigate to the `Breakout` directory. 
```bash
cd .\Breakout\
```
### 3. Build and run the `Breakout` game 

```bash
dotnet build 
dotnet run 
```
Once you run the game a window will open up with a paddle that you can control. You control horizontal movement with the left and right arrow keys.

### 4. Run the tests: 
To run the Unit Tests: 

### 5. Navigate to the `BreakoutTests` folder 
```bash
 cd ..\BreakoutTests\
```
### 6. Build and run the tests: 
```bash
dotnet test
```

## How to play the game

The game features a player-controlled paddle, a ball, and a series of blocks. Your goal is to destroy all the blocks on the screen before the timer runs out. You start with 3 lives, and you lose a life each time the last active ball hits the bottom of the screen.

### Movement
Use the arrow keys to move the paddle:

    - Left Arrow: Move paddle left

    - Right Arrow: Move paddle right

### Starting Game
The ball starts positioned above the paddle. Press the Spacebar to launch the ball.

### Pausing Game
Press Escape to pause the game. Use the Continue option to resumeue.

### Blocks
There are various types of blocks:

    - Some blocks have more health than others and require multiple hits.

    - Others are indestructible.

Destroying blocks awards points, displayed at the top center of the screen.

Certain blocks can spawn hazards or power-ups when destroyed.

### Lives
Your current lives are shown in the top-right corner and is set to 3 when you start. You lose a life when the ball touches the bottom of the screen. Lives may also be gained or lost through hazards and power-ups.

### Timer
The timer is displayed in the top-left corner and counts down every second. Time can be added or reduced via power-ups and hazards.

## Hazards and Power-Ups

Hazards have a 30% chance of spawning for any given block while power-ups are spawned from predetermined power-up blocksmay randomly drop when blocks are destroyed. They spawn from these blocks and when a collision is detected between the player paddle and the falling entity the effects are triggered. 

### Hazards
* Lose Life

    Appearance: A dark red heart icon with a minus symbol in the bottom-right corner.

    Effect: Reduces the player's life by one if caught.

* Reduce Time

    Apperance: A normal hour-glass icon.

    Effect: Reduced the timer with 10 seconds.

* Slowness

    Apperence: Vertical smoke pattern.

    Effect: Halves the player's speed for a certain duration.

### Power-Ups
* Extra Life

    Appearance: A red heart icon.

    Effect: Grants the player one additional life.

* Invincible

    Apperance: A shield with a star in the middle.

    Effect: Makes the player immune from loosing life.

* Extra Time

    Apperance: An hourglass with a plus icon. 

   

    Effect: Adds 10 seconds to your timer.


* Speed

    Apperance: An hourglass with a ligtning in the middle

    Effect: Doubles the speed of the player for a certain duration.

* Wide

    Apperance: Double sided horizontal arrow with a plus icon

    Effect: Doubles the width of the player for a certain duration.

