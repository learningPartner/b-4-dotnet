using System;
using System.Collections.Generic;
using System.Text;

namespace sample
{
    internal class Department
    {

        public Department(string prodName)
        {
            productName = prodName;
            Console.WriteLine("Controctor Executed");
        }





        public int deptId = 123; 

        private string deptName = "IT";

        protected string deptLocation = "New York";

        internal string productName = string.Empty;
        
        protected internal string productId = string.Empty;

        private protected string productDescription = string.Empty;
    }
}
