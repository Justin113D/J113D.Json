using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace J113D.Json
{
	internal class ReferenceManager : JsonConverter<ReferenceManager> // <-- this is a stupid workaround, but it works!
	{
		public Dictionary<string, IReferenceable> References { get; } = [];


		public override ReferenceManager? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			throw new UnreachableException();
		}

		public override void Write(Utf8JsonWriter writer, ReferenceManager value, JsonSerializerOptions options)
		{
			throw new UnreachableException();
		}
	}
}
