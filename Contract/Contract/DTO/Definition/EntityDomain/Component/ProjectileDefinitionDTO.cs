using Contract.DTO.Abstraction;
using Contract.Enum.EntityDomain;
using Contract.Shared;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Definition.EntityDomain.Component
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/entity-domain/component")]
#endif
    [EntityComponent(EntityType.Projectile, Required = true)]
    public class ProjectileDefinitionDTO : ComponentDefinitionDTO
    {
        public ProjectileDefinitionDTO() { ComponentType = nameof(ProjectileDefinitionDTO); }

        public float Velocity { get; set; }
        public string? OnImpactSpawnEntityDefinitionID { get; set; }
        public float TurnRate { get; set; }
        public float HomingRadius { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public BeamConfigDTO? BeamConfig { get; set; }
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/entity-domain/component")]
#endif
    public class BeamConfigDTO
    {
        public float Length { get; set; }
        public float Width { get; set; }
        public float WarmupSeconds { get; set; }
        public float HitInterval { get; set; }
    }
}