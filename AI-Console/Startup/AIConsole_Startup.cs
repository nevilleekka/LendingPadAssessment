using AI_Console.Plugins;
using Data;

namespace WebApi.Startup;

public class AIConsole_Startup : CoreStartup
{
    //   public CoreStartup coreStartup { get; set; }

    public AIConsole_Startup()
    {
        ConfigureObjectMapping();

    }

    public virtual void ConfigureServices(IServiceCollection services)
    {
        base.ConfigureServices(services);
        services.AddScoped<UserPlugin>();
    }


    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
    {
        next = base.Configure(next);
        return next;
    }

    public void ConfigureObjectMapping()
    {
   

    }


}
