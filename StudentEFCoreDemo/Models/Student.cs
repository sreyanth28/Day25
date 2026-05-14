//this file will act as a model for the Application student management system.
namespace StudentEFCoreDemo.Models
{
    public class Student
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int Age { get; set; }

    }
}