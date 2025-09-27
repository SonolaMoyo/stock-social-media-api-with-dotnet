using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace api.interfaces
{
    public interface IPortfolioRepository
    {
        Task<List<Stock>> GetUserPortfolio(AppUser user);
        Task<Portfolio> CreateUserPortfolio(Portfolio portfolio);
        Task<Portfolio?> RemovePortfolio(AppUser user, string symbol);
    }
}