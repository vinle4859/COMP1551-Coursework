using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Coursework
{
    // Abstract base class representing a generic system user.
    // Cannot be instantiated directly; enforces polymorphism across derived classes.
    // [MONGODB] This tells MongoDB about the inherited classes so it can load them correctly!
    // When MongoDB saves the record, it automatically adds a hidden "_t" field to track the exact class type.
    // When it loads the data back, it reads "_t" and creates the correct object (Teacher, Student, etc.).
    [BsonKnownTypes(typeof(Teacher), typeof(Student), typeof(Administration))]
    public abstract class Person
    {
        // [BsonId] tells MongoDB: "Use this property as the primary key (_id) for the document."
        [BsonId]

        // [BsonRepresentation] tells MongoDB: "In the C# app, this is a string, 
        // but store it safely in the database without altering its format."
        // This is to reuse your existing Guid.NewGuid().ToString() logic!
        [BsonRepresentation(BsonType.String)]
        public string ID { get; set; }
        public string Name { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }

        // You can leave the Role property as-is, or even remove it, because MongoDB 
        // will use the class type (Teacher vs Student) to figure this out automatically now!
        public string Role { get; set; }

        // Abstract method to be overridden by child classes to return role-specific details.
        // <returns>Formatted string containing specific attributes.</returns>
        public abstract string GetDetailInfo();
    }
}
