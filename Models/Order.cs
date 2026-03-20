using System;
using System.Collections.Generic;

namespace SWD392_OnlineIngredientSystem.Models;

public partial class Order
{
    public int Orderid { get; set; }

    public int? Userid { get; set; }

    public DateTime? Orderdate { get; set; }

    public decimal? Totalamount { get; set; }

    public virtual ICollection<Orderdetail> Orderdetails { get; set; } = new List<Orderdetail>();

    public virtual User? User { get; set; }
}
