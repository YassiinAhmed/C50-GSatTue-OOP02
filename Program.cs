using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Threading.Channels;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Session07Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions

            #region Question 1
            // a) What is the difference between a class and a struct?
            // b) Why are classes more suitable than structs for large applications?
            // Answers:-
            // a) Class: reference type , stored in heap, support inheritance
            // Struct:  value type , stored in stack , no inheritance, best for small and simple data

            //b) Because classes supports inheritance and polymerphism , which big systems need

            #endregion
            #region Question 2
            //a) Which class is the parent class?
            //Shipment Class

            //b) Which class is the child class?
            //ExpressShipment

            //c) What members are inherited by ExpressShipment? 
            // ExpressShipment Inherit TrackingCode property from Shipment and can use its property: ExtraFee.

            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //Because Inheritance reduces code duplication and we can mantain the code easily.

            #endregion
            #endregion
            #region Part 02 : Practical
            #region 5. In Main Build a Console Application that performs the following:
            // 1. Create a DeliveryCenter.
            // 2.Read the center name from the user.
            // 3.Create one StandardShipment.
            // 4.Create one ExpressShipment.
            // 5.Create one InternationalShipment.
            // 6.Read all shipment data from the user.
            // 7.Add the shipments to the delivery center.
            // 8.Print all shipments.
            // 9.Search for a shipment using the existing tracking code indexer.
            // 10.Remove one shipment using its tracking code.
            // 11.Print the remaining shipments.
            #region 1 , 2
            Console.WriteLine("Enter Delivery Center Name:");
            string name = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(name);
            #endregion
            #region 3.Create one StandardShipment, 6
            Console.WriteLine("Tracking Code: ");
            string stcode = Console.ReadLine();
            Console.WriteLine("Description: ");
            string stdescrip = Console.ReadLine();
            Console.WriteLine("Weight: ");
            double stweight = double.Parse(Console.ReadLine());
            Console.WriteLine("Delivery Fees: ");
            decimal stdeliveryFees = decimal.Parse(Console.ReadLine());
            DeliveryAddress dest = DeliveryAddress.ReadAddress();
            StandardShipment standardShipment = new StandardShipment(stcode,
                stdescrip, stweight, stdeliveryFees, dest);


            #endregion
            #region 4.Create one ExpressShipment, 6
            Console.WriteLine("Tracking Code: ");
            string excode = Console.ReadLine();
            Console.WriteLine("Description: ");
            string exdescrip = Console.ReadLine();
            Console.WriteLine("Weight: ");
            double exweight = double.Parse(Console.ReadLine());
            Console.WriteLine("Delivery Fees: ");
            decimal exdeliveryFees = decimal.Parse(Console.ReadLine());
            DeliveryAddress destination = DeliveryAddress.ReadAddress();
            Console.WriteLine("Extra Fees: ");
            decimal extrafees = decimal.Parse(Console.ReadLine());
            ExpressShipment expressShipment = new ExpressShipment(excode, exdescrip, exweight,
                exdeliveryFees, destination, extrafees);


            #endregion
            #region 5.Create one InternationalShipment, 6
            Console.WriteLine("Tracking Code: ");
            string interCode = Console.ReadLine();
            Console.WriteLine("Description: ");
            string interDescrip = Console.ReadLine();
            Console.WriteLine("Weight: ");
            double interWeight = double.Parse(Console.ReadLine());
            Console.WriteLine("Delivery Fees: ");
            decimal interDeliveryFees = decimal.Parse(Console.ReadLine());
            DeliveryAddress d = DeliveryAddress.ReadAddress();
            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine();
            Console.Write("Customs Fees: ");
            decimal customsfees = decimal.Parse(Console.ReadLine());

            InternationalShipment internationalShipment = new InternationalShipment(interCode, interDescrip,
               interWeight, interDeliveryFees, d, destinationCountry, customsfees);

            #endregion
            #region 7. Add the shipments to the delivery center.
            Shipment[] shipments = { standardShipment, expressShipment, internationalShipment };
            foreach (Shipment shipment in shipments)
            {
                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment Added Successfuly");
                }
                else
                {
                    Console.WriteLine("Cannot be Added because the delivery center is full");
                }
            }
            #endregion
            #region 8.Print all shipments.
            center.PrintAllShipments();
            #endregion
            #region 9.Search for a shipment using the existing tracking code indexer.
            // 
            Console.WriteLine("Enter Tracking Code: ");
            string code = Console.ReadLine();
            Shipment found = center[code];
            if(found != null)
            {
                Console.WriteLine("Tracking Code is Found");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Tracking Code Not Found");
            }


            #endregion
            #region 10. Remove one shipment using its tracking code.
            //
            Console.WriteLine("Enter Tracking Code To Remove: ");
            string removecode = Console.ReadLine();
            
            if(center.RemoveShipment(removecode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment is not found");
            }


            #endregion
            #region 11. Print the remaining shipments
            Console.WriteLine("============================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("============================");
            center.PrintAllShipments();
            #endregion
            #endregion
            #endregion
        }
    }
}
