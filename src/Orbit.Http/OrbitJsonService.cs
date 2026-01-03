using Newtonsoft.Json;

namespace Orbit.Http;

public class OrbitJsonService
{
    private readonly JsonSerializerSettings _jsonSerializerOptions;
    
    public OrbitJsonService()
    {
        _jsonSerializerOptions = new JsonSerializerSettings()
        {
            TypeNameHandling = TypeNameHandling.Auto,
            ContractResolver = new PrivateResolver(),
            ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor
        };

        _jsonSerializerOptions.Converters.Add(new DeepDictionaryConverter([]));
    }

    public OrbitJsonService(IEnumerable<JsonConverter> converters) : this()
    {
        foreach (var jsonConverter in converters)
        {
            _jsonSerializerOptions.Converters.Add(jsonConverter);
        }
    }
    
    public object? DeserializeObject(string json, Type type) => JsonConvert.DeserializeObject(json, type, _jsonSerializerOptions);
    public T? DeserializeObject<T>(string json) => JsonConvert.DeserializeObject<T>(json, _jsonSerializerOptions);

    public string SerializeObject(object obj) => JsonConvert.SerializeObject(obj, _jsonSerializerOptions);
}