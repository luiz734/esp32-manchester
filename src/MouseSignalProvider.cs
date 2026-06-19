using Godot;
using System;

public interface ISignalProvider
{
    void FillBuffer(byte[] buffer);
}

public class MouseSignalProvider : ISignalProvider
{
    private readonly Viewport _viewport;
    private readonly ColorRect _colorRect;

    public MouseSignalProvider(Viewport viewport, ColorRect colorRect)
    {
        _viewport = viewport;
        _colorRect = colorRect;
    }

    public void FillBuffer(byte[] buffer)
    {
        Vector2 mousePos = _viewport.GetMousePosition();
        Rect2 globalRect = _colorRect.GetGlobalRect();
        
        bool isInsideRect = globalRect.HasPoint(mousePos);

        if (!isInsideRect)
        {
            return;
        }
        
        Vector2 localMousePos = _colorRect.GetLocalMousePosition();
        float rectHeight = _colorRect.Size.Y;
        
        float ratio = Mathf.Clamp(localMousePos.Y / rectHeight, 0.0f, 1.0f);
        byte currentValue = (byte)(ratio * 255.0f);

        Array.Copy(buffer, 1, buffer, 0, buffer.Length - 1);
        buffer[^1] = currentValue;
        
        
        // float screenWidth = _viewport.GetVisibleRect().Size.X;
        //
        // float ratio = Mathf.Clamp(mousePos.Y / screenWidth, 0.0f, 1.0f);
        // byte currentValue = (byte)(ratio * 255.0f);
        //
        // // Shifts the array to the left to simulate a continuous timeline
        // Array.Copy(buffer, 1, buffer, 0, buffer.Length - 1);
        //
        // // Inserts the new value at the end of the buffer
        // // buffer[buffer.Length - 1] = currentValue;
        // buffer[^1] = currentValue;
    }
}