using System;
using System.Collections.Generic;
using System.Text;

namespace sample
{
    internal class Product
    {
        public string productName { get; set; } = string.Empty;
        public float productPrice { get; set; }
        public bool isAvailable { get; set; }
        public DateTime createdDate { get; set; }
    }
}
