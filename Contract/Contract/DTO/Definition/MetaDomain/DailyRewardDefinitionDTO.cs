using Contract.Enum.MetaDomain.Currency;

#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Definition.MetaDomain
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/meta-domain")]
#endif
    public class DailyRewardDefinitionDTO
    {
        // Position in the reward cycle, starting at 1; also the key
        public int Day { get; set; }
        public CurrencyType Currency { get; set; }
        // 0 = no currency that day
        public int Amount { get; set; }

        // Paid on top of the currency; null = no item that day
#if NET9_0
        [TsOptional]
#endif
        public string? ItemDefinitionID { get; set; }
        public int ItemAmount { get; set; }
    }
}
