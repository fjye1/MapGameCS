using GameEngine.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace GameClient
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D _hexTexture;
        private HexRenderer _hexRenderer;
        private MouseState _previousMouse;
        private List<Hex> _hexes;
        private float hexRadius = 15f;  // size of your hex

        private float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        // Simple point-in-hex test (rough, uses bounding circle)
        private bool IsPointInHex(Vector2 point, Vector2 hexCenter, float hexRadius)
        {
            return Vector2.Distance(point, hexCenter) <= hexRadius;
        }

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            // Set window properties
            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 720;
            Window.Title = "My Hex Game";
            Window.AllowUserResizing = true;
            _graphics.ApplyChanges();
        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _hexTexture = CreateHexTexture((int)hexRadius, Color.Black, Color.LightGray);
            _hexRenderer = new HexRenderer(_hexTexture);
            _hexes = _hexRenderer.Hexes; // assign the hex list
        }

        protected override void Update(GameTime gameTime)
        {
            var mouse = Mouse.GetState();

            if (mouse.LeftButton == ButtonState.Pressed && _previousMouse.LeftButton == ButtonState.Released)
            {
                Vector2 mousePos = new Vector2(mouse.X, mouse.Y);

                foreach (var hex in _hexes)
                {
                    if (IsPointInHex(mousePos, hex.ScreenPosition, hexRadius))
                    {
                        // This hex was clicked
                        Console.WriteLine($"Clicked Hex ID: {hex.ID} Q:{hex.Q} R:{hex.R} S:{hex.S}");
                    }
                }
            }

            _previousMouse = mouse;
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.White);

            _spriteBatch.Begin();
            _hexRenderer.Draw(_spriteBatch, new Vector2(10, 300)); // offset to center
            _spriteBatch.End();

            base.Draw(gameTime);
        }

        private Texture2D CreateHexTexture(int radius, Color border, Color fill)
        {


            int diameter = radius * 2;
            Texture2D texture = new Texture2D(GraphicsDevice, diameter, diameter);

            Color[] data = new Color[diameter * diameter];

            // Compute the 6 vertices (pointy-topped)
            Vector2[] vertices = new Vector2[6];
            for (int i = 0; i < 6; i++)
            {
                float angle = MathF.PI / 180 * (60 * i - 30); // -30 for pointy-top
                vertices[i] = new Vector2(
                    radius + radius * MathF.Cos(angle),
                    radius + radius * MathF.Sin(angle)
                );
            }



            // Fill pixels inside the polygon
            for (int y = 0; y < diameter; y++)
            {
                for (int x = 0; x < diameter; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                    if (PointInPolygon(p, vertices))
                    {
                        // check if near edge
                        if (IsNearEdge(p, vertices, 2))
                            data[y * diameter + x] = border;
                        else
                            data[y * diameter + x] = fill;
                    }
                    else
                    {
                        data[y * diameter + x] = Color.Transparent;
                    }
                }
            }

            texture.SetData(data);
            return texture;
        }

        // Simple point-in-polygon check (raycasting)
        private bool PointInPolygon(Vector2 p, Vector2[] poly)
        {
            bool inside = false;
            int j = poly.Length - 1;
            for (int i = 0; i < poly.Length; j = i++)
            {
                if (((poly[i].Y > p.Y) != (poly[j].Y > p.Y)) &&
                    (p.X < (poly[j].X - poly[i].X) * (p.Y - poly[i].Y) / (poly[j].Y - poly[i].Y) + poly[i].X))
                {
                    inside = !inside;
                }
            }
            return inside;
        }

        // Check if point is near any edge (for border)
        private bool IsNearEdge(Vector2 p, Vector2[] poly, float borderWidth)
        {
            for (int i = 0; i < poly.Length; i++)
            {
                Vector2 a = poly[i];
                Vector2 b = poly[(i + 1) % poly.Length];
                float dist = DistancePointToSegment(p, a, b);
                if (dist <= borderWidth) return true;
            }
            return false;
        }

        // Distance from point to line segment
        private float DistancePointToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            Vector2 ap = p - a;
            float t = Clamp(Vector2.Dot(ap, ab) / Vector2.Dot(ab, ab), 0f, 1f);
            Vector2 closest = a + t * ab;
            return Vector2.Distance(p, closest);
        }
    }
}