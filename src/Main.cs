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

        var stringBytes = GetFormattedBinaryString(bytes);
        var stringBytesEncrypted = GetFormattedBinaryString(bytesEncrypted);
        
        ViewBinary.Text = stringBytes;
        ViewEncrypted.Text = stringBytesEncrypted;
    }

    public string GetFormattedBinaryString(byte[] dataBytes, bool applyBBCode = true)
    {
        string binaryText = string.Join(" ", dataBytes.Select(b => Convert.ToString(b, 2).PadLeft(8, '0')));

        if (applyBBCode)
        {
            binaryText = binaryText.Replace("1", "[color=#a5d6a7]1[/color]");
            binaryText = binaryText.Replace("0", "[color=#757575]0[/color]");
        }

        return binaryText;
    }
    
    public byte[] GetExtendedAsciiBytes(string originalText)
    {
        Encoding extendedAsciiEncoding = Encoding.GetEncoding("iso-8859-1");
        byte[] byteData = extendedAsciiEncoding.GetBytes(originalText);
    
        return byteData;
    }
}