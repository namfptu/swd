using System;
using System.Collections.Generic;

namespace SWD392_OnlineIngredientSystem.Models;

public partial class Orderdetail
{
    public int Orderdetailid { get; set; }

    public int? Orderid { get; set; }

    public int? Ingredientid { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public virtual Ingredient? Ingredient { get; set; }

    public virtual Order? Order { get; set; }
}
