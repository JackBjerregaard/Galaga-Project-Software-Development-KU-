namespace Breakout.Handlers.PowerUps;

using Breakout.Events.PowerUpEvents;
using Breakout.GameComponents;
using DIKUArcade.Graphics;

public class LivesManager {
    private readonly Lives livesHandler;
    private readonly Text livesText;

    public LivesManager(Lives livesHandler, Text livesText) {
        this.livesHandler = livesHandler;
        this.livesText = livesText;
    }

    public void HandleAddLives(AddLivesEvent evt) {
        if (livesHandler.IsPlayerDead())
            return;

        int currentLives = livesHandler.GetLives();
        int livesToAdd = Math.Min(evt.LivesAdded, evt.MaxLives - currentLives);

        for (int i = 0; i < livesToAdd; i++) {
            livesHandler.GainLife();
        }

        UpdateLivesDisplay();
        Console.WriteLine($"[LivesManager] Added {livesToAdd} lives");
    }

    private void UpdateLivesDisplay() {
        livesText.SetText($"Lives: {livesHandler.GetLives()}");
    }
}