using System;
using System.Collections.Generic;
using System.Text;

namespace RxMartBd.Core.Entities
{
    public class StoreSetting : BaseEntity
    {
        public string SettingKey { get; set; } = string.Empty; // e.g., "DeliveryCharge_InsideDhaka"
        public string SettingValue { get; set; } = string.Empty; // e.g., "60"
    }
}
