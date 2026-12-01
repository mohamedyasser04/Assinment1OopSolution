using Assinment1Oop.Models;

namespace Assinment1Oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 A
            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?

            /*
            DeliveryAddress address1 = new DeliveryAddress();
            address1.City = "Zagazig";
            address1.Street = "Mohamed Yasser St.";

            DeliveryAddress address2 = address1;
            address2.City = "Cairo";
            address2.Street = "Mohamed St.";

            Console.WriteLine($"Address 1 City: {address1.City}");
            Console.WriteLine($"Address 1 Street: {address1.Street}");
            Console.WriteLine($"Address 2 City: {address2.City}");
            Console.WriteLine($"Address 2 Street: {address2.Street}");


            // Only The Copy is modified . The original Variabble remains Unchanged 
            */
            #endregion

            #region Q2 B
            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object

            /*
            Customer customer1 = new Customer();
            customer1.Name = "Mohamed";

            Customer customer2 = customer1;
            customer2.Name = "Mariam";

            Console.WriteLine($"Customer1 Name: {customer1.Name} ");
            Console.WriteLine($"Customer2 Name: {customer2.Name} ");

            // Both Variables Will Reflect the Change
            // هيطبع مريم ف الاتنين علشان التعديل ف الكلاس بياثر ع الاصل
            */
            #endregion

            #region Q2 A
            //a) Identify at least three problems with this design from an encapsulation perspective.
            /* 1. No Data Validation : Because the fields are Public
             * 2.Lack of control 
             * 3.No Read Only or Write only Protection
             * 4.Inability To Trigger Side Effects
             */

            //B)How can private fields and public properties improve this design?
            /*1.Validation 
             * 2.Abstraction and Flexibility
             * 3.Access Control
             * 4.Encapsulation of Logic
             */

            #endregion
        }
    }
}
