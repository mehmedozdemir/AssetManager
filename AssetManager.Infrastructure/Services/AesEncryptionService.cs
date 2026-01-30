using System.Security.Cryptography;
using System.Text;
using AssetManager.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AssetManager.Infrastructure.Services;

public class AesEncryptionService : IEncryptionService
{
    private readonly byte[] _key;

    public AesEncryptionService(IConfiguration configuration)
    {
        var keyString = configuration["Encryption:Key"] 
            ?? throw new InvalidOperationException("Encryption key not found in configuration. Please set 'Encryption:Key' in appsettings.json");

        // Convert the key to bytes (expecting a Base64 encoded 256-bit key)
        try
        {
            _key = Convert.FromBase64String(keyString);
        }
        catch (FormatException)
        {
            throw new InvalidOperationException("Encryption key must be a valid Base64 encoded string.");
        }

        // Validate key size for AES-256 (32 bytes = 256 bits)
        if (_key.Length != 32)
        {
            throw new InvalidOperationException("Encryption key must be 256 bits (32 bytes) for AES-256. Current key size: " + _key.Length * 8 + " bits");
        }
    }

    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return plainText;

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.GenerateIV(); // Generate a random IV for each encryption

        using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        using var msEncrypt = new MemoryStream();
        
        // Write the IV to the beginning of the stream (prepend IV to cipher text)
        msEncrypt.Write(aes.IV, 0, aes.IV.Length);

        using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
        using (var swEncrypt = new StreamWriter(csEncrypt))
        {
            swEncrypt.Write(plainText);
        }

        // Return the combined IV + encrypted data as Base64
        return Convert.ToBase64String(msEncrypt.ToArray());
    }

    public string Decrypt(string cipherText)
    {
        if (string.IsNullOrEmpty(cipherText))
            return cipherText;

        try
        {
            var fullCipher = Convert.FromBase64String(cipherText);

            using var aes = Aes.Create();
            aes.Key = _key;

            // Extract the IV from the beginning of the cipher text
            var iv = new byte[aes.IV.Length];
            Array.Copy(fullCipher, 0, iv, 0, iv.Length);
            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using var msDecrypt = new MemoryStream(fullCipher, iv.Length, fullCipher.Length - iv.Length);
            using var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
            using var srDecrypt = new StreamReader(csDecrypt);

            return srDecrypt.ReadToEnd();
        }
        catch (CryptographicException ex)
        {
            throw new InvalidOperationException("Failed to decrypt data. The data may be corrupted or the encryption key may be incorrect.", ex);
        }
    }
}
