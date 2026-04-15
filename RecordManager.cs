using MongoDB.Bson;
using MongoDB.Driver;

namespace Coursework
{
    // Manages the internal data structure for all records using MongoDB.
    // Acts as the central data controller between the UI and the database.
    public class RecordManager
    {
        // IMongoCollection is the MongoDB equivalent of a SQL Table or a C# List.
        // It holds all our polymorphic Person objects safely on the hard drive.
        private readonly IMongoCollection<Person> _personCollection;

        // Initializes the manager and sets up the database connection
        public RecordManager()
        {
            // Wrap the connection logic in a try-catch block to handle potential errors gracefully
            try
            {
                // 1. Establish the connection string to the local database server
                var client = new MongoClient("mongodb://localhost:27017");

                // 2. Connect to the SchoolDB database (creates it if it doesn't exist)
                var database = client.GetDatabase("SchoolDB");

                // 3. Connect to the Persons collection (creates it if it doesn't exist)
                _personCollection = database.GetCollection<Person>("Persons");
            }
            catch (Exception ex)
            {
                // If the server is offline, throw a clean error back to the Form
                throw new Exception("Could not connect to the database. Please ensure MongoDB Community Server is running.\n\n" + ex.Message);  
            }
        }

        // Adds a new person record to the MongoDB system.
        public void AddRecord(Person p)
        {
            if (p != null)
            {
                // InsertOne translates the C# object into BSON and writes it to the database
                _personCollection.InsertOne(p);
            }
        }

        // Updates an existing record
        // Note: MUST explicitly tell MongoDB to overwrite the old document.
        public void UpdateRecord(Person p)
        {
            if (p != null)
            {
                // Find the existing database document that has the same ID
                var filter = Builders<Person>.Filter.Eq(person => person.ID, p.ID);

                // Replace the old document entirely with our updated C# object
                _personCollection.ReplaceOne(filter, p);
            }
        }

        // Removes an existing person record from the database.
        public void DeleteRecord(Person p)
        {
            if (p != null)
            {
                // Locate the document by its unique GUID
                var filter = Builders<Person>.Filter.Eq(person => person.ID, p.ID);

                // Permanently delete it from the hard drive
                _personCollection.DeleteOne(filter);
            }
        }

        // Retrieves all records currently stored in the system.
        public List<Person> GetAllRecords()
        {
            // Find(_ => true) means "Give me everything, apply no filters."
            // .ToList() pulls the data from the DB into the app's memory.
            return _personCollection.Find(_ => true).ToList();
        }

        // Filters and returns records matching a specific role.
        public List<Person> GetRecordsByRole(string role)
        {
            // BsonRegularExpression with "^role$" means exact match, "i" means ignore case.
            // This replicates your original StringComparison.OrdinalIgnoreCase logic.
            var regex = new BsonRegularExpression($"^{role}$", "i");
            var filter = Builders<Person>.Filter.Regex(p => p.Role, regex);

            return _personCollection.Find(filter).ToList();
        }

        // Searches records by matching a keyword against Name, Email, or Telephone.
        public List<Person> SearchRecords(string keyword)
        {
            // If search is empty, return everything to save database processing power
            if (string.IsNullOrWhiteSpace(keyword)) return GetAllRecords();

            // "i" ensures the search ignores capitalization (e.g., "john" finds "John")
            var regex = new BsonRegularExpression(keyword, "i");

            // Builders.Filter.Or acts just like the "||" operator in your old LINQ query
            var filter = Builders<Person>.Filter.Or(
                Builders<Person>.Filter.Regex(p => p.Name, regex),
                Builders<Person>.Filter.Regex(p => p.Email, regex),
                Builders<Person>.Filter.Regex(p => p.Telephone, regex)
            );

            // Execute the search on the database and return the matching list
            return _personCollection.Find(filter).ToList();
        }

        // Abstraction layer for MVC architecture.
        public string GetRecordDetails(Person p)
        {
            // This method doesn't need to talk to the database at all!
            // It simply asks the C# object to format its own data.
            if (p == null) return "Error: No record selected.";
            return p.GetDetailInfo();
        }

        // Checks if an email or phone already exists in the system.
        public bool IsDuplicate(string email, string phone, string excludeId = null)
        {
            // Create exact-match, case-insensitive rules for Email and Phone
            var emailRegex = new BsonRegularExpression($"^{email}$", "i");
            var phoneRegex = new BsonRegularExpression($"^{phone}$", "i");

            // Look for anyone who has this email OR phone
            var duplicateFilter = Builders<Person>.Filter.Or(
                Builders<Person>.Filter.Regex(p => p.Email, emailRegex),
                Builders<Person>.Filter.Regex(p => p.Telephone, phoneRegex)
            );

            // If we are editing, we must ignore the current person's ID so they don't trigger their own duplicate warning
            if (!string.IsNullOrEmpty(excludeId))
            {
                var ignoreCurrentPersonFilter = Builders<Person>.Filter.Ne(p => p.ID, excludeId);

                // Combine the rules: (Email matches OR Phone matches) AND (ID does NOT match)
                duplicateFilter = Builders<Person>.Filter.And(duplicateFilter, ignoreCurrentPersonFilter);
            }

            // .Any() returns true the moment it finds even one match, which is highly efficient
            return _personCollection.Find(duplicateFilter).Any();
        }
    }
}
