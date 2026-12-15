using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sidorov_4ISiP_523_UP_2
{
    /// <summary>
    /// Класс отображения некоторых элементов пункта выдачи заказа
    /// </summary>
    public partial class PickupPoints_
    {
        public string FullAddress { get
            {
                return $"{Address}, {MailIndex}";
            } 
        }
    }
}
