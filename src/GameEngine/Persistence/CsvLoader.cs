using GameEngine.World;  // <- gives access to Hex
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GameEngine.Persistence
{
    public static class CsvLoader
    {
        public static List<Hex> LoadHexes(string filePath)
        {
            var hexes = new List<Hex>();
            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines.Skip(1))
            {
                var parts = line.Split(',');
                hexes.Add(new Hex
                {
                    ID = int.Parse(parts[0]),
                    Q  = int.Parse(parts[1]),
                    R  = int.Parse(parts[2]),
                    S  = int.Parse(parts[3])
                });
            }

            return hexes;
        }
    }
}