using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using api.data;
using api.Mappers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using api.models;
using Microsoft.EntityFrameworkCore;
using api.Dtos;
using api.Interface;
using api.Helpers;


namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {

        private readonly ApplicationDBContext _context;
        private readonly IstockRepository _stockRepo;
     public StockController(ApplicationDBContext context, IstockRepository stockRepo)
        {
            _context = context;
            _stockRepo = stockRepo;
        }

        
        [HttpGet]
        public async Task<ActionResult<List<Stock>>> GetAll([FromQuery] QueryObject query)
        {
            var stocks = await _stockRepo.GetAllStocks(query);
            var stockDtos = stocks.Select(s => StockMappers.ToStockDto(s));
            return Ok(stocks);

    }

    [HttpGet("{id}")]
public async Task<ActionResult<Stock>> GetStockById([FromRoute] int id)
        {
            var stock = await _stockRepo.GetbyIdAsync(id);
            if(stock == null)
            {
                
                return NotFound();
            }

        return Ok(stock);
        }

        [HttpPost]
public async Task<ActionResult<Stock>> CreateStock([FromBody] CreateStockRequestDto stockDt)
        {
            var stockModel = StockMappers.ToStockFromCreateDto(stockDt);
            _context.Stocks.Add(stockModel);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetStockById), new { id = stockModel.Id }, stockModel);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateStock([FromRoute] int id, [FromBody] CreateStockRequestDto stockDt)
        {
            var stock = await _stockRepo.UpdateAsync(id, stockDt);
            if(stock == null)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteStock([FromRoute] int id)
        {
            var stock = await _stockRepo.DeleteAsync(id);
            if (stock == null)
            {
                return NotFound();
            }
          
            return NoContent();
        }
}}
 