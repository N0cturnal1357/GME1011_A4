using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace GME1011_A4
{

    // button struct for purchasing pigeons
    internal class PigeonButton
    {
        public Rectangle Area;
        public int ScaleX = 3;
        public Texture2D Texture;
        public Texture2D Background;
        public string Label = "";
        public Func<int, int> CostFunc;
        public Func<PigeonProduction> Factory;
        public Func<PigeonProduction, bool> IsMatch;
        public bool Pressed = false;
    }
}
