using Session_07.Structs;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Security.Principal;
using System.Threading.Channels;
using System.Xml;


namespace Session_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01

            #region Question 01

            // a) What is the difference between a class and a struct?
            // Struct :
            // - Value Type 
            // - Stored in Stack
            // - Copies The Value
            // - Parameterless Constructor (Default Constructor) Always Exist 
            // - Can't Provid Inheritance
            // - Can't Be Null (Unless Nullable Struct?)

            //Class : 
            // - Reference Type
            // - Stored in Heap (Reference in The Stack)
            // - Copies The Reference 
            // - Parameterlass Constructor  (Default Constructor)  Will Removed If There is Parametrized Constructor
            // - Provid Inheritance
            // - Can Be Null

            // b) Why are classes more suitable than structs for large applications?
            // - Inheritance and Polymorphism : This allows you to build complex relationships between objects.

            // - Better for Complex Objects :
            // Have many properties and methods.
            // Share common behavior through inheritance.
            // Need to be passed around without copying their entire value.
            // Have an identity and a lifecycle.

            // - Performance and Memory
            // Structs are not automatically faster than classes.
            // Copying a large struct can be expensive because its value is copied.
            // Copying a class reference is relatively cheap.
            // Classes involve object allocation and garbage collection.
            // Structs can be useful for small, simple values.

            #endregion
            #region Question 02

            // a) Which class is the parent class ? Class Shipment
            // b) Which class is the child class ? Class ExpressShipment
            // c) What members are inherited by ExpressShipment ? TrackingCode
            // d) Why is inheritance better than duplicating the same code in multiple classes ?
            // Single source of truth   : When shared method or field changes,I update parent class once instead of Updating every copyied class.
            // Fewer bugs and drift     : Duplicated code gets partially updated, leaving subtle inconsistencies across classes.
            // Cleaner, shorter classes : Child classes stay focused on what makes them unique while inheriting common behavior.
            // Polymorphism support


            #endregion

            #endregion
            #region Part 02


            Console.WriteLine("=========== Standard Shipmemt ==================");
            #region Standard
            string stdtrackingCode;
            do
            {
                Console.Write("Tracking Code : ");
                stdtrackingCode = Console.ReadLine();
            } while (int.TryParse(stdtrackingCode, out int z) || string.IsNullOrWhiteSpace(stdtrackingCode));

            string stddescription;
            do
            {
                Console.Write("Description : ");
                stddescription = Console.ReadLine();
            } while (int.TryParse(stddescription, out int z) || string.IsNullOrWhiteSpace(stddescription));
            double stdweight;
            do
            {
                Console.Write("Weight : ");

            } while (!double.TryParse(Console.ReadLine(), out stdweight) || stdweight <= 0);

            decimal stddeliveryFee;
            do
            {
                Console.Write("Delivery Fee : ");

            } while (!decimal.TryParse(Console.ReadLine(), out stddeliveryFee) || stddeliveryFee <= 0);
            #endregion
            Console.WriteLine("=========== Express Shipmemt ==================");
            #region Express
            string exstrackingCode;
            do
            {
                Console.Write("Tracking Code : ");
                exstrackingCode = Console.ReadLine();
            } while (int.TryParse(exstrackingCode, out int z) || string.IsNullOrWhiteSpace(exstrackingCode));

            string exsdescription;
            do
            {
                Console.Write("Description : ");
                exsdescription = Console.ReadLine();
            } while (int.TryParse(exsdescription, out int z) || string.IsNullOrWhiteSpace(exsdescription));
            double exsweight;
            do
            {
                Console.Write("Weight : ");

            } while (!double.TryParse(Console.ReadLine(), out exsweight) || exsweight <= 0);

            decimal exsdeliveryFee;
            do
            {
                Console.Write("Delivery Fee : ");

            } while (!decimal.TryParse(Console.ReadLine(), out exsdeliveryFee) || exsdeliveryFee <= 0);
            decimal extraFee;
            do
            {
                Console.Write("Extra Fee : ");

            } while (!decimal.TryParse(Console.ReadLine(), out extraFee) || extraFee <= 0);
            #endregion
            Console.WriteLine("=========== International Shipmemt ==================");
            #region Interenational
            string inttrackingCode;
            do
            {
                Console.Write("Tracking Code : ");
                inttrackingCode = Console.ReadLine();
            } while (int.TryParse(inttrackingCode, out int z) || string.IsNullOrWhiteSpace(inttrackingCode));

            string intdescription = null;
            do
            {
                Console.Write("Description : ");
                intdescription = Console.ReadLine();
            } while (int.TryParse(intdescription, out int z) || string.IsNullOrWhiteSpace(intdescription));
            double intweight;
            do
            {
                Console.Write("Weight : ");

            } while (!double.TryParse(Console.ReadLine(), out intweight) || intweight <= 0);

            decimal intdeliveryFee;
            do
            {
                Console.Write("Delivery Fee : ");

            } while (!decimal.TryParse(Console.ReadLine(), out intdeliveryFee) || intdeliveryFee <= 0);


            string destinationCountry;
            do
            {
                Console.Write("Destination Country : ");
                destinationCountry = Console.ReadLine();
            } while (int.TryParse(destinationCountry, out int z) || string.IsNullOrWhiteSpace(destinationCountry));

            decimal customFee;
            do
            {
                Console.Write("Custom Fee : ");

            } while (!decimal.TryParse(Console.ReadLine(), out customFee) || customFee <= 0);
            #endregion

            StandardShipment standard = new StandardShipment(stdtrackingCode, stddescription, stdweight, stddeliveryFee);
            ExpressShipment express = new ExpressShipment(exstrackingCode, exsdescription, exsweight, exsdeliveryFee, customFee);
            InternationalShipment international = new InternationalShipment(inttrackingCode, intdescription, intweight, intdeliveryFee, destinationCountry, customFee);

            Console.Clear();
            string centerName;
            do
            {
                Console.Write("Enter Delivery Center Name : ");
                centerName = Console.ReadLine();
            } while (int.TryParse(centerName, out int z) || string.IsNullOrWhiteSpace(centerName));
            DeliveryCenter center = new DeliveryCenter(centerName);

            if (center.AddShipment(standard))
                Console.WriteLine("Shipment Added Successfully.");
            else
                Console.WriteLine("Delivery Center Is Full.");

            if (center.AddShipment(express))
                Console.WriteLine("Shipment Added Successfully.");
            else
                Console.WriteLine("Delivery Center Is Full.");

            if (center.AddShipment(international))
                Console.WriteLine("Shipment Added Successfully.");
            else
                Console.WriteLine("Delivery Center Is Full.");


            Console.WriteLine("====================================================================");
            Console.WriteLine($"Delivery Center : {center.CenterName} Center");
            Console.WriteLine("====================================================================");


            Console.WriteLine("========== Standard Shipment ==========");
            center[0].PrintShipment();
            Console.WriteLine($"Estimated Cost : {standard.EstimatedCost}");

            Console.WriteLine("-------------------------------------------------------");


            Console.WriteLine("========== Express Shipment ==========");
            center[1].PrintShipment();
            Console.WriteLine($"Extra Fee : {express.ExtraFee}");
            Console.WriteLine($"Estimated Cost : {express.EstimatedCost}");

            Console.WriteLine("-------------------------------------------------------");

            Console.WriteLine("========== International Shipment ==========");
            center[2].PrintShipment();
            Console.WriteLine($"Destination Country : {international.DestinationCountry}");
            Console.WriteLine($"Custom Fee : {international.CustomFee}");
            Console.WriteLine($"Estimated Cost : {international.EstimatedCost}");
            Console.WriteLine("-------------------------------------------------------");

            string trackingCode;
            Console.Write("Enter Tracking Code to Reomve : ");
            trackingCode = Console.ReadLine();
            if (center.RemoveShipment(trackingCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment Not Found.");
            Console.WriteLine("=========================================================");



            center.PrintAllShipment();

            #endregion













        }
    }
}
