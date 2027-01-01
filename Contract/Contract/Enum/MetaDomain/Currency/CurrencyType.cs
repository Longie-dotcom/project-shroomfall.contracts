#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.Enum.MetaDomain.Currency
{
#if NET9_0
    [ExportTsEnum(OutputDir = "enum/meta-domain/currency")]
#endif
    public enum CurrencyType
    {
        Coin,
        Diamond // only from real-money bundles and daily rewards
    }
}
