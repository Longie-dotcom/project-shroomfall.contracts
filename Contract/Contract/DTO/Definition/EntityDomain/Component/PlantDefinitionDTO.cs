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
    // Optional: a world object with it grows over time, can only be placed on soil and gives a harvest when ripe
    [EntityComponent(EntityType.WorldObject)]
    public class PlantDefinitionDTO : ComponentDefinitionDTO
    {
        public PlantDefinitionDTO() { ComponentType = nameof(PlantDefinitionDTO); }

        public int GrowSeconds { get; set; }
        public string HarvestItemDefinitionID { get; set; } = string.Empty;
        public int HarvestAmount { get; set; }
    }
}
