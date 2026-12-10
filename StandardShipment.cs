using System;
using System.Collections.Generic;
using System.Text;

namespace Session07Task
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingcode, string descrip, double weightt, decimal deliveryFees, DeliveryAddress dest)
            : base(trackingcode, descrip, weightt, deliveryFees, dest)
        {

        }
        public override void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + "KG");
            Console.WriteLine("Delivery Fee: " + DeliveryFee + "EGP");
            Console.WriteLine("Estimated Cost: " + EstimatedCost + "EGP");

        }
    }
}
