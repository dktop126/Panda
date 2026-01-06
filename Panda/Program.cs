using Panda;
using System;
using System.Collections.Generic;
using System.Linq;

public class Programm
{
    public static void Main()
    {
        var count = 1;
        while (true)
        {
            string input = Console.ReadLine();
            if (input == "end") break;
            string[] elements = input.Split(" ");
            PandaDb.Add(new PandaInfo(Int32.Parse(elements[0]), Int32.Parse(elements[1]), elements[2], count));
            count++;
        }
        List<PandaInfo> males = new List<PandaInfo>();
        List<PandaInfo> females = new List<PandaInfo>();
        List<Pair> pairs = new List<Pair>();

        foreach (PandaInfo panda in PandaDb.pandas)
        {
            if (panda.Sex == "male")
                males.Add(panda);
            else
                females.Add(panda);
        }
        while (males.Count > 0 && females.Count > 0)
        {
            var min = 100000.00;
            int mId = 10;
            int fId = 10;
            for (int i = 0; i < males.Count; i++)
            {
                for (int j = 0; j < females.Count; j++)
                {
                    var distance = Math.Round(Math.Sqrt(Math.Pow((males[i].xCoord - females[j].xCoord), 2) + Math.Pow((males[i].yCoord - females[j].yCoord), 2)), 2);
                    if (distance < min)
                    {
                        min = distance;
                        mId = i; fId = j;
                    }
                }
            }
            pairs.Add(new Pair(males[mId], females[fId], min));
            males.Remove(males[mId]);
            females.Remove(females[fId]);

        }
        List<PandaInfo> lonely = males.Concat(females).ToList();

        PandaDb.Output();
        foreach (var panda in lonely)
        {
            Console.WriteLine($"Lonely {panda.Sex} panda at X: {panda.xCoord}, Y: {panda.yCoord}");
        }
        foreach (var pair in pairs)
        {
            Console.WriteLine($"Pandas pair at distance {pair.Distance}, male panda at X: {pair.Male.xCoord}, Y: {pair.Male.yCoord}, female panda at X: {pair.Female.xCoord}, Y: {pair.Female.yCoord}");
        }
    }
}

}