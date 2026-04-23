using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GME1011_A4
{
    internal class AutoPigeon : PigeonProduction
    {
        //AutoPigeons subclass, inherits from PigeonProduction superclass
        public AutoPigeon() : base()
        {
            productionBase = 0.5f;
            productionMultiplier = 1.2f;
            productionSpeed = 1 + CostMultiplierPerPigeon * currentPigeons.Count;
            costPerUnit = 30;
            CostMultiplierPerPigeon = 0.6f;
            type = "AutoPigeon";
        }

        public override int GetCostForCount(int existingCount)
        {
            // scale cost starting from costPerUnit (initial 50)
            return (int)(costPerUnit * (1 + CostMultiplierPerPigeon * existingCount));
        }
    }
}
