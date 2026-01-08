using PromoCodeFactory.Core.Domain;
using PromoCodeFactory.Core.Domain.PromoCodeManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PromoCodeFactory.Core.Domain.Administration
{
    public class Employee
        : BaseEntity
    {
        [MaxLength(128)]
        public string FirstName { get; set; }

        [MaxLength(128)]
        public string LastName { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        [MaxLength(128)]
        public string Email { get; set; }

        public Guid RoleId { get; set; }

        [JsonIgnore]
        public Role Role { get; set; }

        public int AppliedPromocodesCount { get; set; }


        [JsonIgnore]
        public ICollection<PromoCode>? PromoCodes { get; set; }

        [MaxLength(16)]
        public string Phone { get; set; }

    }
}