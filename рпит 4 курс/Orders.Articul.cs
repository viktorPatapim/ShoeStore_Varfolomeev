using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace рпит_4_курс
{
    public partial class Orders
    {
        public string ArticulFromStruct
        {
            get
            {
                if (OrderStruct == null || !OrderStruct.Any())
                    return "—";

                var first = OrderStruct.FirstOrDefault();
                return first?.Product?.Articul ?? "—";
            }
        }
    }
}
