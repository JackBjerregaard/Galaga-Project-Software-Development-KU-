# Assignment A10 - Breakout 3.0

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
## Hazards and Power-Ups

Hazards and power-ups are special items that may drop when bricks are destroyed. They fall downward and interact with the paddle when caught.

### Hazards
* Lose Life

    Appearance: A dark red heart icon with a minus symbol in the bottom-right corner.

    Effect: Reduces the player's life by one if caught.

* Reduce Time

    Apperance: A normal hour-glass icon.

    Effect: Reduced the timer with 10 seconds.

* Slowness

    Apperence: Vertical smoke pattern.

    Effect: Halves your speed 

### Power-Ups
* Extra Life

    Appearance: A red heart icon.

    Effect: Grants the player one additional life.

* Invincible

    Apperance: A shield with a star in the middle.

    Effect: Makes the player immune from loosing life.

