using System;
using System.Linq;
using System.Text;
using Godot;

namespace esp32manchester;

public partial class Main : Control
{
    [Export] public TextEdit MessageInput { get; set; }
    [Export] public Button SendMessage { get; set; }
    [Export] public RichTextLabel ViewBinary { get; set; }
    [Export] public RichTextLabel ViewEncrypted { get; set; }
    
    private XorEncrypter _xorEncrypter;
    

    public override void _Ready()
    {
        base._Ready();
        SendMessage.Pressed += OnSendMessage;
        _xorEncrypter = new XorEncrypter();
    }

    private void OnSendMessage()
    {
        var message = MessageInput.Text;
        if (message.Length <= 0)
        {
            return;
        }
        
        var bytes = Encoding.ASCII.GetBytes(message);
        var bytesEncrypted = _xorEncrypter.Encrypt(bytes);
        
        var stringBytes = string.Join(" ", bytes.Select(b => Convert.ToString(b, 2).PadLeft(8, '0')));
        var stringBytesEncrypted = string.Join(" ", bytesEncrypted.Select(b => Convert.ToString(b, 2).PadLeft(8, '0')));
        
        ViewBinary.Text = stringBytes;
        ViewEncrypted.Text = stringBytesEncrypted;
    }
}