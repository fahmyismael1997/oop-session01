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

            #endregion
        }
    }
}
