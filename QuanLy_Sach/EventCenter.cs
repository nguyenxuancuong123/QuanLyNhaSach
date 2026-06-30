using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy_Sach
{
    internal class EventCenter
    {
        public static event Action OnAuthorUpdated;
        public static event Action OnCategoryUpdated;
        public static event Action OnCustomerUpdated;

    
        public static void CustomerUpdated()
        {
            OnCustomerUpdated?.Invoke();
        }
    }
}
