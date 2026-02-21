using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using api.Interface;
using api.models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace api.Controllers
{
    [Route("[controller]")]
    public class PortofolioController : Controller
    {
       
       private readonly UserManager<AppUser> _userManager;
         private readonly IstockRepository _stockRepo;
       public PortofolioController(UserManager<AppUser> userManager,
       IstockRepository stockRepo)
       {
           _userManager = userManager;
           _stockRepo = stockRepo;
       }
}
}