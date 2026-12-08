using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class StandardShipment:Shipment

    {
        public StandardShipment(string trackingcode, string description, double weight, decimal deliveryfee, DeliveryAddress deliveryaddress) : base(trackingcode, description, weight, deliveryfee, deliveryaddress)
        {

        }
    }
}
