using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class Shipment
    {
        private string Trackingcode;

        private string  Description;

        private double Weight;
        private decimal Deliveryfee;

        private DeliveryAddress deliveryAddress;



        public Shipment(string trackingcode):this(trackingcode, "unknown", 1, 50, new DeliveryAddress())
        {
            //Trackingcode = trackingcode;
            //Description = "unknown";
            //Weight = 1;
            //Deliveryfee = 50;
            //deliveryAddress= "deliveryfee";

        }

        public Shipment(string trackingcode, string description, double weight, decimal deliveryfee, DeliveryAddress deliveryaddress)
        {
            if (string.IsNullOrWhiteSpace(trackingcode))
            {
                throw new ArgumentException("Tracking code cannot be null or empty.", nameof(trackingcode));
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Description cannot be null or empty.", nameof(description));
            }

            if (weight <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(weight), "Weight must be greater than zero.");
            }

            if (deliveryfee <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(deliveryfee), "Delivery fee must be greater than zero.");
            }

            Trackingcode = trackingcode;
           this.Description = description;
           this.Weight = weight;
            this.Deliveryfee = deliveryfee;
            this.deliveryAddress = deliveryaddress;
        }





        public string trackingcode 
        { get =>   Trackingcode;  }

        public string description
            {
            get => Description;
              set
            {
                if (!string.IsNullOrWhiteSpace(value)) { 
                    Description = value;

            }
            }
                }
        public double weight
        {
            get => Weight;
            set
            {
                if (value >0)
                {
                    Weight = value;
                }
            }
        }

        public decimal deliveryfee
        {
            get => Deliveryfee;
           private set
            {
                if (value>0)
                {
                    Deliveryfee = value;
                }
            }
        }

        public DeliveryAddress Destination
        {
            get => deliveryAddress;
            set => deliveryAddress = value;
        }
        //
      //virtual to allow use derived
        public virtual decimal EstimatedCost
        {
            get => deliveryfee + ((decimal)weight * 5);
        }


        public string UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            { 
              deliveryfee = newFee;
                return $"Delivery fee updated to {newFee:C}.";
            }
            return "Invalid delivery fee. Please enter a positive value.";
        }

        public virtual string PrintShipment()
        {
            return $"Tracking Code: {trackingcode}\n" +
                   $"Description: {description}\n" +
                   $"Weight: {weight} kg\n" +
                   $"Delivery Fee: {deliveryfee:C}\n" +
                   $"Destination: {Destination.GetFullAddress()}\n" +
                   $"Estimated Cost: {EstimatedCost:C}";
        }

        public void updateweight(double newWeight)
        {
            if (newWeight > 0)
            {
                weight = newWeight;
            }
        }
        public void updateweight(double newWeight,double extrapackingweight)
        {
            
                weight = newWeight + extrapackingweight;
            
        }





    }
}
