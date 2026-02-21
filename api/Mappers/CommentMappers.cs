using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using api.Dtos.Comments;
using api.models;


namespace api.Mappers
{
    public class CommentMappers
    {
        
        public static CommentDto ToCommentDto(Comment comment)
        {
            return new CommentDto
            {
                Id = comment.Id,
                Title = comment.Title,
                Content = comment.Content,
                CreatedOn = comment.CreatedOn,
                StockId = comment.StockId
            };
        }

          public static Comment ToCommentFromCreateDto(CreateCommentRequestDto commentDto, int Id)
        {
            return new Comment
            {
            
                Title = commentDto.Title,
                Content = commentDto.Content,
                StockId = Id
            };
        }

          public static Comment ToCommentFromUpdateDto(UpdateCommentRequestDto commentDto)
        {
            return new Comment
            {
            
                Title = commentDto.Title,
                Content = commentDto.Content,
               
            };
        }
    }
}