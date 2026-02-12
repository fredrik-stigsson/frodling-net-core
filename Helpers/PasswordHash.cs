using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace Annytab.Frodling.Helpers;

// This class creates and validates hashed passwords
public static class PasswordHash {
    
    #region Variables

    private const Int32 ITERATIONS = 10000;

    #endregion

    #region Public methods

    // Create a hash of the password
    public static string CreateHash(string password) {
        
        if (password == null)
        {
            throw new ArgumentNullException(nameof(password));
        }

        // Version 2 variables
        const KeyDerivationPrf prf = KeyDerivationPrf.HMACSHA256;
        const Int32 saltSize = 128 / 8;
        const Int32 numberOfBytesRequested = 256 / 8;

        // Return a base 64 string
        return Convert.ToBase64String(HashPasswordV2(password, RandomNumberGenerator.Create(), prf, ITERATIONS, saltSize, numberOfBytesRequested));

    } // End of the HashPassword method

    // Validate a password
    public static PasswordVerificationResult ValidatePassword(string password, string hashedPassword) {
        
        if (hashedPassword == null)
        {
            throw new ArgumentNullException(nameof(hashedPassword));
        }
        if (password == null)
        {
            throw new ArgumentNullException(nameof(password));
        }

        // Validate the password by the correct version of hashing mechanism
        if(hashedPassword.StartsWith("1000:") == true)
        {
            if (VerifyHashedPasswordV1(password, hashedPassword))
            {
                // This is an old password hash format, the caller needs to rehash
                return PasswordVerificationResult.SuccessRehashNeeded;
            }
            else
            {
                return PasswordVerificationResult.Failed;
            }
        }
        else
        {
            // Decode the hashed password to a byte array
            byte[] decodedHashedPassword = Convert.FromBase64String(hashedPassword);

            if (decodedHashedPassword.Length == 0)
            {
                return PasswordVerificationResult.Failed;
            }
            else if (decodedHashedPassword[0] == 0x01)
            {
                Int32 embeddedIterationCount;
                if (VerifyHashedPasswordV2(decodedHashedPassword, password, out embeddedIterationCount) == true)
                {
                    // If this hasher was configured with a higher iteration count, change the entry now
                    return (embeddedIterationCount < ITERATIONS) ? PasswordVerificationResult.SuccessRehashNeeded : PasswordVerificationResult.Success;
                }
                else
                {
                    return PasswordVerificationResult.Failed;
                }
            }
            else
            {
                return PasswordVerificationResult.Failed;
            }
        }

    } // End of the ValidatePassword method

    #endregion

    #region Private methods

    // Hash a password to a byte array
    private static byte[] HashPasswordV2(string password, RandomNumberGenerator rng, KeyDerivationPrf prf, Int32 iterationCount, Int32 saltSize, Int32 numberOfBytesRequested) {
        
        byte[] salt = new byte[saltSize];
        rng.GetBytes(salt);
        byte[] subkey = KeyDerivation.Pbkdf2(password, salt, prf, iterationCount, numberOfBytesRequested);
        var outputBytes = new byte[13 + salt.Length + subkey.Length];
        outputBytes[0] = 0x01; // format marker
        WriteNetworkByteOrder(outputBytes, 1, (uint)prf);
        WriteNetworkByteOrder(outputBytes, 5, (uint)iterationCount);
        WriteNetworkByteOrder(outputBytes, 9, (uint)saltSize);
        Buffer.BlockCopy(salt, 0, outputBytes, 13, salt.Length);
        Buffer.BlockCopy(subkey, 0, outputBytes, 13 + saltSize, subkey.Length);

        // Return the byte array
        return outputBytes;

    } // End of the HashPasswordV2 method

