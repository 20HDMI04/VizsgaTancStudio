using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace VizsgaTancStudio
{
    public class Statisztika
    {
        List<Course> courses = new List<Course>();
        public void Run()
        {
            Console.WriteLine();
            BeolvasasAdatbazisbol();

            GroupKurzusokSzama();
            LeghosszabbKurzus();
            KurzusKeresesNevSzerint();
        }

        public void BeolvasasAdatbazisbol()
        {
            var result = new List<Course>();
            String connectionString = "server=localhost;user=root;database=dancestudio;port=3306;password=root";
            try
            {
                var connection = new MySqlConnection(connectionString);
                connection.Open();
                
                const string sql = "SELECT id, name, type, length, instructor FROM courses ORDER BY id";
                var command = new MySqlCommand(sql, connection);
                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    var id = reader.GetInt32("id");
                    var name = reader.GetString("name");
                    var type = reader.GetString("type");
                    var length = reader.GetInt32("length");
                    var instructor = reader.GetString("instructor");
                    result.Add(new Course(id, name, type, length, instructor));
                }
                courses.Clear();
                courses.AddRange(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception:", ex);
                throw;
            }
        }

        public List<Course> KurzusVisszaad()
        {
            var result = new List<Course>();
            String connectionString = "server=localhost;user=root;database=dancestudio;port=3306;password=root";
            try
            {
                var connection = new MySqlConnection(connectionString);
                connection.Open();

                const string sql = "SELECT id, name, type, length, instructor FROM courses ORDER BY id";
                var command = new MySqlCommand(sql, connection);
                var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    var id = reader.GetInt32("id");
                    var name = reader.GetString("name");
                    var type = reader.GetString("type");
                    var length = reader.GetInt32("length");
                    var instructor = reader.GetString("instructor");
                    result.Add(new Course(id, name, type, length, instructor));
                }
                courses.Clear();
                courses.AddRange(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception:", ex);
                throw;
            }
            return result;
        }


        public void GroupKurzusokSzama()
        {
            Console.WriteLine("Kurzusok száma típusonként:");
            var groupedCourses = courses.Count(c => c.Type.Equals("group",StringComparison.OrdinalIgnoreCase));
            Console.WriteLine($"Csoportos kurzusok száma: {groupedCourses}");
        }

        public void LeghosszabbKurzus() {
            var longestCourse = courses.OrderByDescending(c => c.Length).FirstOrDefault();
            if (longestCourse != null)
            {
                Console.WriteLine("Leghosszabb kurzus:");
                Console.WriteLine(longestCourse.ToString());
            }
            else
            {
                Console.WriteLine("Nincs kurzus az adatbázisban.");
            }
        }

        public void KurzusKeresesNevSzerint() {
            Console.WriteLine("Adjon meg egy kurzus nevet:");
            var inputName = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrEmpty(inputName))
            {
                Console.WriteLine("Érvénytelen kurzus név.");
                return;
            }

            var exist = courses.Any(courses => courses.Name.Equals(inputName, StringComparison.OrdinalIgnoreCase));
            Console.WriteLine(exist
                ? $"A '{inputName}' kurzus megtalálható az adatbázisban."
                : $"A '{inputName}' kurzus nem található az adatbázisban.");
            var course = courses.FirstOrDefault(c => c.Name.Equals(inputName, StringComparison.OrdinalIgnoreCase));
            Console.WriteLine(exist ? $"A megadott kurzus oktatója: {course.Instructor}": "Nincs ilyen kurzus!");
        }
    }
}

