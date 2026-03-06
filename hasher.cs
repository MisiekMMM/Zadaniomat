using System;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;

public static class Hasher
{
    public static string HashSha256(string nieSzyfr, HashAlgorithm algorytm)
    {
        // Convert the input string to a byte array and compute the hash.
        byte[] data = algorytm.ComputeHash(Encoding.UTF8.GetBytes(nieSzyfr));

        // Create a new Stringbuilder to collect the bytes
        // and create a string.
        var sBuilder = new StringBuilder();

        // Loop through each byte of the hashed data
        // and format each one as a hexadecimal string.
        for (int i = 0; i < data.Length; i++)
        {
            sBuilder.Append(data[i].ToString("x2"));
        }

        // Return the hexadecimal string.
        return sBuilder.ToString();
    }
}