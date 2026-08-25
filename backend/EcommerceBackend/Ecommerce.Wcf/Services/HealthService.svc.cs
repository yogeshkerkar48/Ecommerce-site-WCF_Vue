using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using Ecommerce.Core.Interfaces;
using Ecommerce.Wcf.Contracts;
using Unity;

namespace Ecommerce.Wcf.Services
{
    // Simple diagnostics endpoint proving the hosting + DI + EF + SQL stack
    // works end to end. GET /Services/HealthService.svc/status
    [ServiceContract(Namespace = "")]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    public class HealthService
    {
        private readonly ICategoryService _categoryService;

        public HealthService()
        {
            _categoryService = UnityConfig.Container.Resolve<ICategoryService>();
        }

        [OperationContract]
        [WebGet(UriTemplate = "status", ResponseFormat = WebMessageFormat.Json)]
        public HealthStatus Status()
        {
            var tree = _categoryService.GetTree();
            return new HealthStatus
            {
                Status = "ok",
                Database = "reachable",
                RootCategories = tree.Count,
                ServerTimeUtc = DateTime.UtcNow
            };
        }
    }
}
