using System.Runtime.InteropServices;
namespace AshenDuel.Core;
public enum InputState { None, Pressed, Held, Released }
public enum Key { Space=0x20, R=0x52, Enter=0x0D, Escape=0x1B, Left=0x25, Up=0x26, Right=0x27, Down=0x28, A=0x41, D=0x44, M=0x4D, Q=0x51, E=0x45, S=0x53, W=0x57, J=0x4A, K=0x4B, F=0x46, Shift=0x10 }
public sealed class Input
{
    [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int key);
    private readonly Dictionary<Key, bool> previous = new();
    private readonly Dictionary<Key, InputState> states = new();
    public void Update()
    {
        foreach (Key key in Enum.GetValues<Key>())
        {
            bool old = previous.GetValueOrDefault(key);
            bool down = (GetAsyncKeyState((int)key) & 0x8000) != 0;
            states[key] = (old, down) switch { (false,true)=>InputState.Pressed, (true,true)=>InputState.Held, (true,false)=>InputState.Released, _=>InputState.None };
            previous[key] = down;
        }
    }
    public InputState Get(Key key) => states.GetValueOrDefault(key);
    public bool Pressed(Key key) => Get(key)==InputState.Pressed;
    public bool Down(Key key) => Get(key) is InputState.Pressed or InputState.Held;
    public bool Released(Key key) => Get(key)==InputState.Released;
}
