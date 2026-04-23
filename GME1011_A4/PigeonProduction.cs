using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace GME1011_A4
{
    internal class PigeonProduction
    {
        // superclass for all pigeons
        protected string name;
        protected string type;
        protected float productionSpeed;
        protected int BaseCost = 30;
        protected float CostMultiplierPerPigeon = 0.6f;
        // production formula: goldPerSecond = productionBase * productionMultiplier * count
        protected float productionBase = 1f;
        protected float productionMultiplier = 1f;
        protected List<string> defaultNames;
        private static readonly Random rnd = new Random();

        protected List<string> currentPigeons;
        protected int costPerUnit;

        //default struct
        public PigeonProduction()
        {
            this.name = SetName();
            this.currentPigeons = new List<string>();
        }

        //set pigeon names
        protected virtual string SetName()
        {
            defaultNames = new List<string>
            {
                "Sir Coo-a-lot",
                "Beakoncé",
                "Wingston Churchill",
                "Feather Locklear",
                "Plume Dexter",
                "Pigeon McPigeonface",
                "Coo-per",
                "Lord of the Wings",
                "Coo-balt",
                "Featherstone",
                "Beaky Blinder",
                "Coo 'n' Tell",
                "Olive the Pigeon",
                "Puff the Magic Pigeon",
                "Hugh Feathers",
                "Billie Holliday (Cooing Edition)",
                "Captain Coocaw",
                "Gulliver (Not a Gull)",
                "Skylar the Scavenger",
                "Pebble Picker"
            };

            int index = rnd.Next(defaultNames.Count);

            name = defaultNames[index];
            return name;
        }

        public virtual void AddPigeon() //mutator
        {
            currentPigeons.Add(SetName());
        }

        public virtual void SellPigeon() //mutator (unused)
        {
            if (currentPigeons.Count > 0)
            {
                currentPigeons.RemoveAt(0);
            }
        }

        public virtual string GetPigeonInfo() //accessor
        {
            return $"Name: {name}\nPigeon Type: {type}";
        }

        public virtual int GetPigeonCount() //accessor
        {
            return currentPigeons.Count;
        }

        public virtual int GetCostPerUnit() //accessor
        {
            return costPerUnit;
        }

        public virtual int GetCostForCount(int existingCount) //accessor
        {
            return (int)(BaseCost * (1 + CostMultiplierPerPigeon * existingCount));
        }

        public virtual float GetProductionSpeed() //accessor
        {
            return productionSpeed;
        }
        public virtual float GetGoldPerSecond(int existingCount) //accessor
        {
            return productionBase * productionMultiplier * existingCount;
        }
    }
}
