var manager = new ConsoleApp3.UserManager();
manager.AddUser("test");
Console.WriteLine(manager.RemoveUser("test")); // Должно вывести True