using System;
using BuildingLibrary; 

namespace BuildingTest
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int id1 = Creator.CreateBuild(50.5, 15, 120, 4);
            int id2 = Creator.CreateBuild(12.0, 4, 16, 2);

            Console.WriteLine($"Созданы здания: {id1}, {id2}");

            Building b1 = Creator.GetBuild(id1);
            if (b1 != null)
            {
                Console.WriteLine($"Данные здания №{id1}: {b1}");
                Console.WriteLine($"Высота этажа: {b1.GetFloorHeight()}м");
            }
            Building b2 = Creator.GetBuild(id2);
            if (b2 != null)
            {
                Console.WriteLine($"\nДанные здания №{id2}: {b2}");
            }

            Console.WriteLine($"\nУдаление здания №{id2}...");
            Creator.DeleteBuild(id2);
            Creator.PrintAll();
            Console.ReadKey();
        }
    }
}
