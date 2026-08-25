using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Net;
using Ecommerce.Core.Interfaces;
using Ecommerce.Wcf.Contracts;
using Unity;

namespace Ecommerce.Wcf.Services
{
    // Order history REST API. Protected by the bearer token (the legacy
    // equivalent was <location deny users="?"> on Account/Orders.aspx).
    // GET /Services/OrderService.svc/orders
    [ServiceContract(Namespace = "")]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    public class OrderService
    {
        private readonly IOrderService _orderService;

        public OrderService()
        {
            _orderService = UnityConfig.Container.Resolve<IOrderService>();
        }

        [OperationContract]
        [WebGet(UriTemplate = "orders", ResponseFormat = WebMessageFormat.Json)]
        public List<OrderSummaryDto> GetOrders()
        {
            var user = AuthService.CurrentUser();
            if (user == null)
            {
                // No throw: status only (WebFaultException pauses the VS
                // debugger and stalls the whole host).
                AuthService.SetStatus(HttpStatusCode.Unauthorized);
                return null;
            }

            var history = _orderService.GetHistory(user.Email);
            return history.Select(o => new OrderSummaryDto
            {
                OrderId = o.OrderId,
                CreatedUtc = o.CreatedUtc.ToString("o"),
                Total = o.Total
            }).ToList();
        }
    }
}
