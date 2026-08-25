using System;
using Ecommerce.Core.Interfaces;
using Ecommerce.Data.Repositories;
using Ecommerce.Services;
using Unity;

namespace Ecommerce.Wcf
{
    // WCF has no built-in dependency resolver. The Unity container is built
    // once at startup (Global.asax) and exposed statically so each service
    // implementation can resolve the shared business services.
    public static class UnityConfig
    {
        public static IUnityContainer Container { get; private set; }

        public static void RegisterComponents()
        {
            var container = new UnityContainer();

            container.RegisterType<IProductRepository, ProductRepository>();
            container.RegisterType<ICategoryRepository, CategoryRepository>();
            container.RegisterType<IProductService, ProductService>();
            container.RegisterType<ICategoryService, CategoryService>();
            container.RegisterType<ICartService, CartService>();
            container.RegisterType<IOrderRepository, OrderRepository>();
            container.RegisterType<ICheckoutService, CheckoutService>();
            container.RegisterType<IOrderService, OrderService>();

            WarmUp(container);

            Container = container;
        }

        // Unity builds each type's resolution pipeline lazily on first
        // resolve; concurrent first-time resolves can race and make a WCF
        // service fail to activate (ServiceActivationException). Resolving
        // every registration once at startup removes that cold-start race.
        // Touching the product service also pre-loads the EF6 model metadata
        // (which has the same first-use concurrency hazard).
        private static void WarmUp(IUnityContainer container)
        {
            var warmTypes = new[]
            {
                typeof(IProductRepository),
                typeof(ICategoryRepository),
                typeof(IProductService),
                typeof(ICategoryService),
                typeof(ICartService),
                typeof(IOrderRepository),
                typeof(ICheckoutService),
                typeof(IOrderService)
            };

            foreach (var t in warmTypes)
            {
                try
                {
                    container.Resolve(t);
                }
                catch (Exception)
                {
                    // Startup must never crash; per-type failures surface
                    // on the requests that need them.
                }
            }

            try
            {
                var products = container.Resolve<IProductService>();
                products.GetList(new Ecommerce.Core.ViewModels.ProductFilterViewModel());
            }
            catch (Exception)
            {
                // Database unavailable at startup is not fatal here.
            }
        }
    }
}
