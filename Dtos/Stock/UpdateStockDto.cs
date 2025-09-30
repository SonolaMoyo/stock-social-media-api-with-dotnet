using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.Stock
{
    public class UpdateStockDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "Symbol must be at least 1 character long.")]
        [MaxLength(10, ErrorMessage = "Symbol cannot exceed 10 characters.")]
        public string Symbol { get; set; } = string.Empty;
        [Required]
        [MinLength(1, ErrorMessage = "Company Name must be at least 1 character long.")]
        [MaxLength(10, ErrorMessage = "Company Name cannot exceed 10 characters.")]
        public string CompanyName { get; set; } = string.Empty;
        [Required]
        [Range(1, 1000000000, ErrorMessage = "Price must be between 1 and 1,000,000,000.")]
        public decimal Price { get; set; }
        [Required]
        [Range(0.001, 100, ErrorMessage = "Last Dividend must be between 0 and 1,000,000,000.")]
        public decimal LastDiv { get; set; }
        [Required]
        [MinLength(1, ErrorMessage = "Industry must be at least 1 character long.")]
        [MaxLength(10, ErrorMessage = "Industry cannot exceed 10 characters.")]
        public string Industry { get; set; } = string.Empty;
        [Required]
        [Range(1, 1000000000000, ErrorMessage = "Market Cap must be between 1 and 1,000,000,000,000.")]
        public long MarketCap { get; set; }
    }
}