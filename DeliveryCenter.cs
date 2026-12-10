using System;
using System.Collections.Generic;
using System.Text;

namespace Session07Task
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments;
        public string CenterName { get; private set; }


        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
        }

        public bool AddShipment(Shipment s)
        {
            if(shipments == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if(shipments[i] == null)
                {
                    shipments[i] = s;
                    return true;
                }
            }
            return false;
        }

        public Shipment this[int index]
        {
            get
            {
                if (shipments == null)
                    return default;

                if (index < 0 || index >= shipments.Length)
                    return default;

                return shipments[index];
            }
            set
            {
                if (shipments == null)
                    return;

                if (index < 0 || index >= shipments.Length)
                    return;

                shipments[index] = value;
            }
        }

        public Shipment this[string code]
        {
            get
            {
                if (shipments == null)
                    return default;

                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == code)
                        return shipments[i];
                }
                return default;
            }
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode) || shipments == null)
            {
                return false;
            }
            for (int i = 0; i < shipments.Length; i++)
            {
                if(shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                    
                }
              
            }
            
            return false;
        }

        public void PrintAllShipments()
        {
            if(shipments == null) {  return; }
            for(int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine($"==== {shipments[i].GetType().Name}====");
                    shipments[i].PrintShipment();
                    Console.WriteLine();
                    Console.WriteLine("----------------------------");
                }
            }
        }



    }
}
