using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Panda
{
    public class PandaInfo
    {
        public int Id { get; set; }
        public int xCoord;
        public int yCoord;
        public string Sex { get; }
        public bool paired;
        public PandaInfo(int xCoord, int yCoord, string sex, int id)
        {
            this.Id = id;
            this.xCoord = xCoord;
            this.yCoord = yCoord;
            this.Sex = sex;
        }

    }

    public class Pair
    {
        public PandaInfo Male { get; set; }
        public PandaInfo Female { get; set; }
        public double Distance { get; set; }

        public Pair(PandaInfo male, PandaInfo female, double distance)
        {
            Male = male;
            Female = female;
            Distance = distance;
        }
    }
    public static class PandaDb
    {
        public static List<PandaInfo> pandas = new List<PandaInfo>();
        public static void Add(PandaInfo panda) => pandas.Add(panda);

        public static void Output()
        {
            Console.WriteLine($"Total pandas count: {pandas.Count}");

        }

    }
}
