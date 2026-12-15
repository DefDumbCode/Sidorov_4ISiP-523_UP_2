using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Sidorov_4ISiP_523_UP_2
{
    /// <summary>
    /// Класс отображения некоторых элементов товара
    /// </summary>
    public partial class Products_
    {
        public string PicturePath { get
            {
                if (string.IsNullOrWhiteSpace(Image))
                {
                    return $"{Environment.CurrentDirectory}/Images/Toys/picture.png";
                }
                return $"{Environment.CurrentDirectory}/Images/Toys/{Image}";
            } 
        }

        public string Title { get 
            {
                string title = ProductsCategories_.CategoryName + " | " + Name;
                return title;
            } 
        }

        public bool HasDiscount { get { return Discount > 0; } }
                
        public bool HasBigDiscount { get { return Discount > 17; } }

        public double FinalPrice { get { return Price * (1 - Discount / 100); } }

        public bool InStock { get { return StockAmount > 0; } }
    }
}
