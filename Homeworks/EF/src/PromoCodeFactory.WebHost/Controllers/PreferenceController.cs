using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PromoCodeFactory.Core.Abstractions.Repositories;
using PromoCodeFactory.Core.Domain.PromoCodeManagement;
using PromoCodeFactory.WebHost.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PromoCodeFactory.WebHost.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreferenceController : ControllerBase
    {
        private readonly IEfRepository<Preference> _repository;

        public PreferenceController(IEfRepository<Preference> repository)
        {
            _repository = repository;
        }


        /// <summary>
        /// Получить все Предпочтения
        /// </summary>
        /// <returns>список Предпочтений</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrefernceResponse>>> GetPreferncesAsync()
        {
            var lst = await _repository.GetAllAsync();
          
            return lst.Select(x => new PrefernceResponse() { 
                Id = x.Id,
                Name = x.Name
            }).ToList();           
        }

    }
}
