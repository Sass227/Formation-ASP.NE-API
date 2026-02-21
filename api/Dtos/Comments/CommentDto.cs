using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Comments;
using api.models;

namespace api.Dtos
{
    public class CommentDto
    {
        
           public int Id { get; set; }
        
        public string Title { get; set; } = string.Empty;
        public string Content { get; set;} = string.Empty;
        
        public DateTime CreatedOn { get; set;} = DateTime.Now;
        public  int ? StockId { get; set;}

        internal static Comment ToCommentFromCreateDto(int stockID, CreateCommentRequestDto commentDto)
        {
            throw new NotImplementedException();
        }
    }
}