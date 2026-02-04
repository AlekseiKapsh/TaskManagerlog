using System;
using System.IO;
using Serilog;

namespace TaskManager
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(outputTemplate: "{Timestamp:HH:mm} [{Level}] {Message}{NewLine}{Exception}")
                .WriteTo.File("logs/tasks-.log", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            try
            {
                Log.Information("Запуск TaskManager");

                var manager = new TaskManager();

                
                manager.AddTask("Купить продукты");
                manager.AddTask("Сделать отчет");
                manager.AddTask("Позвонить другу");

                manager.CompleteTask(1);

                Console.WriteLine("Список задач:");
                foreach (var task in manager.GetAllTasks())
                {
                    Console.WriteLine($"  {task}");
                }

                manager.RemoveTask(2);

                Console.WriteLine("После удаления:");
                foreach (var task in manager.GetAllTasks())
                {
                    Console.WriteLine($"  {task}");
                }

                Log.Information("Завершение работы");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка в приложении");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}