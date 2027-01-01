using Contract.DTO.Feature.Game.Command;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Feature.Connection.Command
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/connection/command")]
#endif
    public class CreateCharacterDTO
    {
        // The start room, which decides the player class
        public string RoomDefinitionID { get; set; } = string.Empty;
        public string PlayerName { get; set; } = string.Empty;
        public UpdatePlayerAppearanceDTO Appearance { get; set; } = new UpdatePlayerAppearanceDTO();
    }
}