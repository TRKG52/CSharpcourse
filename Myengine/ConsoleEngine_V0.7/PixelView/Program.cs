using ConsoleEngine;

// SceneGame을 통해 실행 (Screen.Present() 직접 호출 오류 해결)
var game = new SceneGame(ScenarioScene.Width, ScenarioScene.Height, new ScenarioScene("images"));
game.Run();

class ScenarioScene : Scene
{
    public const int Width = 70;
    public const int Height = 28;
    private const int ImageTop = 2;
    private const int ImageRows = Height - 4;
    private const int ImageLayer = 1, TextLayer = 2;

    private readonly string _folder;
    private List<ImageEntry> _entries = new List<ImageEntry>();
    private int _index;

    // 장면별 시나리오 대사 (이미지 순서대로 표시됨)
    private readonly string[] _scripts =
    {
        "점프하는마리오",
        "다음 장면입니다!"
    };

    public ScenarioScene(string folder)
    {
        _folder = folder;
        Reload();
    }

    public override void Input(ConsoleKey key)
    {
        if (key == ConsoleKey.Escape) QuitGame();
        if (key == ConsoleKey.R) Reload();
        if (_entries.Count == 0) return;

        if (key == ConsoleKey.Spacebar || key == ConsoleKey.RightArrow)
            _index = (_index + 1) % _entries.Count;
        if (key == ConsoleKey.LeftArrow)
            _index = (_index - 1 + _entries.Count) % _entries.Count;
    }

    private void Reload()
    {
        _entries = ImageFolder.Load(_folder);
        _index = Math.Clamp(_index, 0, Math.Max(0, _entries.Count - 1));
    }

    public override void Render(Screen screen)
    {
        screen.DrawText(0, Height - 1, "Space/Arrows: Next  R: Reload  Esc: Quit", ConsoleColor.DarkGray, TextLayer);

        if (_entries.Count == 0)
        {
            screen.DrawText(0, 0, "No .bmp files in 'images' folder", ConsoleColor.Yellow, TextLayer);
            return;
        }

        ImageEntry entry = _entries[_index];
        PixelImage? image = entry.Image;

        if (image == null)
        {
            screen.DrawText(0, 0, $"Error: {entry.Error}", ConsoleColor.Red, TextLayer);
            return;
        }

        int rows = Math.Min(image.Height, ImageRows);
        int left = (Width - image.Width * 2) / 2;
        int top = ImageTop + (ImageRows - rows) / 2;

        // 1. BMP 이미지 그리기 (Layer 1)
        image.Draw(screen, left, top, 0, rows, ImageLayer);

        // 2. 이미지 위에 텍스트 띄우기 (Layer 2)
        string text = _index < _scripts.Length ? _scripts[_index] : "점프하는마리오";
        int textX = Math.Max(0, (Width - GetDisplayWidth(text)) / 2);
        int textY = top + rows / 2; // 이미지 정중앙 높이

        DrawKoreanText(screen, textX, textY, text, ConsoleColor.Yellow, TextLayer);
    }

    // 한글(2칸 폭) 줄 밀림 방지 출력
    private static void DrawKoreanText(Screen screen, int x, int y, string text, ConsoleColor color, int layer)
    {
        int cursorX = x;
        foreach (char c in text)
        {
            screen.Draw(cursorX, y, c, color, layer);
            if (c > '~')
            {
                screen.Draw(cursorX + 1, y, '\0', color, layer);
                cursorX += 2;
            }
            else
            {
                cursorX += 1;
            }
        }
    }

    private static int GetDisplayWidth(string text)
    {
        int width = 0;
        foreach (char c in text) width += (c > '~') ? 2 : 1;
        return width;
    }
}
