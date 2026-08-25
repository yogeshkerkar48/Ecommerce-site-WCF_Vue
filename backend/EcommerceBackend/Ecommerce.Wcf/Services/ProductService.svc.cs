using System;
using System.Globalization;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using Ecommerce.Core.Interfaces;
using Ecommerce.Core.ViewModels;
using Ecommerce.Wcf.Contracts;
using Unity;

namespace Ecommerce.Wcf.Services
{
    // Product catalog REST API.
    // GET /Services/ProductService.svc/products?categoryId=&minPrice=&maxPrice=&sortBy=
    // sortBy: name | price_asc | price_desc  (mirrors the legacy filter form)
    [ServiceContract(Namespace = "")]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    public class ProductService
    {
        private readonly IProductService _productService;

        public ProductService()
        {
            _productService = UnityConfig.Container.Resolve<IProductService>();
        }

        [OperationContract]
        [WebGet(UriTemplate = "products?categoryId={categoryId}&minPrice={minPrice}&maxPrice={maxPrice}&sortBy={sortBy}", ResponseFormat = WebMessageFormat.Json)]
        public ProductListDto GetProducts(string categoryId, string minPrice, string maxPrice, string sortBy)
        {
            var filter = new ProductFilterViewModel
            {
                CategoryId = ParseNullableInt(categoryId),
                MinPrice = ParseNullableDecimal(minPrice),
                MaxPrice = ParseNullableDecimal(maxPrice),
                SortBy = string.IsNullOrWhiteSpace(sortBy) ? "name" : sortBy
            };

            var result = _productService.GetList(filter);
            var dto = new ProductListDto();
            foreach (var p in result.Products)
            {
                dto.Products.Add(Mappers.ToDto(p));
            }
            return dto;
        }

        [OperationContract]
        [WebGet(UriTemplate = "products/{id}", ResponseFormat = WebMessageFormat.Json)]
        public ProductDetailDto GetProduct(string id)
        {
            var productId = ParseNullableInt(id) ?? 0;
            var vm = _productService.GetDetail(productId);
            if (vm == null)
            {
                // 404 mirrors the legacy "Product not found" panel.
                if (WebOperationContext.Current != null)
                {
                    WebOperationContext.Current.OutgoingResponse.StatusCode = System.Net.HttpStatusCode.NotFound;
                }
                return null;
            }
            return Mappers.ToDto(vm);
        }

        private static int? ParseNullableInt(string value)
        {
            int result;
            return int.TryParse(value, out result) ? result : (int?)null;
        }

        private static decimal? ParseNullableDecimal(string value)
        {
            decimal result;
            return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out result)
                ? result
                : (decimal?)null;
        }
    }
}
