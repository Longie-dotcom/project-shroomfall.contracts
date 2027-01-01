using Contract.Common;
using Contract.DTO.Abstraction;
using Contract.DTO.Definition.EntityDomain.Component;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Runtime.EntityDomain.Component
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/runtime/entity-domain/component")]
#endif
    public class ProjectileInstanceDTO : ComponentInstanceDTO
    {
        public float Velocity { get; set; }
        public Vector2 Direction { get; set; } = new Vector2();
        public float TurnRate { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public BeamConfigDTO? BeamConfig { get; set; }
        // How far the laser gets before a wall stops it
        public float BeamReach { get; set; }
    }
}