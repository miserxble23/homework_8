using Enums;
using System;
using System.Collections.Generic;
namespace Class
{
    public class Person
    {
        public string Name { get; set; }
        public Person(string name)
        {
            Name = name;
        }
    }

    public class Report
    {
        public string Text { get; set; }
        public DateTime Date { get; set; }
        public Person Executor { get; set; }
    }

    public class ProjectTask
    {
        public string Description { get; set; }
        public DateTime Deadline { get; set; }
        public Person Initiator { get; set; }
        public Person Executor { get; set; }
        public TaskStatus Status { get; set; }
        public Report Report { get; set; }
        public ProjectTask(string desc, DateTime deadline, Person initiator, Person executor)
        {
            Description = desc;
            Deadline = deadline;
            Initiator = initiator;
            Executor = executor;
            Status = TaskStatus.Assigned;
        }
        public void StartWork()
        {
            Status = TaskStatus.InProgress;
        }

        public void TransferTask(Person newExecutor)
        {
            Executor = newExecutor;
            Status = TaskStatus.Assigned;
        }

        public void Reject()
        {
            Executor = null;
        }

        public void CreateReport(string text)
        {
            Report = new Report();
            Report.Text = text;
            Report.Date = DateTime.Now;
            Report.Executor = Executor;
            Status = TaskStatus.Review;
        }

        public void ApproveReport()
        {
            Status = TaskStatus.Completed;
        }

        public void ReturnReport()
        {
            Status = TaskStatus.InProgress;
        }
    }
    public class Project
    {
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Person Customer { get; set; }
        public Person TeamLead { get; set; }
        public List<ProjectTask> Tasks { get; set; }
        public ProjectStatus Status { get; set; }

        public Project(string desc, DateTime start, DateTime end, Person customer, Person lead)
        {
            Description = desc;
            StartDate = start;
            EndDate = end;
            Customer = customer;
            TeamLead = lead;
            Tasks = new List<ProjectTask>();
            Status = ProjectStatus.Project;
        }
        public void AddTask(string desc, DateTime deadline, Person executor)
        {
            if (Status == ProjectStatus.Project)
            {
                ProjectTask newTask = new ProjectTask(desc, deadline, TeamLead, executor);
                Tasks.Add(newTask);
            }
        }
        public void StartExecution()
        {
            if (Status == ProjectStatus.Project && Tasks.Count > 0)
            {
                Status = ProjectStatus.Execution;
                Console.WriteLine($"Проект {Description} переведен в статус исполнение");
            }
        }
        public void CloseProject()
        {
            bool allTasksCompleted = true;

            // Проверяем каждую задачу в цикле
            foreach (ProjectTask task in Tasks)
            {
                if (task.Status != TaskStatus.Completed)
                {
                    allTasksCompleted = false;
                    break;
                }
            }
            if (allTasksCompleted)
            {
                Status = ProjectStatus.Closed;
                Console.WriteLine($"Проект {Description} успешно закрыт");
            }
            else
            {
                Console.WriteLine("Ошибка: не все задачи завершены");
            }
        }
        // Метод для получения количества выполненных задач
        public int GetCompletedTasksCount()
        {
            int count = 0;
            foreach (ProjectTask task in Tasks)
            {
                if (task.Status == TaskStatus.Completed)
                {
                    count++;
                }
            }
            return count;
        }
        // Метод для проверки, все ли участники получили задачи
        public bool CheckAllTeamMembersHaveTasks(List<Person> team)
        {
            foreach (Person person in team)
            {
                bool hasTask = false;
                foreach (ProjectTask task in Tasks)
                {
                    if (task.Executor != null && task.Executor.Name == person.Name)
                    {
                        hasTask = true;
                        break;
                    }
                }
                if (!hasTask)
                {
                    return false;
                }
            }
            return true;
        }
        public void PrintProjectInfo()
        {
            Console.WriteLine($"Проект: {Description}");
            Console.WriteLine($"Сроки: {StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}");
            Console.WriteLine($"Заказчик: {Customer.Name}");
            Console.WriteLine($"Тимлид: {TeamLead.Name}");
            Console.WriteLine($"Статус: {Status}");
            Console.WriteLine($"Количество задач: {Tasks.Count}");
            Console.WriteLine($"Выполнено задач: {GetCompletedTasksCount()}");
        }
    }
}

