using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace projetTP.Models
{
    public class MovieReview
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; } // L'ID MongoDB est un ObjectId

        public int MovieId { get; set; } // Fait référence à l'ID du film dans MySQL
        public string CustomerName { get; set; } = string.Empty;
        public int Rating { get; set; } // Note de 1 à 5
        public string? Comment { get; set; }
        public List<string>? Tags { get; set; } // Exemple de structure flexible : étiquettes
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}