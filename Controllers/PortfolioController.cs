using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Extensions;
using api.interfaces;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/portfolio")]
    [ApiController]
    public class PortfolioController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IStockRepository _stockRepository;
        private readonly IPortfolioRepository _portfolioRepository;
        public PortfolioController(UserManager<AppUser> userManager, IStockRepository stockRepository, IPortfolioRepository portfolioRepository)
        {
            _userManager = userManager;
            _stockRepository = stockRepository;
            _portfolioRepository = portfolioRepository;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUserPortfolio()
        {
            var username = User.GetUsername();
            var appUser = await _userManager.FindByNameAsync(username);
            if (appUser == null) return Unauthorized("User not found");
            var portfolio = await _portfolioRepository.GetUserPortfolio(appUser);
            return Ok(portfolio);
        }

        [HttpPost("{symbol:string}")]
        [Authorize]
        public async Task<IActionResult> AddStockToPortfolio([FromRoute] string symbol)
        {
            var username = User.GetUsername();
            var appUser = await _userManager.FindByNameAsync(username);
            if (appUser == null) return Unauthorized("User not found");

            var stock = await _stockRepository.GetBySymbolAsync(symbol);
            if (stock == null) return NotFound("Stock not found");

            var userPortfolio = await _portfolioRepository.GetUserPortfolio(appUser);

            if (userPortfolio.Any(s => s.Symbol.ToLower() == symbol.ToLower()))
            {
                return BadRequest("Stock already in portfolio");
            }

            var portfolioModel = new Portfolio
            {
                AppUserId = appUser.Id,
                StockId = stock.Id
            };

            await _portfolioRepository.CreateUserPortfolio(portfolioModel);

            if (portfolioModel == null) return BadRequest("Failed to add stock to portfolio");

            return Ok("Stock added to portfolio");
        }

        [HttpDelete("{symbol:string}")]
        [Authorize]
        public async Task<IActionResult> RemovePortfolio([FromRoute] string symbol)
        {
            var username = User.GetUsername();
            var appUser = await _userManager.FindByNameAsync(username);
            if (appUser == null) return Unauthorized("User not found");

            var userPortfolio = await _portfolioRepository.GetUserPortfolio(appUser);
            var filteredStock = userPortfolio.Where(s => s.Symbol.ToLower() == symbol.ToLower());

            if (filteredStock.Count() < 1)
                return BadRequest("Stock doesn't exist in portfolio");

            await _portfolioRepository.RemovePortfolio(appUser, symbol);

            return Ok();
        }
    }
}