    // Verify a password according to version 2
    private static bool VerifyHashedPasswordV2(byte[] hashedPassword, string password, out Int32 iterations) {
        
        // Create out parameters
        iterations = default(Int32);

        try
        {
            // Read header information
            KeyDerivationPrf prf = (KeyDerivationPrf)ReadNetworkByteOrder(hashedPassword, 1);
            iterations = (Int32)ReadNetworkByteOrder(hashedPassword, 5);
            Int32 saltLength = (Int32)ReadNetworkByteOrder(hashedPassword, 9);

            // Read the salt: must be >= 128 bits
            if (saltLength < 128 / 8)
            {
                return false;
            }
            byte[] salt = new byte[saltLength];
            Buffer.BlockCopy(hashedPassword, 13, salt, 0, salt.Length);

            // Read the subkey (the rest of the payload): must be >= 128 bits
            Int32 subkeyLength = hashedPassword.Length - 13 - salt.Length;
            if (subkeyLength < 128 / 8)
            {
                return false;
            }
            byte[] expectedSubkey = new byte[subkeyLength];
            Buffer.BlockCopy(hashedPassword, 13 + salt.Length, expectedSubkey, 0, expectedSubkey.Length);

            // Hash the incoming password and verify it
            byte[] actualSubkey = KeyDerivation.Pbkdf2(password, salt, prf, iterations, subkeyLength);
            return ByteArraysEqual(actualSubkey, expectedSubkey);
        }
        catch
        {
            // This should never occur except in the case of a malformed payload, where
            // we might go off the end of the array. Regardless, a malformed payload
            // implies verification failed.
            return false;
        }

    } // End of the VerifyHashedPasswordV2 method

    // Compares two byte arrays for equality. The method is specifically written so that the loop is not optimized.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    private static bool ByteArraysEqual(byte[] a, byte[] b) {

        if (a == null && b == null)
        {
            return true;
        }
        if (a == null || b == null || a.Length != b.Length)
        {
            return false;
        }
        var areSame = true;
        for (var i = 0; i < a.Length; i++)
        {
            areSame &= (a[i] == b[i]);
        }
        return areSame;

    } // End of the ByteArraysEqual method

    // Write network byte order
    private static void WriteNetworkByteOrder(byte[] buffer, int offset, uint value)
    {
        buffer[offset + 0] = (byte)(value >> 24);
        buffer[offset + 1] = (byte)(value >> 16);
        buffer[offset + 2] = (byte)(value >> 8);
        buffer[offset + 3] = (byte)(value >> 0);

    } // End of the WriteNetworkByteOrder method

    // Read network byte order
    private static uint ReadNetworkByteOrder(byte[] buffer, int offset) {
        
        return ((uint)(buffer[offset + 0]) << 24)
            | ((uint)(buffer[offset + 1]) << 16)
            | ((uint)(buffer[offset + 2]) << 8)
            | ((uint)(buffer[offset + 3]));

    } // End of the ReadNetworkByteOrder method

    // Verify a password according to version 1
    private static bool VerifyHashedPasswordV1(string password, string hashedPassword) {
        
        // Version 1 variables
        Int32 ITERATION_INDEX = 0;
        Int32 SALT_INDEX = 1;
        Int32 PBKDF2_INDEX = 2;

        try
        {
            char[] delimiter = { ':' };
            string[] split = hashedPassword.Split(delimiter);
            int iterations = Int32.Parse(split[ITERATION_INDEX]);
            byte[] salt = Convert.FromBase64String(split[SALT_INDEX]);
            byte[] hash = Convert.FromBase64String(split[PBKDF2_INDEX]);
            byte[] testHash = PBKDF2(password, salt, iterations, hash.Length);
            return SlowEquals(hash, testHash);
        }
        catch (Exception ex)
        {
            string exMessage = ex.Message;
            return false;
        }

    } // End of the VerifyHashedPasswordV1 method

    // Compares two byte arrays in length-constant time. This comparison
    // method is used so that password hashes cannot be extracted from
    // on-line systems using a timing attack and then attacked off-line.
    private static bool SlowEquals(byte[] a, byte[] b) {

        uint diff = (uint)a.Length ^ (uint)b.Length;
        for (int i = 0; i < a.Length && i < b.Length; i++)
            diff |= (uint)(a[i] ^ b[i]);
        return diff == 0;

    } // End of the SlowEquals method

    // Computes the PBKDF2-SHA1 hash of a password.
    private static byte[] PBKDF2(string password, byte[] salt, int iterations, int outputBytes) {
        
        Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt);
        //new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA1);
        pbkdf2.IterationCount = iterations;
        return pbkdf2.GetBytes(outputBytes);

    } // End of the PBKDF2 method

    #endregion

} // End of the class

// Password verification result
public enum PasswordVerificationResult {

    Failed = 0,
    Success = 1,
    SuccessRehashNeeded = 2

} // End of the enum