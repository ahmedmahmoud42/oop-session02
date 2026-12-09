using System;
using System.Collections.Generic;
using System.Text;

namespace Session_07.Structs
{
    internal struct DeliveryAddress
    {
        #region Properties
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }
        #endregion
        #region Constructor
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        #endregion
        #region Methods
        public string GetFullAddress() => $"City : {City}\nStreet : {Street}\nBuilding Number : {BuildingNumber}";

        #endregion
    }
}
