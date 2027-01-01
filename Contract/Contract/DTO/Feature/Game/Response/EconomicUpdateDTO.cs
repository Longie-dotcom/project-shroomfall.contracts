#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Feature.Game.Response
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/game/response")]
#endif
    public class EconomicUpdateDTO
    {
        public int CurrentMoney { get; set; }
        public int CurrentDiamond { get; set; }
    }
}
