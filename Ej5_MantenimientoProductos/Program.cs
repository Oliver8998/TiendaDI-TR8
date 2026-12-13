using Microsoft.Extensions.Configuration;

namespace TiendaDI
{
    internal static class Program
    {
        public static IConfiguration Config { get; private set; } = null!;

        [STAThread]
        static void Main()
        {
            Config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddUserSecrets(typeof(Program).Assembly, optional: true)
            .AddEnvironmentVariables("TIENDADI_")
            .Build();

            ApplicationConfiguration.Initialize();
            Application.Run(new FrmMantenimientoProductos());
        }
    }
    
}
