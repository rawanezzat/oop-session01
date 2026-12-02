namespace oop_session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions
            // #region Q1
            // Console.WriteLine("a) -------------------------");
            // Console.WriteLine("When a DeliveryAddress variable is copied into another variable, a copy of the data is created. Each variable has its own independent copy.\n" +
            //" Modifying the copy does not affect the original variable.    ");
            // Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------------------------------------");
            // Console.WriteLine("b) -------------------------");
            // Console.WriteLine("When a Customer variable is copied into another variable, the reference is copied, not the object itself.\n" +
            //     "Both variables refer to the same object in memory. Therefore, modifying the object through one variable affects the other variable .");
            // #endregion

            // #region Q2
            // Console.WriteLine("a) -------------------------");
            // Console.WriteLine("1- anyone can access and modify the field from anywhere in the program.\n" +
            //                   "2- no control over how the field is accessed or modified (get,set).\n" +
            //                   "3- no  data validation  ");
            // Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------------------------------------");
            // Console.WriteLine("b) -------------------------");
            // Console.WriteLine("1- use private fields with public properties to control access and modification.\n" +
            //                   "2- add data validation logic within the properties before setting new values.");
            // #endregion

            #endregion

            #region Part 02 : Practical
            #region 1,6(h)
            Console.WriteLine("--------1,6(h)--------");

            DeliveryAddress address = new DeliveryAddress("Cairo", "Street 1", 10);
             
            DeliveryAddress address2 = address;

            Console.WriteLine("------before modify--------");
            Console.WriteLine(address.GetFullAddress());
            Console.WriteLine(address2.GetFullAddress());

            address2.city = "Alexandria";

            Console.WriteLine("------after modify--------");

            Console.WriteLine(address.GetFullAddress());
            Console.WriteLine(address2.GetFullAddress());
            Console.WriteLine("---------------------------------------------------------------------");
            #endregion
            #endregion

            #region 6
            DeliveryCenter center = new DeliveryCenter();
            for (int i =0;i<3;i++)
            {
                Console.WriteLine("enter shipment {0} details:", i + 1);
                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine();
                Console.Write("Description: ");
                string description = Console.ReadLine();
                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());
                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine());
                Console.Write("City: ");
                string city = Console.ReadLine();
                Console.Write("Street: ");
                string street = Console.ReadLine();
                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine());

                DeliveryAddress address1 = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, address1);

                bool added = center.AddShipment(shipment);
                Console.WriteLine(added ? "Shipment added successfully." : "Failed to add shipment.");
                Console.WriteLine("---------------------------------------------------------------------");
            }

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"shipment {i + 1}");
                if (center[i] != null)
                {
                    Console.WriteLine(center[i].PrintShipment());
                    Console.WriteLine("---------------------------------------------------------------------");
                }
            }
            
                Console.Write("enter tracking code to search:");
                string searchTrackingCode = Console.ReadLine();
                Shipment result = center[searchTrackingCode];
                if (result != null)
                {
                    Console.WriteLine("Shipment found:");
                    Console.WriteLine(result.PrintShipment());
                }
                else
                {
                    Console.WriteLine("Shipment not found.");
                }

                Console.WriteLine("Thank you for using the delivery system.");
                        // question 6(h i solved in the top in program.cs  with q 1)

            
            #endregion


        }
    }
}
