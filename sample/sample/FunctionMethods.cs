using System;
using System.Collections.Generic;
using System.Text;

namespace sample
{
    class FunctionMethods
    {

        string productName = "";
        public int addTwoNum(int num1, int num2)
        {
            return num1 + num2;
        }

        public int getSumOfNumbers(int[] numbers)
        {
            var result = 0;
            for(int index =0;index < numbers.Length;index++)
            {
                result = result + numbers[index];
            }
            return result;
        }

        public void readProductName()
        {
            Console.WriteLine("Eneter Product NAme");
            productName = Console.ReadLine();
            Console.WriteLine("ProduT name is " + productName);
        }

        public void getSum()
        {
            Console.WriteLine("Enter Number 1");
            string num1Str =  Console.ReadLine();
            int num1 = Convert.ToInt32(num1Str);

            Console.WriteLine("Enter Number 2");
            string num2Str = Console.ReadLine();
            int num2 = Convert.ToInt32(num2Str);

            int result = addTwoNum(num1, num2);
            Console.WriteLine("Result is " + result);
        }

        //getSumOfNumbers(numbers: number []): void
        //{
        //    let sum  for(var inde= 0l iundex< 5; inde++) {
        //
       // }
        //}

        public bool checkEvenOdd(int num)
        {
            if(num %2 == 0)
            {
                return true;
            } else
            {
                return false;
            }
        }



        //function addTwoNum(num1,num2)
        //{
        //    return num1 + num2;
        //}

        // addTwoNum(num1: number,num2: number)
        //{
        //    return num1 + num2;
        //}

    }
}
