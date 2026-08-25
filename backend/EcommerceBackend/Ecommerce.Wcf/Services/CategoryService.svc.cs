using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using Ecommerce.Core.Interfaces;
using Ecommerce.Wcf.Contracts;
using Unity;

namespace Ecommerce.Wcf.Services
{
    // Category tree REST API (sidebar). Server-side MemoryCache is kept from
    // the legacy CategoryService.
    // GET /Services/CategoryService.svc/tree
    [ServiceContract(Namespace = "")]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    public class CategoryService
    {
        private readonly ICategoryService _categoryService;

        public CategoryService()
        {
            _categoryService = UnityConfig.Container.Resolve<ICategoryService>();
        }

        [OperationContract]
        [WebGet(UriTemplate = "tree", ResponseFormat = WebMessageFormat.Json)]
        public List<CategoryNodeDto> GetTree()
        {
            var tree = _categoryService.GetTree();
            return tree.ConvertAll(Mappers.ToDto);
        }
    }
}
