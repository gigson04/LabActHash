using System;
using System.Collections;

namespace LabActHash
{
    internal class Student
    {
        public int ID;
        public string Name;
        public string Address;
        public string Contact;

        public Student(int id, string name, string address, string contact)
        {
            ID = id;
            Name = name;
            Address = address;
            Contact = contact;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Hashtable StudentInfo = new Hashtable();

            // Sample Records
            StudentInfo.Add(101, new Student(101, "Jose Marie Chou", "Solano", "N/A"));
            StudentInfo.Add(    102, new Student(102, "Marites Alcantara", "Bayombong", "09181234567"));
            StudentInfo.Add(    103, new Student(103, "Pepito Montalaban", "Aritao", "09191234567"));

            string choice = "Y";

            Console.WriteLine("WELCOME TO MY HASHTABLE PROGRAM");

            while (choice.ToUpper() == "Y")
            {
                Console.WriteLine("Here are the Available Records:");
                Console.WriteLine("Student ID");

                // Display all Student IDs
                foreach (int id in StudentInfo.Keys)
                {
                    Console.WriteLine(id);
                }
                Console.WriteLine();
                Console.Write("Enter look up id: ");
                int lookupID;
                if (!int.TryParse(Console.ReadLine(), out lookupID))
                {
                    Console.WriteLine("Invalid input. Please enter a valid numeric ID.");
                    continue;
                }
                Console.WriteLine();

                // Lookup and display student information
                if (StudentInfo.ContainsKey(lookupID))
                {
                    Student s = (Student)StudentInfo[lookupID];

                    Console.WriteLine("Here is the detailed information:");
                    Console.WriteLine("Student ID:     " + s.ID);
                    Console.WriteLine("Name:           " + s.Name);
                    Console.WriteLine("Address:        " + s.Address);
                    Console.WriteLine("Contact no:     " + s.Contact);
                }
                else
                {
                    Console.WriteLine("Record is not existing!");
                }

                // Prompt to search another record
                Console.WriteLine();
                Console.Write("Would you like to search another record? [Y/N]: ");
                choice = Console.ReadLine();
                Console.WriteLine();
            }

            Console.WriteLine("Program ended.");
            Console.ReadLine();
        }
    }
}
