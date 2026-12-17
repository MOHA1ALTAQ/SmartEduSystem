using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartEduSystem.Interfaces
{
    internal interface IDiscountable
    {
        decimal ApplyDiscount(decimal discountPercentage);
    }
}
