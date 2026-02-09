using Functions.Attributes;
using Microsoft.Azure.Functions.Worker;
using System.Reflection;

namespace Functions.Infrastructure;

public static class ProtectedFunctionsScanner
{
    public static ISet<string> ScanProtectedFunctions()
    {
        var protectedFunctions = new HashSet<string>();
        var assembly = Assembly.GetExecutingAssembly();

        foreach (var type in assembly.GetTypes())
        {
            var classMethods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance);

            foreach (var method in classMethods)
            {
                var functionAttribute = method.GetCustomAttribute<FunctionAttribute>();

                if (functionAttribute is null)
                    continue;

                var hasRequireAuth = method.GetCustomAttributes<RequireAuthAttribute>().Any()
                    || type.GetCustomAttributes<RequireAuthAttribute>().Any();

                if (hasRequireAuth)
                {
                    protectedFunctions.Add(functionAttribute.Name);
                }
            }
        }

        return protectedFunctions;
    }
}
