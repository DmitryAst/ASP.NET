using PromoCodeFactory.Core.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PromoCodeFactory.Core.Domain.PromoCodeManagement
{
    public class Customer
        : BaseEntity
    {
        [MaxLength(128)]
        public string FirstName { get; set; }
        [MaxLength(128)]
        public string LastName { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        [MaxLength(128)]
        public string Email { get; set; }

        //TODO: Списки Preferences и Promocodes 
        public ICollection<Preference> Preferences { get; set; }
    
        public ICollection<PromoCode> PromoCodes { get; set; }
    }
}