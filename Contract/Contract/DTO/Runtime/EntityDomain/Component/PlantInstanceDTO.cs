using Contract.DTO.Abstraction;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Runtime.EntityDomain.Component
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/runtime/entity-domain/component")]
#endif
    public class PlantInstanceDTO : ComponentInstanceDTO
    {
        public int GrowSeconds { get; set; }
        public float RemainingSeconds { get; set; } // at the moment it was sent, so the client's clock doesn't matter
    }
}
