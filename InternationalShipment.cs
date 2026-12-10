using System;
using System.Collections.Generic;
using System.Text;

namespace Session07Task
{
    internal class InternationalShipment : Shipment
    {
        //DestinationCountry string
        //   CustomsFee decimal
        public string DestinationCountry { get => DestinationCountry;

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    DestinationCountry = value;
                }
            }
        
        }
        public decimal CustomsFee { get;

            set
            {
                if (CustomsFee >= 0)
                    CustomsFee = value;
            }
            
            
        }
        public InternationalShipment(string trackingcode, string descrip, 
            double weightt, decimal deliveryFees, DeliveryAddress dest, string Destinationcountry 
            , decimal CustomsFees ) : base(trackingcode, descrip, weightt, deliveryFees, dest)
        {
           DestinationCountry = Destinationcountry;
            CustomsFee = CustomsFee;
        }

        public override decimal EstimatedCost => (base.EstimatedCost) + CustomsFee;
        public override void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + "KG");
            Console.WriteLine("Delivery Fee: " + DeliveryFee + "EGP");
            Console.WriteLine("Destination Country: " + Destination);
            Console.WriteLine("Customs Fee: " + CustomsFee + "EGP");
            Console.WriteLine("Estimated Cost: " + EstimatedCost + "EGP");
        }

    }
}
