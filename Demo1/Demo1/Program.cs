namespace Demo1
{
    //access modefiers allowed in namespace: public, internal (defult acces modefier is internal )
    #region Intro OOP
    //OOP
    //-Object Oriented Programming,how to design software using objects,classes,interfaces,inheritance,encapsulation,polymorphism

    //object(real entity): data + behavior
    #endregion
    #region pillars of OOP
    // 1.Encapsulation: handilig data and behavior together in a class, hiding internal details and providing public methods to access and modify the data
    // 2.Abstraction: hiding complex implementation details and showing only the necessary features of an object
    // 3.Inheritance: a mechanism where a new class called a child or subclass is derived
    // 4.polimorphism: one method can have many forms, the same method name can be used for different types of objects by using method overloading or method overriding
    #endregion
    #region custom types
    /*
    -enum
    -struct
    -interface
    -class
    -record  
    -delegate
     */
    //only created in namespace, not inside a method
    #endregion

    internal class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            #region user defined data types
            //organize data in a structured way, create custom data types that represent real-world entities or concepts, and encapsulate related data and behavior together

            #endregion
            #region custom types 

            #region class
            //defult access modefier for class is internal
            //defult access modefier for class members is private
            //allowed access modefiers for class members: public, private, protected, internal, protected internal, private protected
            //class is a reference type
            #endregion
            #region struct
            //defult access modefier for struct is internal
            //defult access modefier for struct members is private
            //allowed access modefiers for struct members: public, private, internal
            //struct is a value type, while class is a reference type
            #endregion
            #region enum
            //defult access modefier for enum is internal
            //allowed access modefiers for enum members: public, private, internal
            #endregion
            #region interface
            //defult access modefier for interface is internal 
            //allowed access modefiers for interface members: public(defult), internal ,protected private
            //contain only method signatures, properties, events, and indexers, but no implementation
            //contain static methods 
            #endregion
            #region record
            //defult access modefier for record is internal
            //defult access modefier for record members is private
            //allowed access modefiers for record members: public, private, internal
            //record is a reference type, while struct is a value type
            //record is immutable by defult, while class is mutable by defult
            #endregion
            #endregion

            #region using custom types
            #region class
            //Student student1 = new Student();
            //student1.Name = "John";
            //student1.Age = 20;
            //student1.describe();
            #endregion
            #region contructors
            //a special method that is called when an object is created, used to initialize the object
            //constructor overloading: creating multiple constructors with different parameters
            //Student s1 = new Student("John", 20);
            //Student s2 = new Student("33");
            //s2.describe();

            //chaining  test
            //Student s3 = new Student("bassant");
            //s3.describe();
            #endregion
            #region struct
            //Point p1 = new Point(3, 4);
            //Console.WriteLine($"Point p1: X={p1.X}, Y={p1.Y}");
            //Console.WriteLine($"Distance from origin: {p1.DistanceFromOrigen()}");
            //Point p2 = new Point();
            //Console.WriteLine($"Point p2: X={p2.X}, Y={p2.Y}");
            //Console.WriteLine($"Distance from origin: {p2.DistanceFromOrigen()}");
            //Point p3 = new Point { X = 5, Y = 12 };
            //Console.WriteLine($"Point p3: X={p3.X}, Y={p3.Y}");
            //Console.WriteLine($"Distance from origin: {p3.DistanceFromOrigen()}");
            //Point p4 = p1; //struct is a value type, so it creates a copy of p1
            //Console.WriteLine($"Point p4: X={p4.X}, Y={p4.Y}");
            //Console.WriteLine($"Distance from origin: {p4.DistanceFromOrigen()}");
            //p4.X = 10; //modifying p4 does not affect p1
            //Console.WriteLine($"Point p4: X={p4.X}, Y={p4.Y}");
            //Console.WriteLine($"Point p1: X={p1.X}, Y={p1.Y}");
            #endregion
            #region class liberies
            //collection of classes, interfaces, structs, enums
            #endregion
            #endregion


            Console.ReadLine();
        }

    }
}
