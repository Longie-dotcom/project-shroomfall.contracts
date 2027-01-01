using Contract.DTO.Abstraction;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Runtime.EntityDomain.Component
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/runtime/entity-domain/component")]
#endif
    public class EconomicInstanceDTO : ComponentInstanceDTO
    {
        public int CurrentMoney { get; set; }
        public int CurrentDiamond { get; set; }
    }
}