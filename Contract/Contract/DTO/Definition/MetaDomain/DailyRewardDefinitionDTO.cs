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
        public int Day { get; set; }
        public CurrencyType Currency { get; set; }
        public int Amount { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public string? ItemDefinitionID { get; set; }
        public int ItemAmount { get; set; }
    }
}
