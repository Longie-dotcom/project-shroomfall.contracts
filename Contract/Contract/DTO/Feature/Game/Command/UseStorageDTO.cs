using Contract.Enum.MetaDomain.Item;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Feature.Game.Command
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/game/command")]
#endif
    public class UseStorageDTO
    {
        public StorageAction Action { get; set; }
        // Only for Deposit and Withdraw
#if NET9_0
        [TsOptional]
#endif
        public string? ItemInstanceID { get; set; }
    }
}
