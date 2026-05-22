using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ADVANCECsharp
{
   
    internal class Program
    {

        static void CheckPrime()
        {
            //Console.WriteLine("enter a number for prime number");
            //int n=int.Parse(Console.ReadLine());
            int n = 7;
            int count = 0;

            for (int i = 1; i <= n; i++)
            {
                if (n % i == 0)
                {
                    count++;
                }
            }

            if (count == 2)
            {
                Console.WriteLine(n + " is Prime Number");
            }
            else
            {
                Console.WriteLine(n + " is Not Prime Number");
            }
        }

        static void Checkarmstrong()
        {
            //Console.WriteLine("enter a number for aram strong ");
            //int n = int.Parse(Console.ReadLine());
            int n = 153;
            int temp = n;
            int sum = 0;
      
            while (n > 0)
            {
                int rem = n % 10;

                sum = sum + (rem * rem * rem);

                n = n / 10;
            }

            if (temp == sum)
            {
                Console.WriteLine(temp + " is Armstrong Number");
            }
            else
            {
                Console.WriteLine(temp + " is Not Armstrong Number");
            }
        }
        public static void Factorial()
        {
            //Console.WriteLine("enter a number for factoriyal number ");
            //int n = int.Parse(Console.ReadLine());
            int n = 5;
            int fact = 1;

            for (int i = 1; i <= n; i++)
            {
                fact = fact * i;
            }

            Console.WriteLine("Factorial = " + fact);
        }




        static void Main(string[] args)
        {
            Thread t1 = new Thread(CheckPrime);
            Thread t2 = new Thread(Checkarmstrong);
            Thread t3 = new Thread(Factorial);



            t1.Start();
            t2.Start();
            t3.Start();
            t1.Join();
            t2.Join();
            t3.Join();
        }
    }
}
