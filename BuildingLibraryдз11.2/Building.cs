using System;

namespace BuildingLibrary 
{
    public class Building
    {
        private static int _lastId = 0;
        private int _id;
        private double _height;
        private int _floors;
        private int _apartments;
        private int _entrances;

        public int Id { get { return _id; } }

        internal Building()
        {
            _id = ++_lastId;
        }

        internal Building(double height, int floors, int apartments, int entrances)
        {
            _id = ++_lastId;
            _height = height;
            _floors = floors;
            _apartments = apartments;
            _entrances = entrances;
        }

        public void SetHeight(double height) { _height = height; }
        public void SetFloors(int floors) { _floors = floors; }
        public void SetApartments(int apartments) { _apartments = apartments; }
        public void SetEntrances(int entrances) { _entrances = entrances; }

        public double GetFloorHeight() { return _floors > 0 ? _height / _floors : 0; }
        public int GetApartmentsPerEntrance() { return _entrances > 0 ? _apartments / _entrances : 0; }
        public int GetApartmentsPerFloor() { return _floors > 0 ? _apartments / _floors : 0; }

        public override string ToString()
        {
            return $"Здание №{_id} | Высота: {_height}м | Этажей: {_floors} | Квартир: {_apartments} | Подъездов: {_entrances}";
        }
    }
}