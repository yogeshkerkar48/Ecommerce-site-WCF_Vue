using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Ecommerce.Wcf.Contracts
{
    // Wire-format DTOs (camelCase JSON). Core POCOs stay untouched; the WCF
    // layer owns the API shape. Legacy "~/Content/..." image URLs are mapped
    // to the Vue app's "/img/..." public folder.
    [DataContract]
    public class ProductDto
    {
        [DataMember(Name = "id")]
        public int Id { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "description")]
        public string Description { get; set; }

        [DataMember(Name = "price")]
        public decimal Price { get; set; }

        [DataMember(Name = "thumbnailUrl")]
        public string ThumbnailUrl { get; set; }

        [DataMember(Name = "categoryId")]
        public int CategoryId { get; set; }
    }

    [DataContract]
    public class ProductImageDto
    {
        [DataMember(Name = "id")]
        public int Id { get; set; }

        [DataMember(Name = "url")]
        public string Url { get; set; }
    }

    [DataContract]
    public class ProductVariantDto
    {
        [DataMember(Name = "id")]
        public int Id { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }
    }

    [DataContract]
    public class ProductDetailDto
    {
        [DataMember(Name = "product")]
        public ProductDto Product { get; set; }

        [DataMember(Name = "images")]
        public List<ProductImageDto> Images { get; set; } = new List<ProductImageDto>();

        [DataMember(Name = "variants")]
        public List<ProductVariantDto> Variants { get; set; } = new List<ProductVariantDto>();

        [DataMember(Name = "selectedVariantId")]
        public int SelectedVariantId { get; set; }
    }

    [DataContract]
    public class ProductListDto
    {
        [DataMember(Name = "products")]
        public List<ProductDto> Products { get; set; } = new List<ProductDto>();
    }

    [DataContract]
    public class CategoryNodeDto
    {
        [DataMember(Name = "id")]
        public int Id { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "children")]
        public List<CategoryNodeDto> Children { get; set; } = new List<CategoryNodeDto>();
    }

    public static class Mappers
    {
        internal static string MapImageUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return url;
            // "/Content/img/x.png" or "~/Content/img/x.png" -> "/img/x.png"
            // (the Vue app serves product images from its public /img folder)
            return System.Text.RegularExpressions.Regex.Replace(
                url, @"^~?/Content", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }

        internal static ProductDto ToDto(Core.Models.Product p)
        {
            return new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                ThumbnailUrl = MapImageUrl(p.ThumbnailUrl),
                CategoryId = p.CategoryId
            };
        }

        internal static ProductDetailDto ToDto(Core.ViewModels.ProductDetailViewModel vm)
        {
            return new ProductDetailDto
            {
                Product = ToDto(vm.Product),
                Images = vm.Images
                    .ConvertAll(i => new ProductImageDto { Id = i.Id, Url = MapImageUrl(i.Url) }),
                Variants = vm.Variants
                    .ConvertAll(v => new ProductVariantDto { Id = v.Id, Name = v.Name }),
                SelectedVariantId = vm.SelectedVariantId
            };
        }

        internal static CategoryNodeDto ToDto(Core.ViewModels.CategoryNode node)
        {
            return new CategoryNodeDto
            {
                Id = node.Id,
                Name = node.Name,
                Children = node.Children.ConvertAll(ToDto)
            };
        }
    }
}
