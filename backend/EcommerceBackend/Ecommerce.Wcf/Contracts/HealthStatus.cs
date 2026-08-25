using System;
using System.Runtime.Serialization;

namespace Ecommerce.Wcf.Contracts
{
    // Health/ping payload returned by HealthService. DTOs live in this
    // contracts folder and are serialized as JSON by WCF (webHttp binding).
    [DataContract]
    public class HealthStatus
    {
        [DataMember(Name = "status")]
        public string Status { get; set; }

        [DataMember(Name = "database")]
        public string Database { get; set; }

        [DataMember(Name = "rootCategories")]
        public int RootCategories { get; set; }

        [DataMember(Name = "serverTimeUtc")]
        public DateTime ServerTimeUtc { get; set; }
    }
}
