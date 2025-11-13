using Class;
using Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace Ne_Tumakov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Создаем команду
            List<Person> team = new List<Person>();
            team.Add(new Person("Алексей"));
            team.Add(new Person("Мария"));
            team.Add(new Person("Дмитрий "));
            team.Add(new Person("Елена"));
            team.Add(new Person("Сергей"));
            team.Add(new Person("Ольга"));
            team.Add(new Person("Иван"));
            team.Add(new Person("Анна"));
            team.Add(new Person("Павел"));
            team.Add(new Person("Наталья"));
            // Создаем проект
            Person customer = new Person("ТехноСистемы");
            Project project = new Project("Разработка Task Manager",new DateTime(2025, 1, 1), new DateTime(2025, 6, 30), customer, team[0]);

            Console.WriteLine("=== СОЗДАНИЕ ПРОЕКТА И ЗАДАЧ ===");
            // Создаем задачи (каждый получает минимум одну задачу)
            project.AddTask("Архитектура системы", new DateTime(2025, 2, 15), team[1]);
            project.AddTask("База данных", new DateTime(2025, 2, 28), team[2]);
            project.AddTask("Frontend", new DateTime(2025, 3, 20), team[3]);
            project.AddTask("Backend", new DateTime(2025, 4, 10), team[4]);
            project.AddTask("Тестирование", new DateTime(2025, 4, 25), team[5]);
            project.AddTask("Документация", new DateTime(2025, 5, 15), team[6]);
            project.AddTask("Деплой", new DateTime(2025, 6, 20), team[7]);
            project.AddTask("Поддержка", new DateTime(2025, 6, 25), team[8]);
            project.AddTask("Аналитика", new DateTime(2025, 1, 30), team[9]);
            project.AddTask("Дизайн", new DateTime(2025, 2, 10), team[1]);

            // Переводим проект в исполнение
            project.StartExecution();
            Console.WriteLine($"Проект переведен в статус: {project.Status}");
            Console.WriteLine("\n=== РАБОТА С ЗАДАЧАМИ ===");
            // Исполнители берут задачи в работу
            foreach (ProjectTask task in project.Tasks)
            {
                task.StartWork();
            }
            // Делегируем одну задачу
            project.Tasks[2].TransferTask(team[0]);
            Console.WriteLine($"Задача делегирована: {project.Tasks[2].Description}");
            // Создаем отчеты по всем задачам
            foreach (ProjectTask task in project.Tasks)
            {
                task.CreateReport($"Отчет по задаче: {task.Description}");
            }
            // Утверждаем отчеты
            foreach (ProjectTask task in project.Tasks)
            {
                task.ApproveReport();
            }
            // Закрываем проект
            project.CloseProject();

            // Проверяем результаты
            Console.WriteLine("\n=== РЕЗУЛЬТАТЫ ===");
            Console.WriteLine($"Всего задач: {project.Tasks.Count}");
            Console.WriteLine($"Выполнено задач: {project.GetCompletedTasksCount()}");
            // Проверяем, все ли участники получили задачи
            bool allMembersHaveTasks = project.CheckAllTeamMembersHaveTasks(team);
            Console.WriteLine($"Все участники получили задачи: {allMembersHaveTasks}");

            // Считаем участников без задач
            var membersWithoutTasks = 0;
            foreach (Person person in team)
            {
                bool hasTask = false;
                foreach (ProjectTask task in project.Tasks)
                {
                    if (task.Executor != null && task.Executor.Name == person.Name)
                    {
                        hasTask = true;
                        break;
                    }
                }
                if (!hasTask)
                {
                    membersWithoutTasks++;
                }
            }
            Console.WriteLine($"Участников без задач: {membersWithoutTasks}");
        }
    }
}
