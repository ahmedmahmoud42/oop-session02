using System;
using System.Collections.Generic;
using System.Text;

namespace Session_07.Structs
{
    internal class DeliveryCenter
    {
        #region Fields
        public string CenterName{ get; set; }
        private Shipment[] shipments;
        #endregion
        #region Constructor
        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
        }
        #endregion
        #region Indexers
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];
                return default;
            }
          
        }

        #endregion
        #region Methods
        public bool AddShipment(Shipment ship)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = ship;
                    return true;
                }
            }

            return false;
        }
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }

            }
            return false;
        }
        public void PrintAllShipment()
        {
            foreach (Shipment s in shipments)
            {
                if (s == null)
                    continue;

                s.PrintShipment();  

                if (s is ExpressShipment ex)
                {
                    Console.WriteLine($"Extra Fee : {ex.ExtraFee}");
                    Console.WriteLine($"Estimated Cost : {ex.EstimatedCost}");
                }
                else if (s is InternationalShipment inter)
                {
                    Console.WriteLine($"Destination Country : {inter.DestinationCountry}");
                    Console.WriteLine($"Custom Fee : {inter.CustomFee}");
                    Console.WriteLine($"Estimated Cost : {inter.EstimatedCost}");
                }
                else
                {
                    Console.WriteLine($"Estimated Cost : {s.EstimatedCost}");
                }

                Console.WriteLine("-------------------------------------------------------");
            }
        }
        #endregion

    }
}
