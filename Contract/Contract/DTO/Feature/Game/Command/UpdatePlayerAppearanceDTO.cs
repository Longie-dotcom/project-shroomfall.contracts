using Contract.Common;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Feature.Game.Command
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/game/command")]
#endif
    public class UpdatePlayerAppearanceDTO
    {
        // The body comes from the player definition and cannot be changed here
        public HSV SkinColor { get; set; } = new HSV();

        // Optional layers drawn over the skin; empty means none
        public string HairID { get; set; } = string.Empty;
        public string ShirtID { get; set; } = string.Empty;
        public string PantID { get; set; } = string.Empty;
        public string ShoeID { get; set; } = string.Empty;
        public string AccessoryID { get; set; } = string.Empty;
    }
}