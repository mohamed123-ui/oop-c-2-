using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace oop2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // q1 
            //a- => field has a public can update for balance negative value , no validation 
            //b- encpalculation => private field ,  fix validation  ,user propirty for data 
            //c has not Data Protection , update for negative value , destroy Business Rules 
            //q2 
            // field => stored data , no validation , no encapculation
            //property => control access , use validation for data , can fix encapculation  and yes property contaion logic 
            // read only :
            //Rectangle rectangle = new Rectangle();
            //rectangle.Width = 100;
            //rectangle.Height = 100;
            //Console.WriteLine(rectangle.Area);


            /// q3 
            /// a - indexer => object be accessed using array-like syntax ([]), just like lists or arrays.
            /// - b IndexOutOfRangeException happend  
            /// --c yes , example 
            /// public string this[int index]
            //        {
            //            get { return names[index]; }
            //            set { names[index] = value; }
            //        }

            //// index by student name
            //public int this[string name]
            //    {
            //        get
            //        {
            //            for (int i = 0; i < names.Length; i++)
            //            {
            //                if (names[i] == name)
            //                    return i;
            //            }
            //            return -1;
            //        }


            //q 4 
            //a -  `static`=> static Field can be access inside class ,'item '=> instance field for obj 
            //b- no , becouse item is instance field need obj 

        }
    }
}
