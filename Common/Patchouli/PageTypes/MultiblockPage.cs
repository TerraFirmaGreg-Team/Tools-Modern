using System.Text.Json.Serialization;

namespace Common.Patchouli
{
    /// <summary>
    /// A .NET Representation of a Patchouli Page for displaying Multiblocks
    /// <para></para>
    /// See also <see cref="Multiblock"/>
    /// <br></br>
    /// <a href="https://vazkiimods.github.io/Patchouli/docs/patchouli-basics/page-types/#multiblock-pages-patchoulimultiblock">Patchouli Docs</a>
    /// </summary>
    public class MultiblockPage : PatchouliPage, ITitledEntry
	{
        public override string Type => "patchouli:multiblock";

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Required unless <see cref="MultiblockID"/> is non-null
        /// </summary>
        [JsonPropertyName("multiblock")]
        public Multiblock? Multiblock { get; set; }

        [JsonPropertyName("multiblock_id")]
        public string? MultiblockID { get; set; }

        [JsonPropertyName("enable_visualize")]
        public bool EnableVisualize { get; set; } = true;

        [JsonPropertyName("text")]
        public string? Text { get; set; }

        [JsonIgnore]
        public string? Title => Name;
    }
}
