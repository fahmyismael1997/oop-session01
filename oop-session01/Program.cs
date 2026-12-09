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
        }
    }
}
