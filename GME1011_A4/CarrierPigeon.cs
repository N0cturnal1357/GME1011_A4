using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GME1011_A4
{
    internal class CarrierPigeon : PigeonProduction
    {
        public CarrierPigeon() : base()
        {
            productionBase = 0.8f;
            productionMultiplier = 1.5f;
            productionSpeed = 1 + CostMultiplierPerPigeon * currentPigeons.Count;
            costPerUnit = 50;
            CostMultiplierPerPigeon = 0.6f;
            type = "CarrierPigeon";
        }

        public override int GetCostForCount(int existingCount)
        {
            return (int)(costPerUnit * (1 + CostMultiplierPerPigeon * existingCount));
        }
    }
}
