using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;

namespace api;

public class DesignTimeServices : IDesignTimeServices
{
    public void ConfigureDesignTimeServices(IServiceCollection services)
        => services.AddSingleton<IPluralizer, SpanishPluralizer>();
}

public class SpanishPluralizer : IPluralizer
{
    // empresas -> empresa | administradores -> administrador | evaluaciones -> evaluacion
    public string Singularize(string identifier)
    {
        if (identifier.EndsWith("ones", StringComparison.OrdinalIgnoreCase) ||
            identifier.EndsWith("ores", StringComparison.OrdinalIgnoreCase))
            return identifier[..^2];

        if (identifier.EndsWith("s", StringComparison.OrdinalIgnoreCase))
            return identifier[..^1];

        return identifier;
    }

    // Empresa -> Empresas | Administrador -> Administradores | Evaluacion -> Evaluaciones
    public string Pluralize(string identifier)
    {
        if (identifier.EndsWith("s", StringComparison.OrdinalIgnoreCase))
            return identifier;

        char last = char.ToLowerInvariant(identifier[^1]);
        return last is 'n' or 'r' or 'l' or 'd'
            ? identifier + "es"
            : identifier + "s";
    }
}