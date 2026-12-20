using System;
using System.Collections.Generic;
using System.Text;

namespace OOP1
{
    public class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }
        public DeliveryAddress()
        {
            City = "city1";
            Street = "street2";
            BuildingNumber = 5;
        }

        public DeliveryAddress(string city, string street,int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return ($"Address >> city is {City},street is {Street}, building number is {BuildingNumber}");
        }
        public void SetBuildingNumber(int buildingNumber)
        {
            BuildingNumber = buildingNumber;
        }
        public DeliveryAddress DeepCopy()
        {
            return new DeliveryAddress(City, Street, BuildingNumber);

        }


    }
}
