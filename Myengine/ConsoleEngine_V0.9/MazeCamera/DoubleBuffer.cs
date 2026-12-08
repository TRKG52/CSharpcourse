using System.Text;
namespace MazeCamera;
public sealed class DoubleBuffer
{
    // Two characters per tile compensate for typical tall console glyphs.
    private char[] front = [];
    private char[] back = [];
    private int width, height;
    private bool invalid = true;
    public void Begin(int w,int h)
    {
        if (w != width || h != height)
        {
            width=w; height=h; front=new char[w*h]; back=new char[w*h]; invalid=true;
        }
        Array.Fill(back,' ');
    }
    public void Put(int x,int y,string s)
    {
        if(y<0 || y>=height) return;
        for(int i=0;i<s.Length;i++) if(x+i>=0 && x+i<width) back[y*width+x+i]=s[i];
    }
    public void Present()
    {
        // Only changed rows are written. Never clear the console per frame.
        // Back buffer is completed before any output; front tracks displayed content.
        for(int y=0;y<height;y++)
        {
            int offset=y*width;
            if(!invalid && back.AsSpan(offset,width).SequenceEqual(front.AsSpan(offset,width))) continue;
            Console.SetCursorPosition(0,y);
            Console.Write(back,offset,width);
        }
        (front,back)=(back,front); invalid=false;
    }
}
