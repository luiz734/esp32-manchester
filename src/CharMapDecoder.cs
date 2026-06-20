using System;
using System.Text;

public interface ITextCodec
{
    byte[] Encode(string message);
    string Decode(byte[] data);
}

public class CharMapDecoder : ITextCodec
{
    private readonly Encoding _encoding;

    public CharMapDecoder()
    {
        _encoding = Encoding.GetEncoding(
            "iso-8859-1", 
            // new EncoderExceptionFallback(), 
            // new DecoderExceptionFallback()
            new EncoderReplacementFallback("?"), 
            new DecoderReplacementFallback("?")
        );
    }

    public byte[] Encode(string message)
    {
        if (message == null)
        {
            throw new ArgumentNullException(nameof(message));
        }

        try
        {
            return _encoding.GetBytes(message);
        }
        catch (EncoderFallbackException ex)
        {
            throw new InvalidOperationException($"Encoding error: {ex.Message}", ex);
        }
    }

    public string Decode(byte[] data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        try
        {
            return _encoding.GetString(data);
        }
        catch (DecoderFallbackException ex)
        {
            throw new InvalidOperationException($"Decoding error: {ex.Message}", ex);
        }
    }
}