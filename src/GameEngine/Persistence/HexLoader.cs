using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameEngine.World; // <-- so it can see Hex

namespace GameEngine.Persistence
{
    public static class HexLoader
    {
        public static List<Hex> LoadHexes(string filePath)
        {
            var hexes = new List<Hex>();
            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines.Skip(1)) // skip header
            {
                var parts = line.Split(',');
                hexes.Add(new Hex
                {
                    ID = short.Parse(parts[0]),
                    Q = sbyte.Parse(parts[1]),
                    R = sbyte.Parse(parts[2]),
                    S = short.Parse(parts[3]),
                    // Height = short.Parse(parts[6])
                });
            }

            return hexes;
        }
    }
}