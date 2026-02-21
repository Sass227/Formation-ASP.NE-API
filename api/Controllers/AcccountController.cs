using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Acount;
using api.Interface;
using api.models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace api.Controllers
{
   [Route("api/[controller]")]
    [ApiController]
    public class AcccountController : ControllerBase
    {
       
        
        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenService _tokenService;
            private readonly SignInManager<AppUser> _signInManager;
       public AcccountController(UserManager<AppUser> userManager, ITokenService tokenService, SignInManager<AppUser> signInManager)
       {
           _userManager = userManager;
           _tokenService = tokenService;
              _signInManager = signInManager;

       }

       [HttpPost("register")]
       public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {

            try
            {
                if(!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                
                var appUser = new AppUser
                {
                    UserName = registerDto.USername,
                    Email = registerDto.Email
                };
                var createdUser = await _userManager.CreateAsync(appUser, registerDto.Password);
                if(createdUser.Succeeded)
                {
                    var RoleResult = await _userManager.AddToRoleAsync(appUser, "User");

                    if(RoleResult.Succeeded)
                    {
                        return Ok( new NewUserDto
                        {
                            UserName = appUser.UserName,
                            Email = appUser.Email,
                            Token = _tokenService.CreateToken(appUser)
                        });
                    }
                    else
                    {
                         return StatusCode(500, RoleResult.Errors);
                    }
                   
                }else
                {
                     return StatusCode(500, createdUser.Errors);
                }

               
            } catch(Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }


        [HttpPost("login")]

        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
             var user =  await _userManager.Users.FirstOrDefaultAsync(u => u.UserName == loginDto.USername);
                  if(user == null)
                  {
                      return Unauthorized("Invalid username or password");
                  }    

                  var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);  
                  if(!result.Succeeded)
                  {
                      return Unauthorized("Invalid username or password");
                  }
                  return Ok(new NewUserDto
                  {
                      UserName = user.UserName,
                      Email = user.Email,
                      Token = _tokenService.CreateToken(user)
                  });
        }
       
    }
}