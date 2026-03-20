using System;
using System.Collections.Generic;

namespace SWD392_OnlineIngredientSystem.Models;

public partial class Category
{
    public int Categoryid { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
}
