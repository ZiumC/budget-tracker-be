using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace BudgetTracker.Infrastructure.Requests.Utils
{
    public class ModelStateFeature
    {
        public ModelStateDictionary ModelState { get; set; }

        public ModelStateFeature(ModelStateDictionary state)
        {
            ModelState = state;
        }
    }
}
