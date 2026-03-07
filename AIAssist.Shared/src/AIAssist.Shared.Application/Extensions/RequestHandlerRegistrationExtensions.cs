using System.Reflection;
using AIAssist.Shared.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace AIAssist.Shared.Application.Extensions;

public static class RequestHandlerRegistrationExtensions
{
    private static readonly Type RequestHandlerType1 = typeof(IRequestHandler<>);
    private static readonly Type RequestHandlerType2 = typeof(IRequestHandler<,>);
    private const string KeySuffix = "RequestService";
    private const string HandlerInterfaceNamePrefix = "IRequestHandler`";

    public static IServiceCollection AddRequestHandlersFromAssembly(this IServiceCollection services, Assembly assembly)
    {
        foreach (var handlerType in assembly.GetTypes())
        {
            if (!handlerType.IsClass || handlerType.IsAbstract)
                continue;

            var handlerInterfaces = handlerType
                .GetInterfaces()
                .Where(IsRequestHandlerInterface)
                .ToArray();

            if (handlerInterfaces.Length == 0)
                continue;

            services.AddScoped(handlerType);
            var key = DeriveKey(handlerType.Name);

            foreach (var iface in handlerInterfaces)
            {
                if (IsRequestHandlerInterface(iface))
                    services.AddKeyedScoped(iface, key, handlerType);
            }
        }

        return services;
    }

    private static bool IsRequestHandlerInterface(Type iface) =>
        iface.IsGenericType &&
        iface.Name.StartsWith(HandlerInterfaceNamePrefix, StringComparison.Ordinal) &&
        (iface.GetGenericTypeDefinition() == RequestHandlerType1 ||
         iface.GetGenericTypeDefinition() == RequestHandlerType2);

    private static string DeriveKey(string typeName) =>
        typeName.EndsWith(KeySuffix, StringComparison.Ordinal)
            ? typeName[..^KeySuffix.Length]
            : typeName;
}