using ConsoleEngine;

// 상점: 아이템이나 업그레이드를 확인하고 구매하는 화면. ESC로 타이틀 복귀
class ShopScene : Scene
{
    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape) ChangeTo(new TitleScene());
    }

    public override void Update(float deltaTime) { }

    public override void Render(Screen screen)
    {
        screen.DrawText(9, 4, "=== S H O P ===");
        screen.DrawText(4, 8, "1. High Jump   (100 G)");
        screen.DrawText(4, 10, "2. Double Jump (150 G)");
        screen.DrawText(5, 15, "ESC: back to title");
    }
}
