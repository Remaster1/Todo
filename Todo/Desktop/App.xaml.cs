using Application.Auth;
using Application.Todo;
using Application.User;
using Domain;
using Infrastructure.Mysql;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Desktop
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>

    public partial class App : System.Windows.Application
    {
        private IServiceCollection _services = null!;
        public IServiceProvider serviceProvider = null!;
        public new static App Current => (App)System.Windows.Application.Current;
        public App()
        {
            
            _services = new ServiceCollection()
           .AddTransient<IUserRepository, MysqlUserRepository>(sp =>
           {
               return new MysqlUserRepository("localhost", "todo", "root", "root");
           })
           .AddTransient<ITodoRepository, MysqlTodoRepository>(sp =>
           {
               return new MysqlTodoRepository("localhost", "todo", "root", "root");
           })
           .AddTransient<IUserService, UserService>()
           .AddTransient<ITodoService, TodoService>()
           .AddSingleton<UserContext>()
           .AddSingleton<ICurrentUser>(sp => sp.GetRequiredService<UserContext>())
           .AddTransient<IAuthService, LocalAuth>()
           .AddTransient<LoginWindow>()
           .AddTransient<RegisterWindow>()
           .AddTransient<MainWindow>();

            serviceProvider = _services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var loginWindow = serviceProvider.GetRequiredService<LoginWindow>();
            loginWindow.Show();
        }
    }

}
