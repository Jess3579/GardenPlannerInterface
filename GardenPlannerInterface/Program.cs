using System;

namespace GardenPlanner
{
    interface IGardenPlant
    {
        public string Name { get; set; }
        public int DaysToHarvest { get; set; }
        public string PlantInfo();
    }

    class Tomato : IGardenPlant
    {
        public string Name { get; set; }
        public int DaysToHarvest { get; set; }
        public string Variety { get; set; }

        public Tomato()
        {
            Name = string.Empty;
            DaysToHarvest = 0;
            Variety = string.Empty;
        }

        public Tomato(string name, int daysToHarvest, string variety)
        {
            Name = name;
            DaysToHarvest = daysToHarvest;
            Variety = variety;
        }

        public string PlantInfo()
        {
            return $"Plant: {Name}\nVariety: {Variety}\nDays to Harvest: {DaysToHarvest}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Tomato t1 = new Tomato("Tomato", 75, "San Marzano");
            Console.WriteLine(t1.PlantInfo());
        }
    }
}
