using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BService.Models
{
    public class Order
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        public string UrunAdi { get; set; } = string.Empty;
        public int Adet { get; set; }
    }
}
