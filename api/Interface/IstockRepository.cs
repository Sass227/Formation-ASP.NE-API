using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.data;
using api.Dtos;
using api.Helpers;
using api.models;
using Microsoft.AspNetCore.Mvc;

namespace api.Interface
{
    public interface IstockRepository
    {
                Task<List<Stock>> GetAllStocks(QueryObject query);
                Task<Stock?>  GetbyIdAsync(int id);
                Task<Stock> CreateAsync(Stock stock);

                Task<Stock?> UpdateAsync(int id ,CreateStockRequestDto stockDto );

                Task<Stock?> DeleteAsync(int id);
                Task<bool> StockExists(int id);
    }
}