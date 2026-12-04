using System;
using System.Collections.Generic;
using System.Text;

namespace OOP3
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, int weight, int deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }
}
