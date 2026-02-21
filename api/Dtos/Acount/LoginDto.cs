using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.Acount
{
    public class LoginDto
    {
        [Required]
        public string? USername { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}