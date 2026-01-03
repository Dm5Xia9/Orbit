// Licensed to the Diagramm (ООО "ПЛАНИТ") under one or more agreements.

using System.Collections;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class DeepDictionaryConverter : JsonConverter
{
    private readonly List<Func<Type, IDictionary?>> _dictionaryMap;

    public DeepDictionaryConverter(List<Func<Type, IDictionary?>> dictionaryMap)
    {
        _dictionaryMap = dictionaryMap;
    }

    public override bool CanConvert(Type objectType)
    {
        return typeof(IDictionary).IsAssignableFrom(objectType) ||
               IsGenericDictionary(objectType);
    }

    private bool IsGenericDictionary(Type type)
    {
        return type.IsGenericType &&
               type.GetGenericTypeDefinition() == typeof(IDictionary<,>);
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        // Определяем типы ключа и значения
        Type keyType, valueType;

        if (objectType.IsGenericType && objectType.GetGenericTypeDefinition() == typeof(Dictionary<,>))
        {
            keyType = objectType.GetGenericArguments()[0];
            valueType = objectType.GetGenericArguments()[1];
        }
        else
        {
            var dictionaryInterface = objectType.GetInterfaces()
                .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDictionary<,>));

            if (dictionaryInterface == null)
            {
                throw new JsonSerializationException("Type is not a dictionary");
            }

            keyType = dictionaryInterface.GetGenericArguments()[0];
            valueType = dictionaryInterface.GetGenericArguments()[1];
        }

        IDictionary? dictionary = null;
        foreach (var item in _dictionaryMap)
        {
            dictionary = item(objectType);
            if (dictionary != null)
            {
                break;
            }
        }

        if (dictionary == null)
        {
            dictionary = (IDictionary)Activator.CreateInstance(objectType);

        }

        var isNull = false;
        JArray? jArray = null!;
        try
        {
            jArray = JArray.Load(reader);
        }
        catch (JsonReaderException ex)
        {
            if (ex.Message.Contains("Current JsonReader item is not an array: Null"))
            {
                isNull = true;
            }
        }
        catch (Exception)
        {
            throw;
        }

        if (isNull == false)
        {
            foreach (var item in jArray)
            {
                var key = item["key"].ToObject(keyType, serializer);
                var value = item["value"].ToObject(valueType, serializer);
                dictionary.Add(key, value);
            }
        }

        return dictionary;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        var dictionary = (IDictionary)value;

        writer.WriteStartArray();

        foreach (DictionaryEntry entry in dictionary)
        {
            writer.WriteStartObject();
            writer.WritePropertyName("key");
            serializer.Serialize(writer, entry.Key);
            writer.WritePropertyName("value");
            serializer.Serialize(writer, entry.Value);
            writer.WriteEndObject();
        }

        writer.WriteEndArray();
    }
}
