using Contract.Common;
using Contract.DTO.Abstraction;
using Contract.Enum.EntityDomain;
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
        // Homing: degrees per second it can turn toward its target; 0 = flies straight
        public float TurnRate { get; set; }
        public float HomingRadius { get; set; }
        // Set = a laser instead of a flying projectile; it lasts for the entity's lifetime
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
        // Thin warning line without damage, part of the lifetime
        public float WarmupSeconds { get; set; }
        // Seconds between hits on the same target
        public float HitInterval { get; set; }
    }
}