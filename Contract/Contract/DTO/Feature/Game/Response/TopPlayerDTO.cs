using Contract.DTO.Runtime.EntityDomain.Component;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Feature.Game.Response
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/game/response")]
#endif
    public class TopPlayerDTO
    {
        public string PlayerName { get; set; } = string.Empty;
        public string PlayerDefinitionID { get; set; } = string.Empty;
        public AppearanceInstanceDTO PlayerAppearance { get; set; } = new AppearanceInstanceDTO();
        public int CurrentLevel { get; set; }
        public float Experience { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public int? CurrentMoney { get; set; }
    }
}
