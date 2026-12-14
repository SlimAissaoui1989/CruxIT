using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;

namespace CruxIT.Library.Jsons
{
    public class SimpleTypeConverter<T> : JsonConverter<T>
    {
        private readonly Func<Type, bool>? _ignorePropertyType;

        public SimpleTypeConverter() { }

        public SimpleTypeConverter(Func<Type, bool> ignorePropertyType)
        {
            _ignorePropertyType = ignorePropertyType;
        }

        private readonly List<Type> SimpleTypes = new List<Type>
    {
        typeof(string), typeof(int), typeof(decimal), typeof(double), typeof(float), typeof(char),
        typeof(bool), typeof(byte), typeof(sbyte), typeof(short), typeof(ushort),
        typeof(uint), typeof(long), typeof(ulong), typeof(DateTime)
    };

        private bool IsSimpleType(Type type)
        {
            return SimpleTypes.Contains(type) || type.IsArray && IsSimpleType(type.GetElementType()!)
                   || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>)
                       && IsSimpleType(Nullable.GetUnderlyingType(type)!));
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            if (_ignorePropertyType is not null)
            {
                var filteredOptions = new JsonSerializerOptions(options);
                filteredOptions.Converters.Remove(this);
                var resolver = filteredOptions.TypeInfoResolver ?? new DefaultJsonTypeInfoResolver();
                filteredOptions.TypeInfoResolver = resolver.WithAddedModifier(typeInfo =>
                {
                    for (var index = typeInfo.Properties.Count - 1; index >= 0; index--)
                    {
                        var property = typeInfo.Properties[index];
                        if (_ignorePropertyType(property.PropertyType))
                            typeInfo.Properties.RemoveAt(index);
                        else if (property.Get is not null && !IsSimpleType(property.PropertyType))
                            property.Get = _ => CxObjectHelper.GetDefault(property.PropertyType);
                    }
                });

                JsonSerializer.Serialize(writer, value, filteredOptions);
                return;
            }

            var innerOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                PropertyNamingPolicy = null,
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(value, innerOptions);
            T? valueCloned = JsonSerializer.Deserialize<T>(json);
            if (valueCloned != null)
            {
                IEnumerable<PropertyInfo> propertyInfos = valueCloned.GetType().GetProperties();
                foreach (PropertyInfo propertyInfo in propertyInfos)
                {
                    if (!IsSimpleType(propertyInfo.PropertyType))
                    {
                        propertyInfo.SetValue(valueCloned, CxObjectHelper.GetDefault(propertyInfo.PropertyType));
                    }
                }
                JsonSerializer.Serialize(writer, valueCloned);
            }
            else
                JsonSerializer.Serialize(writer, json);
        }

        public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            throw new NotImplementedException(); // This example focuses only on serialization.
        }
    }
}
