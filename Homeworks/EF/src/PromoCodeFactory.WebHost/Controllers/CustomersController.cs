using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PromoCodeFactory.Core.Abstractions.Repositories;
using PromoCodeFactory.Core.Domain.PromoCodeManagement;
using PromoCodeFactory.DataAccess.Repositories;
using PromoCodeFactory.WebHost.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PromoCodeFactory.WebHost.Controllers
{
    /// <summary>
    /// Клиенты
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CustomersController
        : ControllerBase
    {
        private readonly IEfRepository<Customer> _repository;

        public CustomersController(IEfRepository<Customer> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Получение всех клиентов
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerShortResponse>>> GetCustomersAsync()
        {
            var list = await _repository.GetAllAsync();

            return list.Select(x => new CustomerShortResponse()
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email

            }).ToList();           
        }


        /// <summary>
        /// Получение клиента по id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerResponse>> GetCustomerAsync(Guid id)
        {
            var el = await _repository.GetByIdAsync(id, c => c.Include(o => o.Preferences)
                                                    .Include(o => o.PromoCodes)
                                                    );
            if (el == null)
                return BadRequest("Пользовател не найден");

            CustomerResponse response = new CustomerResponse()
            {
                Id = el.Id,
                FirstName = el.FirstName,
                LastName = el.LastName,
                Email = el.Email,
                Preferences = el.Preferences.Select(p => new PrefernceResponse()
                {
                    Id = p.Id,
                    Name = p.Name                    
                }).ToList(),
                PromoCodes = el.PromoCodes.Select(pc => new PromoCodeShortResponse()
                {
                    Id = pc.Id,
                    Code = pc.Code,
                    ServiceInfo = pc.ServiceInfo,
                    BeginDate = pc.BeginDate.ToString("o"),
                    EndDate = pc.EndDate.ToString("o"),
                    PartnerName = pc.PartnerName
                }).ToList()
            };

            return response;
        }

        /// <summary>
        /// Создание клиента
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CustomerResponse> CreateCustomerAsync(CreateOrEditCustomerRequest request)
        {
            //TODO: Добавить создание нового клиента вместе с его предпочтениями
            //throw new NotImplementedException();

            EfRepository<Customer> rep = (EfRepository<Customer>)_repository;
            List<Preference> preferences = null;
            if(request.PreferenceIds.Any())    
                preferences = await rep.DateContext.Set<Preference>().Where(x => request.PreferenceIds.Contains(x.Id)).ToListAsync();

            var customer = new Customer()
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Id = Guid.NewGuid(),
                Preferences = preferences
            };
            await _repository.AddAsync(customer);

            var customerResponse = new CustomerResponse()
            {
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                Id = customer.Id,
                Preferences = preferences.Select(p => new PrefernceResponse() { 
                    Id = p.Id,
                    Name = p.Name
                }).ToList()                
            };

            return customerResponse;

        }

        /// <summary>
        /// Редактирование клиента
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> EditCustomersAsync(Guid id, CreateOrEditCustomerRequest request)
        {
            var customer = await _repository.GetByIdAsync(id);
            if (customer == null)
                return BadRequest("Клиент не найден");

            EfRepository<Customer> rep = (EfRepository<Customer>)_repository;
            List<Preference> preferences = null;
            if (request.PreferenceIds.Any())
                preferences = await rep.DateContext.Set<Preference>().Where(x => request.PreferenceIds.Contains(x.Id)).ToListAsync();
            
            customer.FirstName = request.FirstName;
            customer.LastName = request.LastName;
            customer.Email = request.Email;
            customer.Preferences = preferences;

            await _repository.UpdateAsync(customer);

            var customerResponse = new CustomerResponse()
            {
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                Id = customer.Id,
                Preferences = preferences.Select(p => new PrefernceResponse()
                {
                    Id = p.Id,
                    Name = p.Name
                }).ToList()
            };

            return Ok();
        }

        /// <summary>
        /// Удаление клиента
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        public async Task<IActionResult> DeleteCustomer(Guid id)
        {
            await _repository.DeleteAsync(id);

            return Ok();
        }
    }
}