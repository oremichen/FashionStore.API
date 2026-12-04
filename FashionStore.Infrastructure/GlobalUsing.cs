global using FashionStore.Domain.Entities;
global using FashionStore.Domain.Enums;
global using FashionStore.Domain.Abstractions.Notification;
global using FashionStore.Shared.Common;
global using FashionStore.Shared.Constants;
global using FashionStore.Infrastructure.Repository.NotificationRepo;
global using Microsoft.Extensions.DependencyInjection;
global using FashionStore.Infrastructure.Data;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.Logging;
global using Microsoft.Extensions.Hosting;
global using System.Text;
global using System.Text.Json;
global using System.Text.Json.Serialization;
global using FashionStore.Domain.Abstractions.Payments;
global using Microsoft.Extensions.Options;
global using System.Globalization;
global using System.Net.Http.Headers;
global using System.Net.Http.Json;
global using INotificationRepository = FashionStore.Domain.Abstractions.Notification.INotificationRepository;



