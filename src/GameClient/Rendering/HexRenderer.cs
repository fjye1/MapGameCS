using System;           // gives you Math, Convert, etc.
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using GameEngine.World;
using GameEngine.Persistence;

public class HexRenderer
{
    public List<Hex> Hexes { get; private set; }
    private Texture2D _hexTexture;

    public HexRenderer(Texture2D hexTexture)
    {
        _hexTexture = hexTexture;

        Hexes = HexLoader.LoadHexes(@"C:\Users\Frede\Desktop\MapGameCS\src\GameClient\Content\hexes.csv"); // load hexes

        int hexRadius = 15;
        foreach (var hex in Hexes)
        {
            float x = 1.5f * hexRadius * hex.Q;
            float y = (float)(Math.Sqrt(3) * hexRadius * (hex.R + hex.Q / 2.0));
            hex.ScreenPosition = new Vector2(x, y);
        }
    }

    public void Draw(SpriteBatch sb, Vector2 offset)
    {
        foreach (var hex in Hexes)
        {
            sb.Draw(_hexTexture, hex.ScreenPosition + offset, Color.White);
        }
    }
}