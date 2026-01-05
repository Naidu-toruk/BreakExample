using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BreakExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //= (single equal to)is assignment opeator.which is used to assign the values to variable
            for (int i = 1; i <= 10; i++)
            {
                //== is the comparision operator .it will check leftside value == rightside value both are same then it is true.
                //if it is not true then condition is false.
                if (i == 5)
                {
                    break;//break is used to exit from  the loop.it will execute next lines in for loop
                }
                Console.WriteLine(i);
            }//for loop ending curly bracket
            Console.ReadLine();
        }
    }
}
