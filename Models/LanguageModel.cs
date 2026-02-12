using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Annytab.Frodling.Models;

// This class represent a language model
public class LanguageModel {

    #region Variables

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; } = null;
    public string? Culture { get; set; } = null;
    public IDictionary<string, string>? Translations { get; set; }

    #endregion

    // Convert the object to a json string
    public override string ToString() {

        return JsonSerializer.Serialize<LanguageModel>(this);

    } // End of the ToString method
 
} // End of the class