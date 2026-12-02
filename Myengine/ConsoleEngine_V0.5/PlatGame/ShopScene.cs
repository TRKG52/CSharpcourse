using ConsoleEngine;

namespace PlatformerGame;

public class ShopScene
{
    private string _message = "Select item (1-3)";

    public bool HandleInput(InputState keyboard, Player player, ref int score, ref int lives)
    {
        if (keyboard.WasPressed(ConsoleKey.S) || keyboard.WasPressed(ConsoleKey.B))
        {
            _message = "Select item (1-3)";
            return true; // 상점 닫기
        }

        if (keyboard.WasPressed(ConsoleKey.D1))
        {
            if (score >= 100)
            {
                score -= 100;
                lives++;
                _message = "Bought +1 Life!";
            }
            else
            {
                _message = "Not enough SCORE!";
            }
        }
        else if (keyboard.WasPressed(ConsoleKey.D2))
        {
            if (score >= 150)
            {
                score -= 150;
                player.JumpForce -= 2.5f;
                _message = "Jump Power UP!";
            }
            else
            {
                _message = "Not enough SCORE!";
            }
        }
        else if (keyboard.WasPressed(ConsoleKey.D3))
        {
            if (score >= 150)
            {
                score -= 150;
                player.Speed += 2f;
                _message = "Move Speed UP!";
            }
            else
            {
                _message = "Not enough SCORE!";
            }
        }

        return false;
    }

    public void Render(Screen screen, int score, int lives)
    {
        screen.DrawText(4, 3, "+------------------------------+");
        screen.DrawText(4, 4, "|         ITEM    SHOP         |");
        screen.DrawText(4, 5, $"+------------------------------+");
        screen.DrawText(4, 6, $"| SCORE: {score,-6}  LIVES: {lives,-6} |");
        screen.DrawText(4, 7, "+------------------------------+");
        screen.DrawText(4, 8, "| 1. +1 Life          (100 pt) |");
        screen.DrawText(4, 9, "| 2. High Jump        (150 pt) |");
        screen.DrawText(4, 10, "| 3. Speed Up         (150 pt) |");
        screen.DrawText(4, 11, "+------------------------------+");
        screen.DrawText(4, 12, $"| {_message,-28} |");
        screen.DrawText(4, 13, "| S / B : Resume Game          |");
        screen.DrawText(4, 14, "+------------------------------+");
    }
}
