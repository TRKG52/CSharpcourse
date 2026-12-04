# Ashen Duel (.NET 9)
Windows Visual Studio 2022 17.12+ / .NET 9 SDK. Open AshenDuel.sln and Ctrl+F5. No packages. Console at least 56x23, recommended 100x32.

WASD/arrows move, J light attack, K heavy attack, Space directional dodge, F heal (3 flasks), Esc quit. R retries from result, Enter returns to title. Attack automatically targets the boss if in range. Yellow ':' marks danger, red '*' marks strike. Dodge grants immunity during its 0.38-second duration. Wait for recovery to counterattack. Phase II starts at 180 boss HP; boss gains speed and a slam. Stamina regenerates after a short delay. Hits interrupt healing and attacks.

Core/InputState.cs polls Windows GetAsyncKeyState and distinguishes None, Pressed, Held, Released. Core/SceneManager.cs manages Enter/Update/Render/Exit. Combat/Fighter.cs holds health and position. Scenes/GameScene.cs implements combat and boss state machine. Rendering/Screen.cs stores character, color and per-cell depth; smaller depth wins, with actor depth based on arena Y position. This is a top-down 2D console game, not a polygonal 3D engine. Program.cs runs a 30 FPS target loop. ASCII visuals avoid wide-character alignment problems.

Build/play verification requires Windows and .NET 9. The creation environment has no .NET SDK; archive integrity and source review only.
