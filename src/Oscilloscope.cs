using System;
using Godot;

namespace esp32manchester;

public partial class Oscilloscope : Node2D
{
    [Export] public ColorRect OutputTexture;
    private const int BufferSize = 512;
    private Image _image;
    private ImageTexture _texture;
    private byte[] _buffer;
    public ISignalProvider SignalProvider { get; set; }
    

    public override void _Ready()
    {
        _buffer = new byte[BufferSize];
        
        // 127 represents 0.5 in the shader (idle state)
        Array.Fill(_buffer, (byte)127);
        
        _image = Image.CreateFromData(BufferSize, 1, false, Image.Format.L8, _buffer);
        _texture = ImageTexture.CreateFromImage(_image);
        
        if (OutputTexture.Material is ShaderMaterial shaderMaterial)
        {
            shaderMaterial.SetShaderParameter("signal_data", _texture);
            shaderMaterial.SetShaderParameter("rect_size", OutputTexture.Size);
        }
        
        SignalProvider = new MouseSignalProvider(GetViewport(), OutputTexture);
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (SignalProvider == null)
        {
            return;
        }

        SignalProvider.FillBuffer(_buffer);
        
        _image.SetData(BufferSize, 1, false, Image.Format.L8, _buffer);
        _texture.Update(_image);
    }

    // Call this function to update the oscilloscope
    public void UpdateSignal(byte[] data)
    {
        // 'data' length must be equal to BufferSize
        // 0 = Low state (0.0 in shader)
        // 255 = High state (1.0 in shader)
        _image.SetData(BufferSize, 1, false, Image.Format.L8, data);
        _texture.Update(_image);
    }
}