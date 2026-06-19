namespace esp32manchester;

// Shifts the key using xor
// E.g.
//
// Message = mymessage
// Key = foo
//
// foofoofoo  XOR
// mymessage


public interface ICipher
{
    byte[] Encrypt(byte[] data);
    byte[] Decrypt(byte[] data);
}

public class XorEncrypter : ICipher
{
    public static byte[] EncryptionKey = "password"u8.ToArray();

    public XorEncrypter()
    {
        
    }
    
    public byte[] Encrypt(byte[] data)
    {
        if (EncryptionKey == null || EncryptionKey.Length == 0)
        {
            return data;
        }

        byte[] result = new byte[data.Length];
        int keyLen = EncryptionKey.Length;

        for (int i = 0; i < data.Length; i++)
        {
            result[i] = (byte)(data[i] ^ EncryptionKey[i % keyLen]);
        }

        return result;
    }

    public byte[] Decrypt(byte[] data)
    {
        return Encrypt(data);
    }
}