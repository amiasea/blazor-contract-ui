using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Amiasea.Blazor.Contract.Ui;

public interface IUiModule
{
    string DisplayName { get; }
    string BaseRoute { get; }          // e.g., "/core"
    string IconCss { get; }            // e.g., "bi bi-gear-fill"
    int Order { get; }                 // Controls menu sorting
    Assembly ComponentAssembly { get; } // So the Host router discovers @page routes automatically

    void ConfigureServices(IServiceCollection services, IConfiguration configuration);
}