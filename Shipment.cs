using System;
using System.Collections.Generic;
using System.Text;

namespace Session07Task
{
    internal class Shipment
    {

        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;



        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }

        public string Description
        {
            get
            {
                return description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;

                }
            }
        }
        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;

                }

            }
        }
        public DeliveryAddress Destination { get; set; }
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5); }
        }

        #region 2. Add constructor overloading to Shipment:



        public Shipment(string trackingcode)
        {
            trackingCode = trackingcode;
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = default;
        }



        public Shipment(string trackingcode, string descrip, double weightt, decimal deliveryFees, DeliveryAddress dest)
        {
            trackingCode = trackingcode;
            description = descrip;
            weight = weightt;
            deliveryFee = deliveryFees;
            Destination = dest;
        }

        #endregion

        #region 3. Add the following methods to Shipment:


        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }


        public virtual void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight);
            Console.WriteLine("Delivery Fee: " + DeliveryFee);
            Console.WriteLine("Destination: " + Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost);
        }


        #endregion
    }
}
