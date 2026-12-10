using System;
using System.Collections.Generic;
using System.Text;

namespace Session07Task
{
    #region 1. Create a DeliveryAddress struct with:-
    internal struct DeliveryAddress
    {



        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;

        }

        public string GetFullAddress()
        {
            return $"{City}, {Street}, {BuildingNumber}";
        }
        public static DeliveryAddress ReadAddress()
        {
            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            Console.Write("Building Number: ");
            int building = int.Parse(Console.ReadLine());

            return new DeliveryAddress(city, street, building);
        }


    }


    #endregion
}

