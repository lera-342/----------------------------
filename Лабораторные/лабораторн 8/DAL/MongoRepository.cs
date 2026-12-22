using System;
using MongoDB.Driver;
using Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MongoRepository<T> : IRepository<T> where T : class
    {
        private readonly IMongoCollection<T> _collection;
        private readonly string _idFieldName;

        public MongoRepository(IMongoCollection<T> collection, string idFieldName)
        {
            _collection = collection;
            _idFieldName = idFieldName;
        }
        public IEnumerable<T> GetAll()
        {
            return _collection.Find(_ => true).ToList();
        }

        public T Get(int id)
        {
       
            var filter = Builders<T>.Filter.Eq(_idFieldName, id);
            return _collection.Find(filter).FirstOrDefault();
        }

        public void Create(T item)
        {
            var idProperty = typeof(T).GetProperty(_idFieldName);
            if (idProperty != null && idProperty.PropertyType == typeof(int))
            {
                var currentId = (int)idProperty.GetValue(item);
                if (currentId == 0)
                {
                    var maxId = 0;
                    var all = _collection.Find(_ => true).ToList();
                    if (all.Any())
                    {
                        maxId = all.Max(x => (int)idProperty.GetValue(x));
                    }
                    idProperty.SetValue(item, maxId + 1);
                }
            }
            _collection.InsertOne(item);
        }

        public void Update(T item)
        {
            
            var idProperty = typeof(T).GetProperty(_idFieldName);
            if (idProperty == null) return;

            var idValue = idProperty.GetValue(item);
            var filter = Builders<T>.Filter.Eq(_idFieldName, idValue);

            _collection.ReplaceOne(filter, item);
        }

        public void Delete(int id)
        {
            var filter = Builders<T>.Filter.Eq(_idFieldName, id);
            _collection.DeleteOne(filter);
        }
    }
}
