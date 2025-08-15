using System.Text.Json;
using Pozdravluator.Models;

namespace Pozdravluator.Services
{
    public class BirthdayManager
    {
        private List<Person> _people = new List<Person>();

        public void AddPerson(Person person)
        {
            _people.Add(person);
        }

        public void RemovePerson(string name)
        {
            _people.RemoveAll(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public void EditPerson(string oldName, Person newPerson)
        {
            var person = _people.FirstOrDefault(p => p.Name.Equals(oldName, StringComparison.OrdinalIgnoreCase));
            if (person != null)
            {
                person.Name = newPerson.Name;
                person.BirthDate = newPerson.BirthDate;
            }
        }

        public List<Person> GetAllBirthdays()
        {
            return _people.OrderBy(p => p.BirthDate).ToList();
        }

        public List<Person> GetUpcomingBirthdays(int days = 7)
        {
            var today = DateTime.Today;
            return _people
                .Where(p =>
                {
                    var nextBirthday = p.BirthDate.Date.AddYears(today.Year - p.BirthDate.Year);
                    if (nextBirthday < today) nextBirthday = nextBirthday.AddYears(1);
                    return (nextBirthday - today).TotalDays <= days;
                })
                .OrderBy(p => p.BirthDate)
                .ToList();
        }

        public void SaveToFile(string filePath)
        {
            var json = JsonSerializer.Serialize(_people, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public void LoadFromFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                _people = JsonSerializer.Deserialize<List<Person>>(json);
            }
        }
    }
}
