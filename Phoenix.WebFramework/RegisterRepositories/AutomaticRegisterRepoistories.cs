using Phoenix.Data.Repositories;
using System.Reflection;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class IServiceCollectionExtensions
    {
        public static void AddRepositories(this IServiceCollection services, Assembly assembly)
        {
            var repositoryTypes = assembly.GetTypes()
                .Where(type => !type.IsAbstract && !type.IsInterface
                && type.GetInterfaces().Any(x => x.IsGenericType
                && x.GetGenericTypeDefinition() == typeof(IRepository<>)));

            var nonBaseRepos = repositoryTypes.Where(t => t != typeof(Repository<>));

            foreach (var repositoryType in nonBaseRepos)
            {
                var interfaces = repositoryType.GetInterfaces()
                    .Where(r => !r.Name.Contains("IRepository"))
                    .ToList();

                if (interfaces.Count() != 1)
                {
                    throw new InvalidOperationException($"Repository '{repositoryType.Name}' must implement only one interface that implements IRepositoryBase<T>.");
                }

                services.AddScoped(interfaces[0], repositoryType);

            }
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        }
    }
}