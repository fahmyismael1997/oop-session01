namespace oop_session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //a)  What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?

            /*A DeliveryAddress is a value type (struct)  will take a copy from the varible have the same values but dont take Referesnce 
            every variable have a Independent copy*/


            //b)  What happens when a Customer variable is copied into another variable and one variable modifies the object

            /*A Customer is a Reference type (class) will take the same Reference only and any change will be Affect at the anther vareble 
            becuase both varibles is point on the same object.
             */
            #endregion

            #region Question 2
            //a) a) Identify at least three problems with this design from an encapsulation perspective.

            /*1-All fields are public mean anyone can access these fields  
             *2-we can not make a validation to these fields 
             *3-we can not make hide the way of storge data in this struct 
             */


            // b) b) How can private fields and public properties improve this design?

            /*
             *can implement a validation on the fields , any change at stract do not make change the way uses it outside the struct
             * controls Read and write tha data
            */
            #endregion

            #region Part 02 : Practical 

            #region Question 1
            // a. Create a DeliveryCenter. 
            DeliveryCenter deliveryCenter = new DeliveryCenter();

            #endregion

            #region Question 2&3

            //b. Read data for three shipments from the user. 
            // c.Create each Shipment and add it to the DeliveryCenter.
            for (int i = 0; i < 1; i++)
            {
                Console.WriteLine($"Enter Shipment {i+1} Data");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string desc = Console.ReadLine();

                Console.Write("Weight: ");
                double.TryParse(Console.ReadLine(), out double weight);

                Console.Write("Delivery Fee: ");
                decimal.TryParse(Console.ReadLine(), out decimal fee);

                Console.Write("Building Number: ");
                int.TryParse(Console.ReadLine(), out int building);

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("City: ");
                string city = Console.ReadLine();

                DeliveryAddress address = new DeliveryAddress(building, street, city);
                Shipment shipment = new Shipment(code, desc, weight, fee, address);

                bool added = deliveryCenter.AddShipment(shipment);
                Console.WriteLine(added ? "\nShipment added successfully." : "Center is full or invalid tracking code.");
                Console.WriteLine("======================================================================");

        }



            #endregion


            #region Question 4
            //Print the three shipments using the integer indexer.

            for (int i = 0; i < 1; i++)
            {
                deliveryCenter[i].PrintShipment();
                Console.WriteLine("______________________");
            }

            #region Question 5
            /*
             Ask the user to enter a tracking code. 
             f) f. Search for the shipment using the string indexer. 
             g) g. Print the shipment if found; otherwise print:Shipment not found.*/

            Console.Write("\nEnter tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment found = deliveryCenter[searchCode];

            if (!string.IsNullOrWhiteSpace(found.TrackingCode))
            {
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found");
            }
            #endregion


            #region Question 6
            //h) Demonstrate the DeliveryAddress struct copy behavior. 
            Console.WriteLine("\n--- DeliveryAddress Copy Behavior ---");

            DeliveryAddress deliveryAddressOrigenal = new DeliveryAddress(20,"Shehab","Giza");
            DeliveryAddress deliveryAddressCopy = deliveryAddressOrigenal;

            deliveryAddressCopy.BuildingNumber = 30;
            deliveryAddressCopy.City = "Alex";

            Console.WriteLine($"delivery Address Origenal : {deliveryAddressOrigenal.GetFullAddress()}");
            Console.WriteLine($"delivery Address Copy : {deliveryAddressCopy.GetFullAddress()}");

            #endregion
            #endregion
            #endregion
        }
    }
}

