using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GME1011_A4
{
    internal class GoldManager
    {
        private float gold;

        public GoldManager()
        {
            gold = 0.0f;
        }
        public int GetGold()
        {
            return (int)Math.Floor(gold);
        }
        public void AddGold(float amount)
        {
            gold += amount;
        }

        public void RemoveGold(float amount)
        {
            gold -= amount;
            if (gold < 0) gold = 0;
        }
    }
}

