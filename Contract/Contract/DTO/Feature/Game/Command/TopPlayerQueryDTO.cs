using Contract.Enum.EntityDomain;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Feature.Game.Command
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/game/command")]
#endif
    public class TopPlayerQueryDTO
    {
#if NET9_0
        [TsOptional]
#endif
        public string? PlayerDefinitionID { get; set; } // empty = any class
        public TopPlayerType Type { get; set; }
        public int Count { get; set; } = 1;
    }
}
