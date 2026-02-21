using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Comments;
using api.Interface;
using api.Mappers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using api.Dtos;
namespace api.Controllers
{
   [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentRepository _commentRepo;
        private readonly IstockRepository _stockRepo;
        public CommentController(ICommentRepository commentRepo, IstockRepository stockRepo)
        {
            _commentRepo = commentRepo;
            _stockRepo = stockRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var comments = await _commentRepo.GetAllAsync();
            var commentDtos = comments.Select(c => CommentMappers.ToCommentDto(c));
            return Ok(commentDtos);
        }

     
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
           var comment = await _commentRepo.GetByIdAsync(id);
           if(comment == null)
            {
                return NotFound();
            }

            return Ok(CommentMappers.ToCommentDto(comment));
        }

        [HttpPost("{stockId:int}")]
        public async Task<IActionResult> Create([FromRoute] int stockId, [FromBody] CreateCommentRequestDto commentDto)
        {
            if(!await _stockRepo.StockExists(stockId))
            {
                return BadRequest("Stock does not exist");
                
            }
            var commentModel = CommentMappers.ToCommentFromCreateDto(commentDto, stockId);
            await _commentRepo.CreateAsync(commentModel);
            return CreatedAtAction(nameof(GetById), new { id = commentModel.Id }, commentModel);
        }

            [HttpPut("{id}")]
            public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateCommentRequestDto commentDto)
            {
                var existingComment = await _commentRepo.GetByIdAsync(id);
                if(existingComment == null)
                {
                    return NotFound();
                }
                   
                await _commentRepo.UpdateAsync(id, CommentMappers.ToCommentFromUpdateDto(commentDto));
                return Ok("Comment updated successfully");
            }

            [HttpDelete("{id}")]

            public async Task<IActionResult> Delete([FromRoute] int id)
            {
                var existingComment = await _commentRepo.GetByIdAsync(id);
                if(existingComment == null)
                {
                    return NotFound();
                }
                await _commentRepo.DeleteAsync(id);
                return Ok("Comment deleted successfully");
            }



}}