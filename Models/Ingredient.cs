using System;
using System.Collections.Generic;

namespace SWD392_OnlineIngredientSystem.Models;

public partial class Ingredient
{
    public int Ingredientid { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Image { get; set; }

    public decimal Price { get; set; }

    public int? Quantity { get; set; }

    public int? Categoryid { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<Orderdetail> Orderdetails { get; set; } = new List<Orderdetail>();
}
