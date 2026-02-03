using PersonalProject_2026_C_.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace PersonalProject_2026_C_
{
    internal class FileHandler
    {
        private string path = @"C:\Users\aaliy\OneDrive\Documents\summative_note.txt";
        public FileHandler()
        {
            if (!File.Exists(path))
            {
                File.Create(path).Close();
            }
        }
        public List<Employee> ReadUsers()
        {
            List<Employee> users = new List<Employee>();
            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines) 
            {
                string[] parts = line.Split(',');
                if (parts.Length == 2)
                {
                    users.Add(new Employee(parts[0], parts[1]));
                }
            }

            return users;
        }

        public void SaveUsers(List<Employee> users)
        {
            string[] lines = users.Select(u => u.ToString()).ToArray();
            File.WriteAllLines(path, lines);
        }
    }
}
