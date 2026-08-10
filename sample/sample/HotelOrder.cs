using System;
using System.Collections.Generic;
using System.Text;

namespace sample
{
    internal class HotelOrder
    {
        int userChoice = 0;
        int quantity = 0;
        public bool isWrongChoice = false;

        public void displayMenu()
        {
            Console.WriteLine("Welcome to Hotel Order System");
            Console.WriteLine("1. Pizza :50Rs");
            Console.WriteLine("2. Burger : 30Rs");
            Console.WriteLine("3. Pasta : 20Rs");
            Console.WriteLine("4. Exit");
            Console.WriteLine("Enter your choice (1-4): ");
           
        }

        public void GetOrder()
        {
            userChoice =  Convert.ToInt32(Console.ReadLine());
            if(userChoice >0 && userChoice< 5)
            {
                isWrongChoice = false; 
                Console.WriteLine("Enter Quantity");
                quantity = Convert.ToInt32(Console.ReadLine());
            } else
            {
                isWrongChoice = true;
                Console.WriteLine("Wrong Choice");
            }  
        }

        public void displayBill()
        {
            int billAmount = calculateBillAmount();
            Console.WriteLine("Your Bill Amount is: " + billAmount);
        }

        public int calculateBillAmount()
        {
            if (userChoice == 1)
            {
                return 50 * quantity;
            }
            else if (userChoice == 2)
            {
                return 30 * quantity;
            }
            else
            {
                return 20 * quantity;

            }
        }


    }
}
