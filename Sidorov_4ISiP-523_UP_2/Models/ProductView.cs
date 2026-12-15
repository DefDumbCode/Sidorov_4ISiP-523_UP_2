using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Sidorov_4ISiP_523_UP_2
{
    /// <summary>
    /// Класс для отображения некоторых элементов товаров
    /// </summary>
    public partial class Products_
    {
        public string PicturePath { get
            {
                if (string.IsNullOrWhiteSpace(PhotoPath))
                {
                    return $"{Environment.CurrentDirectory}/Images/Bicycles/picture.png";
                }
                return $"{Environment.CurrentDirectory}/Images/Bicycles/{PhotoPath}";
            } 
        }

        public string Title { get 
            {
                string title = ProductCategories_.Category + " | " + Name;
                return title;
            } 
        }

        public bool HasDiscount { get { return Sale > 0; } }
                
        public bool HasBigDiscount { get { return Sale > 15; } }

        public double FinalPrice { get { return Price * (1 - Sale / 100); } }

        public bool InStock { get { return StockAmount > 0; } }
    }
}
