namespace Breakout.PlayerRewards;

using Breakout.Blocks.Types;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class PointsManager{

    private int totalPoints = 0;
    public int TotalPoints => totalPoints;

    public void AddPoints(int value){
        if (value > 0){
            totalPoints+= value;
        }
    }

    public void Reset(){
        totalPoints = 0;
    }
}