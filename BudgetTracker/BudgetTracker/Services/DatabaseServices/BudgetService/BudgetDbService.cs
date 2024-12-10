using BudgetTracker.DbContexts;
using BudgetTracker.Models.DatabaseModel;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Services.DatabaseServices.BudgetService
{
    public class BudgetDbService : IBudgetDbService
    {
        private readonly MainDbContext _mainDbContext;

        public BudgetDbService(MainDbContext mainDbContext)
        {
            _mainDbContext = mainDbContext;
        }
    }
}
