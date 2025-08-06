using System.Text.Json;

namespace Domain.VO;
public sealed class DatosEspecificosSolicitud : IEquatable<DatosEspecificosSolicitud>
{
    public string JsonValue { get; }

    private DatosEspecificosSolicitud(string jsonValue)
    {
        JsonValue = jsonValue;
    }

    public static DatosEspecificosSolicitud Create(string jsonValue)
    {
        if (string.IsNullOrWhiteSpace(jsonValue))
            throw new ArgumentException("Los datos específicos no pueden estar vacíos", nameof(jsonValue));

        try
        {
            JsonDocument.Parse(jsonValue);
        }
        catch (JsonException)
        {
            throw new ArgumentException("Los datos específicos deben ser JSON válido", nameof(jsonValue));
        }

        return new DatosEspecificosSolicitud(jsonValue);
    }

    public static DatosEspecificosSolicitud Create<T>(T obj) where T : class
    {
        var json = JsonSerializer.Serialize(obj, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        return new DatosEspecificosSolicitud(json);
    }

    public T? DeserializeTo<T>() where T : class
    {
        return JsonSerializer.Deserialize<T>(JsonValue, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
    }

    public bool Equals(DatosEspecificosSolicitud? other) =>
        other is not null && JsonValue == other.JsonValue;

    public override bool Equals(object? obj) =>
        obj is DatosEspecificosSolicitud other && Equals(other);

    public override int GetHashCode() => JsonValue.GetHashCode();
    public override string ToString() => JsonValue;

    public static implicit operator string(DatosEspecificosSolicitud datos) => datos.JsonValue;
    public static explicit operator DatosEspecificosSolicitud(string json) => Create(json);
}
