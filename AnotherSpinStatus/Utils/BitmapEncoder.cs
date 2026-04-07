using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Unity.Collections;
using UnityEngine;

namespace AnotherSpinStatus.Utils;

internal static class BitmapEncoder
{
    private static byte[] UIntToLittleEndianByteArray(uint value, int minimumLength = 0)
    {
        List<byte> result = BitConverter.GetBytes(value).ToList();
        if (!BitConverter.IsLittleEndian)
        {
            result.Reverse();
        }
        
        // ReSharper disable once InvertIf
        if (result.Count < minimumLength)
        {
            byte[] paddingBytes = new byte[minimumLength - result.Count];
            result.AddRange(paddingBytes);
        }

        return result.ToArray();
    }
    
    [SuppressMessage("ReSharper", "UseUtf8StringLiteral")]
    internal static byte[] Encode(Color32[] pixels, uint width, uint height)
    {
        // https://en.wikipedia.org/wiki/BMP_file_format#Example_1
        // bitmap files are little-endian, least significant values come first
        
        // --- BMP header ---
        // "BM" ID field
        List<byte> result = [0x42, 0x4D];
        
        // size of the BMP file (54 is the header size)
        result.AddRange(UIntToLittleEndianByteArray((width * height * 4) + 54, 4));
        
        // unused
        result.AddRange([0x00, 0x00, 0x00, 0x00]);
        
        // offset where bitmap data starts
        result.AddRange([0x36, 0x00, 0x00, 0x00]);
        
        // --- DIB header ---
        // size of the DIB header
        result.AddRange([0x28, 0x00, 0x00, 0x00]);
        
        // width of the bitmap in pixels
        result.AddRange(UIntToLittleEndianByteArray(width, 4));
        // height of the bitmap in pixels
        result.AddRange(UIntToLittleEndianByteArray(height, 4));
        
        // color planes
        result.AddRange([0x01, 0x00]);
        // bits per pixel (24)
        result.AddRange([0x18, 0x00]);
        
        // unused
        result.AddRange([0x00, 0x00, 0x00, 0x00]);
        
        // size of the raw bitmap data
        result.AddRange(UIntToLittleEndianByteArray(width * height * 4, 4));
        
        // width of print resolution (unused)
        result.AddRange([0x13, 0x0B, 0x00, 0x00]);
        // height of print resolution (unused)
        result.AddRange([0x13, 0x0B, 0x00, 0x00]);
        
        // number of colors in the palette
        result.AddRange([0x00, 0x00, 0x00, 0x00]);
        // important colors (0 means all are important)
        result.AddRange([0x00, 0x00, 0x00, 0x00]);
        
        // --- image data ---

        for (int y = 0; y < height; y++)
        {
            List<byte> row = [];
            
            for (int x = 0; x < width; x++)
            {
                byte[] pixel = [pixels[y * width + x].b, pixels[y * width + x].g, pixels[y * width + x].r];
                row.AddRange(pixel);
            }
            
            // padding for 4-byte alignment
            for (int length = row.Count % 4; length > 0; length--)
            {
                row.Add(0x00);
            }
            
            result.AddRange(row);
        }

        return result.ToArray();
    }

    internal static byte[] Encode(Color[] pixels, uint width, uint height)
    {
        return Encode(pixels.Select(x => (Color32)x.linear).ToArray(), width, height);
    }
}