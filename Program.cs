using Microsoft.Extensions.DependencyInjection;
using MusicPlayerDI;

class Program
{
    static void Main(string[] args)
    {
        // Создаем DI-контейнер
        var services = new ServiceCollection();

        // Регистрируем зависимости
        services.AddSingleton<ILogger, ConsoleLogger>();
        services.AddSingleton<IMusic, ClassicalMusic>(); // Используем ClassicalMusic
                                                         // Чтобы использовать RockMusic, просто закомментируйте строку выше и раскомментируйте следующую:
                                                         // services.AddSingleton<IMusic, RockMusic>();

        services.AddSingleton<MusicPlayer>();

        // Строим ServiceProvider
        var serviceProvider = services.BuildServiceProvider();

        // Задание 8: Получаем экземпляр MusicPlayer и вызываем метод
        var musicPlayer = serviceProvider.GetRequiredService<MusicPlayer>();
        musicPlayer.PlayMusic();

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}