namespace Breakout;

using DIKUArcade;
using DIKUArcade.GUI;

class Program {
    static void Main(string[] args) {
        var windowArgs = new WindowArgs() {
            Title = "Breakout 2.0",
            Width = 800,
            Height = 600
        };

        var game = new Game(windowArgs);
        game.Run();
    }
}