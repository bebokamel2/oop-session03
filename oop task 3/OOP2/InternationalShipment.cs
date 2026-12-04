using System;
using System.Collections.Generic;
using System.Text;

namespace OOP3
{
    internal class InternationalShipment : Shipment
    {
        private string destinationCountry;

        private decimal customsFee;

        public  decimal CustomFee
        {
            get { return CustomFee; }
            set 
            {
                if (CustomFee <= 0)
                    throw new ArgumentException("must be greater than or equal 0");
            }
        }

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set 
            { if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentNullException("invalid value");
            }
        }

        public InternationalShipment(string DestinationCountry,decimal CustomsFee,string trackingCode, string description, int weight, int deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            customsFee = CustomsFee;
            destinationCountry = DestinationCountry;
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomFee;
            }
        }
        public virtual void GenerateCustomsReport()
        {

        }
        public override string PrintShipment()
        {
            return $" Country Adress : {DestinationCountry} : CustomFee {customsFee}" ;
            
        }
    }
}
