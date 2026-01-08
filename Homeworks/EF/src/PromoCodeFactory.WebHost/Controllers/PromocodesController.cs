using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PromoCodeFactory.Core.Abstractions.Repositories;
using PromoCodeFactory.Core.Domain.Administration;
using PromoCodeFactory.Core.Domain.PromoCodeManagement;
using PromoCodeFactory.DataAccess.Repositories;
using PromoCodeFactory.WebHost.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace PromoCodeFactory.WebHost.Controllers
{
    /// <summary>
    /// Промокоды
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PromocodesController
        : ControllerBase
    {
        private readonly IEfRepository<PromoCode> _repository;

        public PromocodesController(IEfRepository<PromoCode> repository)
        {
            _repository = repository;
        }


        /// <summary>
        /// Получить все промокоды
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<PromoCodeShortResponse>>> GetPromocodesAsync()
        {
            var lst = await _repository.GetAllAsync();

            return lst.Select(x => new PromoCodeShortResponse() {
                Id = x.Id,
                BeginDate = x.BeginDate.ToString("o", new CultureInfo("ru-RU")),
                EndDate = x.EndDate.ToString("o", new CultureInfo("ru-RU")),
                Code = x.Code,
                PartnerName = x.PartnerName,
                ServiceInfo = x.ServiceInfo
            }).ToList();             
        }

        /// <summary>
        /// Создать промокод и выдать его клиентам с указанным предпочтением
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GivePromoCodesToCustomersWithPreferenceAsync(GivePromoCodeRequest request)
        {

            var rep = (EfRepository<PromoCode>)_repository;
            var dataContext = rep.DateContext;
            var customers = await dataContext.Customers.Where(c => c.Preferences.Any(p => p.Id == Guid.Parse(request.Preference))).ToListAsync();
            var employees = await dataContext.Employees.ToListAsync(); 
            var employee = employees.FirstOrDefault(e => request.PartnerName == e.FullName);

            foreach (var custom in customers)
            {
                if (custom.PromoCodes != null && custom.PromoCodes.Any(p => p.PreferenceId == Guid.Parse(request.Preference)))
                    continue; // если уже выдан прмокод, не выдаем
                var promoCode = new PromoCode() { 
                    Id = Guid.NewGuid(),
                    Code = request.PromoCode,
                    PartnerName = request.PartnerName,
                    ServiceInfo = request.ServiceInfo,
                    PreferenceId = Guid.Parse(request.Preference),
                    CustomerId = custom.Id, 
                    BeginDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(7),
                    PartnerManagerId = employee == default ? null : employee.Id
                };                
                await dataContext.Set<PromoCode>().AddAsync(promoCode);
                employee.AppliedPromocodesCount++;
                dataContext.Set<Employee>().Update(employee);
                
                await dataContext.SaveChangesAsync();                
            }
           
            return Ok();            
        }
    }
}