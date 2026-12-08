using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingcode, string description, double weight, decimal deliveryfee, DeliveryAddress deliveryaddress, string destinationCountry, decimal customsFee) : base(trackingcode, description, weight, deliveryfee, deliveryaddress, destinationCountry, customsFee)
        {
        }

        public sealed override string GenerateCustomsReport()
        {
            return "GenerateCustomsReport";

        }

    }
}
