namespace FashionStore.Infrastructure
{
    public static class ServiceCollection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddOptions<Images.CloudinarySettings>()
                .BindConfiguration(Images.CloudinarySettings.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();
            services.AddScoped<FashionStore.Domain.Abstractions.Images.ICloudinaryImageService,
                Images.CloudinaryImageService>();
            services.AddScoped<FashionStore.Domain.Abstractions.Videos.ICloudinaryVideoService,
                Images.CloudinaryVideoService>();
            services.AddScoped<FashionStore.Domain.Abstractions.Images.IImageProcessor,
                Images.ImageProcessor>();
            services.AddScoped<FashionStore.Domain.Abstractions.Encryption.IRsaEncryptionService,
                Security.RsaEncryptionService>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.Categories.ICategoryRepository,
                Repository.CategoryRepo.CategoryRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.Brands.IBrandRepository,
                Repository.BrandRepo.BrandRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.Types.ITypeRepository,
                Repository.TypeRepo.TypeRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.MainCarousels.IMainCarouselRepository,
                Repository.MainCarouselRepo.MainCarouselRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.Products.IProductRepository,
                Repository.ProductRepo.ProductRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.PromotionBanners.IPromotionBannerRepository,
                Repository.PromotionBannerRepo.PromotionBannerRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.CatalogOptions.ICatalogOptionRepository,
                Repository.CatalogOptionRepo.CatalogOptionRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.PromotionVideos.IPromotionVideoRepository,
                Repository.PromotionVideoRepo.PromotionVideoRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.Contacts.IContactUsConfigurationRepository,
                Repository.ContactUsRepo.ContactUsConfigurationRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.Contacts.IContactUsRepository,
                Repository.ContactRepo.ContactUsRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.Users.IUserRepository,
                Repository.UserRepo.UserRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.Orders.IOrderRepository,
                Repository.OrderRepo.OrderRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.Carts.ICartRepository,
                Repository.CartRepo.CartRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.Wishlists.IWishlistRepository,
                Repository.WishlistRepo.WishlistRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.Delivery.IDeliveryRepository,
                Repository.DeliveryRepo.DeliveryRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.Auth.IAuthSessionRepository,
                Repository.AuthRepo.AuthSessionRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.Activities.IActivityRepository,
                Repository.ActivityRepo.ActivityRepository>();
            services.AddScoped<FashionStore.Domain.Abstractions.Delivery.IDeliveryMethodClassifier,
                Delivery.DeliveryMethodClassifier>();
            services.AddScoped<Delivery.PickupDeliveryStrategy>();
            services.AddScoped<Delivery.ShippingDeliveryStrategy>();
            services.AddScoped<FashionStore.Domain.Abstractions.Delivery.IDeliveryMethodFactory,
                Delivery.DeliveryMethodFactory>();
            services.AddOptions<Payments.PaystackSettings>()
                .BindConfiguration(Payments.PaystackSettings.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();
            services.AddScoped<FashionStore.Domain.Abstractions.Payments.IPaystackClient,
                Payments.PaystackClient>();
            services.AddScoped<Payments.PaystackPaymentGateway>();
            services.AddScoped<FashionStore.Domain.Abstractions.Payments.IPaymentGatewayFactory,
                Payments.PaymentGatewayFactory>();

            services.AddScoped<IEmailNotificationService, Notification.EmailNotificationService>();
            services.AddScoped<IEmailTemplateRenderer, Notification.EmailTemplateRenderer>();
            services.AddScoped<FashionStore.Domain.Abstractions.Orders.IOrderItemHtmlRendererService,
                Orders.OrderItemHtmlRendererService>();
            services.AddScoped<IEmailProvider, Notification.PostmarkEmailProvider>();
            services.AddScoped<IEmailProvider, Notification.AmazonSesEmailProvider>();
            services.AddHttpClient<ISmsProvider, Notification.TwilioSmsProvider>();
            services.AddSingleton<Messages.NotificationQueue.EmailNotificationQueueService>();
            services.AddSingleton<IEmailNotificationQueueService>(provider =>
                provider.GetRequiredService<Messages.NotificationQueue.EmailNotificationQueueService>());
            services.AddHostedService<Messages.NotificationQueue.EmailNotificationProcessorService>();
            services.AddHostedService<Messages.NotificationQueue.PendingEmailNotificationProcessorService>();
            services.AddHostedService<Messages.Inventory.ExpiredInventoryReservationProcessorService>();
            return services;
        }
    }
}
