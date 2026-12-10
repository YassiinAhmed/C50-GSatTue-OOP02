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

            #endregion
        }
    }
}
