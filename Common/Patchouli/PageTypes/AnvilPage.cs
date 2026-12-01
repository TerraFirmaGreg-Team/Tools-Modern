using System.Text.Json.Serialization;

namespace Common.Patchouli
{
	public class AnvilPage : PatchouliPage, ITitledEntry
	{
		public override string Type => "tfg:anvil_recipe";

		[JsonPropertyName("recipe")]
		public required string Recipe { get; set; }

		[JsonPropertyName("title")]
		public string? Title { get; set; }

		[JsonPropertyName("text")]
		public string? Text { get; set; }
	}
}
