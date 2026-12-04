using System;
using System.Collections.Generic;
using System.Text;

namespace OOP3
{
    internal class ExpressShipment : Shipment
    {
        private decimal extraFee;
		

		public  decimal ExtraFee
		{
			get { return extraFee; }
			set 
			{ 
				if(extraFee < 0 )
				{
					throw new ArgumentException("extre Fee must be greater than 0");
				}
			}
		}
        public override decimal EstimatedCost
		{
			get
			{
				return DeliveryFee + (Weight * 5) + extraFee;
			}
		}
		public ExpressShipment( decimal exraFee,string trackingCode, string description, int weight, int deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
		{
			this.extraFee = exraFee;
		}
        public override string PrintShipment()
        {
			return $"{base.PrintShipment()} + extraFee {extraFee}";
        }
    }
}
