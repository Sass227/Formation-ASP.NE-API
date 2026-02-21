using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.data;
using api.Dtos;
using api.Helpers;
using api.Interface;
using api.models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Properties
{
    public class StockRepository: IstockRepository
    {
            private readonly ApplicationDBContext _context;

            public StockRepository(ApplicationDBContext context)
        {
             _context = context;
        }

        public async Task<Stock> CreateAsync(Stock stock)
        {
        await _context.Stocks.AddAsync(stock) ;
        await _context.SaveChangesAsync();
        return stock;
              }

        public async Task<Stock?> DeleteAsync(int id)
        {
         var stock = await  _context.Stocks.FindAsync(id);
         
              if(stock == null)
            {
                return null;
            }
               
               _context.Stocks.Remove(stock);
              await _context.SaveChangesAsync();
              return stock;
                 }

        public async Task<List<Stock>> GetAllStocks( QueryObject query)
        {
            var stocks = _context.Stocks.Include(s=> s.Comments).AsQueryable();
            if(!string.IsNullOrWhiteSpace(query.CompanyName)){

                stocks = stocks.Where(s=> s.CompanyName.Contains(query.CompanyName));
            }
            if(!string.IsNullOrWhiteSpace(query.Symbol))
            {
                stocks = stocks.Where(s=> s.Symbol.Contains(query.Symbol));

            }
            if(!string.IsNullOrWhiteSpace(query.SortBy))
            {
                if(query.SortBy.Equals("Symbol", StringComparison.OrdinalIgnoreCase))
                {
                    stocks = (query.IsDescending ?? false)? stocks.OrderByDescending(s=> s.Symbol) : stocks.OrderBy(s=> s.Symbol);
                }
            }
            var skipNumber = (query.PageNumber -1)* query.PageSize;

            return await stocks.Skip(skipNumber).Take(query.PageSize).ToListAsync();
        }

        public async Task<Stock?> GetbyIdAsync(int id)
        {
            var stocks  = await _context.Stocks.Include(s=> s.Comments).FirstOrDefaultAsync(s => s.Id == id);
            if(stocks == null)
            {
                return null;
            }
            return stocks;
        }

        public async Task<Stock?> UpdateAsync(int id, CreateStockRequestDto stockDto)
        {
           
                var stock = await _context.Stocks.FindAsync(id);
                if(stock == null)
                {
                    return null;
                }
                stock.Symbol = stockDto.Symbol;
                stock.CompanyName = stockDto.CompanyName;
                stock.Purchase = stockDto.Purchase;
                stock.Divdent = stockDto.Divdent;
                stock.lastDiv = stockDto.lastDiv;
                stock.Industry = stockDto.Industry;
                stock.MarketCap = stockDto.MarketCap;
    
                await _context.SaveChangesAsync();
                return  stock;
        }

        public Task<bool>StockExists(int id)
        {
    
             return  _context.Stocks.AnyAsync(s => s.Id == id);
           
        }
    }
}