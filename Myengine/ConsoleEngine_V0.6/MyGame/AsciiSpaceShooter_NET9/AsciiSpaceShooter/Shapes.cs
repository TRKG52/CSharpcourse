using System;

// 한국어 콘솔 환경에서도 깨지지 않도록 백슬래시(\) 없이 정의한 모양 모음 클래스
static class Shapes
{
    // 1. 우주선
    public static Shape Spaceship { get; } = new Shape(new[]
    {
        "   A   ",
        "  /H|  ",
        " /|H|L ",
        "<=[#]=>",
        "  V V  "
    });

    // 2. 적 외계인 (UFO)
    public static Shape AlienUfo { get; } = new Shape(new[]
    {
        "  .---.  ",
        " /o o oL ",
        "<=======>",
        "  V   V  "
    });

    // 3. 나무
    public static Shape Tree { get; } = new Shape(new[]
    {
        "   *   ",
        "  ***  ",
        " ***** ",
        "*******",
        "  | |  "
    });

    // 4. 작은 집
    public static Shape House { get; } = new Shape(new[]
    {
        "   .---.   ",
        "  /     L  ",
        " /_______L ",
        " |  [ ]  | ",
        " |  | |  | ",
        " +--+ +--+ "
    });

    // 5. 고양이 얼굴
    public static Shape Cat { get; } = new Shape(new[]
    {
        " /L_/L ",
        "( o.o )",
        " > ^ < "
    });

    // 6. 별
    public static Shape Star { get; } = new Shape(new[]
    {
        "  |  ",
        "--*--",
        "  |  "
    });
}
