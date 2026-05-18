using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace J113D.Json
{
	/// <summary>
	/// Generic interface for serializing the object behind an interface, as opposed to the interface it self
	/// </summary>
	/// <typeparam name="T">The interface type</typeparam>
	public class InterfaceJsonSerializer<T> : JsonConverter<T> where T : notnull
	{
		/// <inheritdoc/>
		public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			throw new NotSupportedException("Cannot read interfaces!");
		}

		/// <inheritdoc/>
		public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
		{
			JsonSerializer.Serialize(writer, value, value.GetType(), options);
		}
	}
}
