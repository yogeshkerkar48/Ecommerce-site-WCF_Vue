using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Net;
using System.Text.RegularExpressions;
using Ecommerce.Core.Interfaces;
using Ecommerce.Core.Models;
using Ecommerce.Core.ViewModels;
using Ecommerce.Wcf.Contracts;
using Unity;

namespace Ecommerce.Wcf.Services
{
    // Checkout REST API. Replaces the session-based 3-step wizard: the Vue
    // app keeps the wizard state client-side and submits everything to one
    // atomic "complete" operation.
    // POST /Services/CheckoutService.svc/complete
    //
    // Prices are re-loaded from the database (never trusted from the client)
    // and the shipping cost is recomputed from ShippingViewModel.Options,
    // matching how the legacy server computed totals.
    //
    // Error handling: no exceptions are thrown - the HTTP status is set and
    // an {"error": "..."} body is returned (thrown WebFaultExceptions pause
    // the VS debugger and stall every other request on the host).
    [ServiceContract(Namespace = "")]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    public class CheckoutService
    {
        private readonly ICheckoutService _checkoutService;
        private readonly IProductRepository _productRepository;

        public CheckoutService()
        {
            _checkoutService = UnityConfig.Container.Resolve<ICheckoutService>();
            _productRepository = UnityConfig.Container.Resolve<IProductRepository>();
        }

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "complete", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
        public CheckoutResponse Complete(CheckoutRequest request)
        {
            // Purchasing requires a logged-in user (Bearer token).
            var user = AuthService.CurrentUser();
            if (user == null)
            {
                AuthService.SetStatus(HttpStatusCode.Unauthorized);
                return null;
            }

            if (request == null || request.Lines == null || request.Lines.Count == 0
                || request.Address == null || string.IsNullOrEmpty(request.Address.Email))
            {
                return Invalid("Your cart is empty.");
            }

            var shippingCost = ShippingViewModel.CostFor(request.ShippingMethod);
            if (shippingCost == 0m)
            {
                return Invalid("Please choose a shipping method.");
            }

            var cardError = ValidateCard(request);
            if (cardError != null)
            {
                return Invalid(cardError);
            }

            // Rebuild the cart with authoritative DB prices.
            var cart = new Cart();
            foreach (var line in request.Lines)
            {
                if (line.Quantity <= 0) continue;
                var product = _productRepository.GetById(line.ProductId);
                if (product == null || !product.IsActive)
                {
                    return Invalid("Product " + line.ProductId + " is no longer available.");
                }
                cart.Items.Add(new CartLine
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = line.Quantity
                });
            }

            if (cart.Items.Count == 0)
            {
                return Invalid("Your cart is empty.");
            }

            var info = new CheckoutInfo
            {
                Address = new AddressViewModel
                {
                    FullName = request.Address.FullName,
                    // Authoritative email from the authenticated account so the
                    // order always appears under My Orders for this user.
                    Email = user.Email,
                    AddressLine = request.Address.AddressLine,
                    City = request.Address.City,
                    PostalCode = request.Address.PostalCode,
                    Country = request.Address.Country
                },
                ShippingMethod = request.ShippingMethod,
                ShippingCost = shippingCost
            };

            var orderId = _checkoutService.CompleteOrder(info, cart);
            var total = cart.TotalPrice + info.ShippingCost;

            return new CheckoutResponse { OrderId = orderId, Total = total };
        }

        private static CheckoutResponse Invalid(string message)
        {
            AuthService.SetStatus(HttpStatusCode.BadRequest);
            return new CheckoutResponse { Error = message };
        }

        // Payment validation, same rules and messages as the legacy
        // Payment.aspx validators (plus a real expiry-date check).
        // Returns the error message, or null when the card data is valid.
        private static string ValidateCard(CheckoutRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CardName))
            {
                return "The Name on card field is required.";
            }
            if (string.IsNullOrWhiteSpace(request.CardNumber)
                || !Regex.IsMatch(request.CardNumber.Trim(), @"^\d{13,19}$"))
            {
                return "Enter a valid card number.";
            }

            var expiryError = ValidateExpiry(request.Expiry);
            if (expiryError != null)
            {
                return expiryError;
            }

            if (string.IsNullOrWhiteSpace(request.Cvv)
                || !Regex.IsMatch(request.Cvv.Trim(), @"^\d{3,4}$"))
            {
                return "3-4 digits";
            }

            return null;
        }

        private static string ValidateExpiry(string expiry)
        {
            if (string.IsNullOrWhiteSpace(expiry))
            {
                return "The Expiry field is required.";
            }

            var match = Regex.Match(expiry.Trim(), @"^(0[1-9]|1[0-2])/(\d{2})$");
            if (!match.Success)
            {
                return "Use MM/YY";
            }

            var month = int.Parse(match.Groups[1].Value);
            var year = 2000 + int.Parse(match.Groups[2].Value);
            var now = DateTime.Now;

            // A card is valid through the last day of its expiry month:
            // expired only once the expiry month starts before the current month.
            if (new DateTime(year, month, 1) < new DateTime(now.Year, now.Month, 1))
            {
                return "The card has expired.";
            }

            return null;
        }
    }
}
