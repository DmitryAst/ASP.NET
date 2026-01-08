using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PromoCodeFactory.Core.Domain.PromoCodeManagement
{
    public class Preference
        : BaseEntity
    {
        [MaxLength(128)]
        public string Name { get; set; }
        
        [JsonIgnore]
        public ICollection<PromoCode> PromoCodes { get; set; }

        [JsonIgnore]
        public ICollection<Customer> Customers { get; set; }
    }
}