using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Contracts.Recipe
{
    public sealed class UpdateRecipeContract
    {
        public string Title { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public string Steps { get; set; } = string.Empty;
        public int CookingTimeMinutes { get; set; }
        public string DietaryTags { get; set; } = string.Empty;
    }
}
