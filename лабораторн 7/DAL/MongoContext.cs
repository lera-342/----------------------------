using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Domain;

namespace DAL
{
    public class MongoContext
    {
        private readonly IMongoDatabase _database;

        
        public MongoContext(string connectionString)
        {
            var client = new MongoClient(connectionString);

            
            var connectionStringParts = connectionString.Split('/');
            var dbName = connectionStringParts.Length > 3 ? connectionStringParts[3] : "club";

            _database = client.GetDatabase(dbName);
        }
        public IMongoCollection<client> Clients => _database.GetCollection<client>("Clients");
        public IMongoCollection<subscription> Subscriptions => _database.GetCollection<subscription>("Subscriptions");
        
    }
}
