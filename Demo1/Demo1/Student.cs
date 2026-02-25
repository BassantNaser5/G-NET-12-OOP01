using System;

namespace Demo1
{
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }

        //defult constructor removed if we create a custom constructor, if we want to use defult constructor we need to create it manually
        public Student()
        {
        }
        //constructor
        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public Student(int age)
        {
            Age = age;
        }
        //chaining  
        public Student(string name) : this(name, 25)
        {

        }
        public void describe()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
        
    }
}
