using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class DeliveryCenter
    {
        public string CenterName { get; set; }
        private Shipment[] shipments = new Shipment[20];

        public Driver driver { get; set; }

        public Shipment this[int index]
        
        {
            get 
            {
                if (index < 0 || index >= shipments.Length)
                {
                    throw new IndexOutOfRangeException("Index is out of range.");
                }
                return shipments[index];
            }

            set
            { 
                if(index < 0 || index >= shipments.Length)
                {
                    throw new IndexOutOfRangeException("Index is out of range.");
                }
                shipments[index] = value;

            }

        }

        public Shipment this[string trackingNumber]
{
    get
    {
        foreach (Shipment shipment in shipments)
        {
            if (shipment != null &&
                shipment.trackingcode == trackingNumber)
            {
                return shipment;
            }
        }

        return null;
    }
}


        public bool RemoveShipment(string trackingNumber)
        { 
            for(int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] !=null && shipments[i].trackingcode==trackingNumber)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;

        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;    
                }
            }
            return false;



        }

        public void PrintAllShipments()
        {
            foreach (var item in shipments)
            {
                if(item != null)
                {

                    Console.WriteLine(item.PrintShipment());
                    Console.WriteLine("-----------------------------");
                }
            }
        }




    }
}
