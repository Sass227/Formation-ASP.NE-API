using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.Stocks
{
    public class StockDtos
    {
        public int Id { get; set; }
          public string Symbol { get; set; } =  string.Empty;
       public  string CompanyName { get; set; } = string.Empty;
       public decimal Purchase { get; set;}
       public decimal Divdent { get; set;}
        public decimal lastDiv  { get; set;}
        public string Industry { get; set;} = string.Empty;
        public long MarketCap { get; set;}

        public List<CommentDto> Comments { get; set;} = new List<CommentDto>();
    }
}