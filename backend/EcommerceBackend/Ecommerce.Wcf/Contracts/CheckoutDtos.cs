using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Ecommerce.Wcf.Contracts
{
    [DataContract]
    public class AddressDto
    {
        [DataMember(Name = "fullName")]
        public string FullName { get; set; }

        [DataMember(Name = "email")]
        public string Email { get; set; }

        [DataMember(Name = "addressLine")]
        public string AddressLine { get; set; }

        [DataMember(Name = "city")]
        public string City { get; set; }

        [DataMember(Name = "postalCode")]
        public string PostalCode { get; set; }

        [DataMember(Name = "country")]
        public string Country { get; set; }
    }

    [DataContract]
    public class CartLineDto
    {
        [DataMember(Name = "productId")]
        public int ProductId { get; set; }

        [DataMember(Name = "quantity")]
        public int Quantity { get; set; }
    }

    [DataContract]
    public class CheckoutRequest
    {
        [DataMember(Name = "address")]
        public AddressDto Address { get; set; }

        [DataMember(Name = "shippingMethod")]
        public string ShippingMethod { get; set; }

        [DataMember(Name = "lines")]
        public List<CartLineDto> Lines { get; set; }

        // Payment details are validated and discarded (never stored) - the
        // store has no real payment gateway; parity with the legacy
        // server-side validators is the goal.
        [DataMember(Name = "cardName")]
        public string CardName { get; set; }

        [DataMember(Name = "cardNumber")]
        public string CardNumber { get; set; }

        [DataMember(Name = "expiry")]
        public string Expiry { get; set; }

        [DataMember(Name = "cvv")]
        public string Cvv { get; set; }
    }

    [DataContract]
    public class CheckoutResponse
    {
        [DataMember(Name = "orderId", EmitDefaultValue = false)]
        public int OrderId { get; set; }

        [DataMember(Name = "total", EmitDefaultValue = false)]
        public decimal Total { get; set; }

        // Present only on failures (HTTP 400): {"error": "..."}
        [DataMember(Name = "error", EmitDefaultValue = false)]
        public string Error { get; set; }
    }

    [DataContract]
    public class OrderSummaryDto
    {
        [DataMember(Name = "orderId")]
        public int OrderId { get; set; }

        // ISO 8601 string: WCF's default /Date(...)/ JSON is awkward in JS.
        [DataMember(Name = "createdUtc")]
        public string CreatedUtc { get; set; }

        [DataMember(Name = "total")]
        public decimal Total { get; set; }
    }
}
