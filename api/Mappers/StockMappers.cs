using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using api.models;
using api.Dtos.Stocks;
namespace api.Mappers
{
    public class StockMappers
    {

         
         public static StockDtos ToStockDto(Stock stock)
        {
            return new StockDtos
            {
                Id = stock.Id,
                Symbol = stock.Symbol,
                CompanyName = stock.CompanyName,
                Purchase = stock.Purchase,
                Divdent = stock.Divdent,
                lastDiv = stock.lastDiv,
                Industry = stock.Industry,
                MarketCap = stock.MarketCap,
                Comments = stock.Comments.Select(c => CommentMappers.ToCommentDto(c)).ToList()         
            };
        }

        public static Stock ToStockFromCreateDto(CreateStockRequestDto dto)
        {
            return new Stock
            {
                Symbol = dto.Symbol,
                CompanyName = dto.CompanyName,
                Purchase = dto.Purchase,
                Divdent = dto.Divdent,
                lastDiv = dto.lastDiv,
                Industry = dto.Industry,
                MarketCap = dto.MarketCap
            };
        }
        
    }
}