using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;

namespace J113D.Json
{
	/// <summary>
	/// Extensions related to <see cref="IReferenceable"/>
	/// </summary>
	public static class ReferenceExtensions
	{
		internal static bool TryGetReferenceManager(this JsonSerializerOptions options, [NotNullWhen(true)] out ReferenceManager? manager)
		{
			manager = options.Converters.OfType<ReferenceManager>().FirstOrDefault();
			return manager != null;
		}

		/// <summary>
		/// Adds a reference manager to json serializer options
		/// </summary>
		/// <param name="options">The options to add the reference manager to</param>
		public static void SetupReferenceManager(this JsonSerializerOptions options)
		{
			if(options.TryGetReferenceManager(out ReferenceManager? manager))
			{
				manager.References.Clear();
			}
			else
			{
				options.Converters.Add(new ReferenceManager());
			}
		}
	}
}
