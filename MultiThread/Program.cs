using System;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;

namespace MultiThread;


//1. task

//class Program
//{
//    static void Main(string[] args)
//    {
//        Console.Write("Emnter the way to collection (dll or exe): ");
//        string way = Console.ReadLine();

//        try
//        {
//            Assembly assembl = Assembly.LoadFrom(way);

//            Console.WriteLine($"\nТипи у збірці '{assembl.FullName}':");

//            foreach (Type type in assembl.GetTypes())
//            {
//                Console.WriteLine($"- {type.FullName}");
//            }
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Помилка: {ex.Message}");
//        }
//    }
//}

//2. task


//class Program
//{
//    static void Main()
//    {
//        Person person = new Person();

//        Type type = typeof(Person);

//        Console.WriteLine("Private field ");
//        foreach (var field in type.GetFields(BindingFlags.NonPublic | BindingFlags.Instance))
//        {
//            Console.WriteLine($"- {field.Name} = {field.GetValue(person)}");
//        }

//        Console.WriteLine("Private method");
//        foreach (var method in type.GetMethods(BindingFlags.NonPublic | BindingFlags.Instance))
//        {
//            Console.WriteLine($"- {method.Name}");
//        }

//        var nameField = type.GetField("Name", BindingFlags.NonPublic | BindingFlags.Instance);
//        nameField.SetValue(person, "Michael");

//        var sayHelloMethod = type.GetMethod("Say hallo", BindingFlags.NonPublic | BindingFlags.Instance);
//        sayHelloMethod.Invoke(person, null);
//    }

//    public class Person
//    {
//        private string name = "Standart Name";
//        private int age = 18;

//        private void SayHello()
//        {
//            Console.WriteLine($"Halllo! My name {name} and my {age} years old");
//        }

//        private void SecretMethod()
//        {
//            Console.WriteLine("Secret method");
//        }
//    }
//}

//3. task

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter the way to collection ");
//        string way = Console.ReadLine();

//        Assembly assembl = Assembly.LoadFrom(way);
//        Type interfaceType = typeof(IModule);

//        foreach (Type type in assembl.GetTypes())
//        {
//            if (interfaceType.IsAssignableFrom(type) && !type.IsInterface && !type.IsAbstract)
//            {
//                IModule moduleInstance = (IModule)Activator.CreateInstance(type);
//                moduleInstance.Execute();
//                return;
//            }
//        }

//        Console.WriteLine("Not found type, who relized IModule...");
//    }

//    public class SampleModule : IModule
//    {
//        public void Execute()
//        {
//            Console.WriteLine("Module worked!");
//        }
//    }

//    public interface IModule
//    {
//        void Execute();
//    }
//}

//4. task

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter the way .NET-collection: ");
//        string way = Console.ReadLine();

//        try
//        {
//            Assembly assembl = Assembly.LoadFrom(way);
//            Console.WriteLine($"Name collection: {assembl.GetName().Name}");
//            Console.WriteLine($"Version: {assembl.GetName().Version}\n");

//            var types = assembl.GetTypes();
//            var grouped = types
//                .GroupBy(t => t.Namespace ?? "No namespace")
//                .OrderBy(g => g.Key);

//            foreach (var group in grouped)
//            {
//                Console.WriteLine($"Namespace: {group.Key}");
//                Console.WriteLine($"  Count types: {group.Count()}");

//                foreach (var type in group)
//                {
//                    Console.WriteLine($"    - {type.Name}");
//                }

//                Console.WriteLine();
//            }
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Analyz error: {ex.Message}");
//        }
//    }
//}