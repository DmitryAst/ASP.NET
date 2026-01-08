using PromoCodeFactory.Core.Domain;
using PromoCodeFactory.Core.Domain.Administration;
using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime;
using System.Text.Json.Serialization;

namespace PromoCodeFactory.Core.Domain.PromoCodeManagement
{
    public class PromoCode
        : BaseEntity
    {
        [MaxLength(128)]
        public string Code { get; set; }

        [MaxLength(128)]
        public string ServiceInfo { get; set; }

        public DateTime BeginDate { get; set; }

        public DateTime EndDate { get; set; }

        [MaxLength(128)]
        public string PartnerName { get; set; }

        public Guid? PartnerManagerId { get; set; } // в дз почему-то не указано, что есть ссылка на Employee

        [JsonIgnore]
        public Employee? PartnerManager { get; set; }

        
        public Guid PreferenceId { get; set; }

        [JsonIgnore]
        public Preference Preference { get; set; }


        public Guid CustomerId { get; set; }

        [JsonIgnore]
        public Customer Customer { get; set; }
    }
}