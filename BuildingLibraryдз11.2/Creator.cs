using System;
using System.Collections;

namespace BuildingLibrary
{
    public class Creator
    {
        private static Hashtable _buildings = new Hashtable();

        private Creator() { } 

        public static int CreateBuild()
        {
            var building = new Building();
            _buildings.Add(building.Id, building);
            return building.Id;
        }

        public static int CreateBuild(double height, int floors, int apartments, int entrances)
        {
            var building = new Building(height, floors, apartments, entrances);
            _buildings.Add(building.Id, building);
            return building.Id;
        }

        public static Building GetBuild(int id)
        {
            return _buildings.ContainsKey(id) ? (Building)_buildings[id] : null;
        }

        public static bool DeleteBuild(int id)
        {
            if (_buildings.ContainsKey(id))
            {
                _buildings.Remove(id);
                return true;
            }
            return false;
        }
        public static void PrintAll()
        {
            Console.WriteLine($"\n--- Всего зданий: {_buildings.Count} ---");
            foreach (DictionaryEntry entry in _buildings)
            {
                Console.WriteLine(entry.Value);
            }
        }
    }
}