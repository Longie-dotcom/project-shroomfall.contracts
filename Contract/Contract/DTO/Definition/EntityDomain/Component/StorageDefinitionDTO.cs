using Contract.DTO.Abstraction;
using Contract.Enum.EntityDomain;
using Contract.Shared;
using System.Collections.Generic;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Definition.EntityDomain.Component
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/entity-domain/component")]
#endif
    [EntityComponent(EntityType.Player)]
    public class StorageDefinitionDTO : ComponentDefinitionDTO
    {
        public StorageDefinitionDTO() { ComponentType = nameof(StorageDefinitionDTO); }

        public int BaseSlots { get; set; }
        public int SlotsPerLevel { get; set; }
        public List<int> UpgradePrices { get; set; } = new List<int>(); // diamonds for level 1, 2, ...; the list length is the top level
    }
}
