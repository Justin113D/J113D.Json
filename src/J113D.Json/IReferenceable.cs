namespace J113D.Json
{
	/// <summary>
	/// Provides a name by which an object can be referenced in json
	/// </summary>
	public interface IReferenceable
	{

		/// <summary>
		/// Name by which the object can be referenced
		/// </summary>
		public string ReferenceName { get; set; }
	}
}
