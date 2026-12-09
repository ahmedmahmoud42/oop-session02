using System;
using System.Collections.Generic;
using System.Text;

namespace Session_07.Structs
{
    internal class Shipment
    {
        #region Fields
        private string trackingCode;
        private string? description;
        private double weight;
        private decimal deliveryFee;

        #endregion
        #region Properties
        public string TrackingCode { get => trackingCode; }
        public string Description
        {
            get => description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }
        public double Weight
        {
            get => weight;
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get => deliveryFee;
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }
        public decimal EstimatedCost { get => DeliveryFee + ((decimal)Weight * 5); }
        #endregion
        #region Constructor
        public Shipment(string? trackingCode)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
                this.trackingCode = trackingCode;
            else
                this.trackingCode = "Unknown";
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
        }
        public Shipment(string? trackingCode, string description, double weight, decimal deliveryFee)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
                this.trackingCode = trackingCode;
            else
                this.trackingCode = "Unknown";
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }


        #endregion
        #region Methods
        public void UpdateDeliveryfee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Weight : {Weight}");
            Console.WriteLine($"Delivery Fee : {DeliveryFee}");
        }
        #endregion
    }
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string? trackingCode, string description, double weight, decimal deliveryFee) : base(trackingCode, description, weight, deliveryFee)
        {
        }
    }
    internal class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee{ get => extraFee ;
            set
            {
                if (value >=0)
                    extraFee = value;
            }
        }
        public ExpressShipment(string? trackingCode, string description, double weight, decimal deliveryFee, decimal extraaFee) : base(trackingCode, description, weight, deliveryFee)
        {
            ExtraFee = extraaFee;
        }
        public new decimal EstimatedCost { get => DeliveryFee + ((decimal)Weight * 5) + ExtraFee; }


    }
    internal class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customFee;

        public string DestinationCountry { get => destinationCountry;
            set 
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            } 
        }
        public decimal CustomFee { get => customFee;
            set
            {
                if (value>=0)
                    customFee = value;
            }
        }
        public new decimal EstimatedCost { get => DeliveryFee + ((decimal)Weight * 5) + CustomFee; }

        public InternationalShipment(string? trackingCode, string description, double weight, decimal deliveryFee, string destinationCountry , decimal customFee) : base(trackingCode, description, weight, deliveryFee)
        {
            DestinationCountry = destinationCountry;
            CustomFee = customFee;
        }
    }





























}
