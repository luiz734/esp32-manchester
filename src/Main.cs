using System;
using System.Linq;
using System.Text;
using Godot;

namespace esp32manchester;

public partial class Main : Control
{
    [Export] public TextEdit MessageInput { get; set; }
    [Export] public Button SendMessage { get; set; }
    [Export] public RichTextLabel viewACII { get; set; }
    [Export] public RichTextLabel ViewEncrypted { get; set; }
    [Export] public CheckBox AsciiAsBinary { get; set; }
    
    private ICipher _cipher;
    private ITextCodec _textCodec;
    

    public override void _Ready()
    {
        base._Ready();
        SendMessage.Pressed += OnSendMessage;
        AsciiAsBinary.Toggled += OnAsciiAsBinaryToggled;
        _cipher = new XorEncrypter();
        _textCodec = new CharMapDecoder();
    }

    private void OnAsciiAsBinaryToggled(bool value)
    {
        var message = MessageInput.Text;
        var asciiBytes = _textCodec.Encode(message);
        var stringBytesACII = value ? GetFormattedBinaryString(asciiBytes) : GetFormattedDecimalString(asciiBytes);
        viewACII.Text = stringBytesACII;
    }

    private void OnSendMessage()
    {
        var message = MessageInput.Text;
        if (message.Length <= 0)
        {
            return;
        }
        
        var asciiBytes = _textCodec.Encode(message);
        var bytesEncrypted = _cipher.Encrypt(asciiBytes);

        var stringBytesACII = AsciiAsBinary.IsPressed() ? GetFormattedBinaryString(asciiBytes) : GetFormattedDecimalString(asciiBytes);
        var stringBytesEncrypted = GetFormattedBinaryString(bytesEncrypted);
        
        viewACII.Text = stringBytesACII;
        ViewEncrypted.Text = stringBytesEncrypted;
    }
    
    public string GetFormattedDecimalString(byte[] dataBytes, bool applyBBCode = true)
    {
        if (!applyBBCode)
        {
            return string.Join(" ", dataBytes.Select(b => b.ToString("000")));
        }

        return string.Join(" ", dataBytes.Select(b => $"[color=#a5d6a7]{b:000}[/color]"));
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