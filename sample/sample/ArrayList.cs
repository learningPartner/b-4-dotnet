using System;
using System.Collections.Generic;
using System.Text;

namespace sample
{
    internal class ArrayList
    {

        public String[] citytList = new String[3];

        int[] rollNoList = new int[] { 11, 12, 13, 14, 15,16,17,18,19,20 };

        char [] myChatArray = new char[] { 'A', 'B', 'C' };

        public List<string> productList = new List<string> { "Mobile", "Mouse","Laptop","Headphone", "Oil","Shirts", "Oil", };

        public List<int> productIdList = new List<int>();

        public List<int> rollList = new List<int>(3);

        public List<Product> ecomProductList = new List<Product>();

        public List<CategoryModel> categoryList = new List<CategoryModel>();


        public void removItemFromList()
        {
            //productList.Remove("Oil");
            //productList.Remove("Books");

            //productList.RemoveAt(2);
            //productList.RemoveRange(2,2);

            //productList.RemoveAll(m => m.Contains("e"));
            var index = productList.IndexOf("Oil");
            // productList.Clear();
            productList.Sort(); 

            var isShirtExist = productList.Where(m => m.Contains("e"));

            var zProduct = productList.Where(m => m.StartsWith("z"));


           // var isOilExits = productList.SingleOrDefault(m => m.Contains("Oil"));

            var isBluePresnt = productList.SingleOrDefault(m => m.Contains("Bluetooth Headphone"));

            var cgecjFirts = productList.FirstOrDefault(m => m.Contains("Oil"));

            var checkFind = productList.Find(x=>x == "Oil");

            var finALL = productList.FindAll(x => x.Contains("a"));



        }
        public void addProductsIds()
        {
            // for forEach for in for of while do while
            var total = 0;

            for (var i = 0; i < rollNoList.Length; i++)
            {
                Console.WriteLine( "Before +" +rollNoList[i]);

                if(rollNoList[i]  %2 ==0)
                {
                    total = total + rollNoList[i];
                } else
                {
                    continue;
                }
                //if(true)
                //{

                //} else if(true)
                //{

                //} else if( false)
                //{

                //} else
                //{

                //}

                //switch (rollNoList[1])
                //{
                //    case 1:
                         
                //        break;
                //    case 2:

                //        break;
                //}

                Console.WriteLine("After +" + rollNoList[i]);

                //if (total >20)
                //{
                //    break;
                //}

            }

            for (int i = 0; i < productList.Count; i++)
            {
                Console.WriteLine(productList[i]);
            }

           

            ecomProductList.Add(new Product { productName = "Apple Moibile", createdDate = DateTime.Now, isAvailable = false, productPrice = 120000 });

            var shirtProduct = new Product()
            {
                productName = "Short",
                createdDate = DateTime.Now,
                isAvailable = true,
                productPrice = 300
            };

            ecomProductList.Add(shirtProduct);

            var mobileCat = new CategoryModel()
            {
                categoryId = 1,
                categoryName = "Mobile",
                categooryImageLogo = "mobile.png" 
            };
            categoryList.Add(mobileCat);

            var laptopoCat = new CategoryModel()
            {
                categoryId = 22,
                categoryName = "laptop",
                categooryImageLogo = "laptop.jpg"
            };

            categoryList.Add(laptopoCat);

            for (int i = 0; i < categoryList.Count; i++)
            {
                Console.WriteLine(categoryList[i].categoryName + " - " + categoryList[i].categoryId);
            }

            productIdList.Add(121);
            productIdList.Add(122);
            productIdList.AddRange(123, 124, 125);

            productIdList.Insert(1, 111);
            productIdList.InsertRange(2, [11, 12, 13]);


            rollList.Add(1);
            rollList.Add(2);
            rollList.Add(3);
            rollList.Add(4);

        }
        public void addCityData()
        {
            citytList[0] = "Pune";
            citytList[1] = "Nagpur";
            citytList[2] = "Mumbai";
            //citytList[3] = "Mumbai";

           // rollNoList[0] = 121;


            //currentDate.
        }


    }
}
