using Contract.DTO.Definition.LocalizationDomain;
using Contract.Enum.EntityDomain;
using Contract.Enum.MetaDomain.Item;
using System.Collections.Generic;

#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Definition.MetaDomain
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/meta-domain")]
#endif
    public class ItemDefinitionDTO
    {
        public string Id { get; set; } = string.Empty;
        public ItemType Type { get; set; }
        public ItemCategory Category { get; set; }
        public CraftType CraftType { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public int? MaxStack { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public int? MaxDurability { get; set; }
        // Seconds before the same item can be used again (reduced by CooldownReduction); null = no cooldown
#if NET9_0
        [TsOptional]
#endif
        public float? Cooldown { get; set; }
        // Energy spent per use; null = free
#if NET9_0
        [TsOptional]
#endif
        public float? EnergyConsume { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public EntityAction? TriggeredAction { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public ItemPresentationDefinitionDTO Presentation { get; set; } = new ItemPresentationDefinitionDTO();

#if NET9_0
        [TsOptional]
#endif
        public ConsumableConfigDTO? ConsumableConfig { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public EquippableConfigDTO? EquippableConfig { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public PlaceableConfigDTO? PlaceableConfig { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public RangedConfigDTO? RangedConfig { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public MeleeConfigDTO? MeleeConfig { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public TradingConfigDTO? TradingConfig { get; set; }

        public CostConfigDTO CostConfig { get; set; } = new CostConfigDTO();

        public List<RequiredMaterialDTO> RequiredMaterials { get; set; } = new List<RequiredMaterialDTO>();
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/meta-domain")]
#endif
    public class ItemPresentationDefinitionDTO
    {
        public LocalizedTextDTO LocalizedText { get; set; } = new LocalizedTextDTO();
#if NET9_0
        [TsOptional]
#endif
        public string? IconID { get; set; } = string.Empty;
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/meta-domain")]
#endif
    public class ConsumableConfigDTO
    {
        public List<string> EffectDefinitionIDs { get; set; } = new List<string>();
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/meta-domain")]
#endif
    public class EquippableConfigDTO
    {
        public EquipmentSlot Slot { get; set; }
        public List<string> EffectDefinitionIDs { get; set; } = new List<string>();
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/meta-domain")]
#endif
    public class PlaceableConfigDTO
    {
        public string EntityDefinitionID { get; set; } = string.Empty;
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/meta-domain")]
#endif
    public class RangedConfigDTO
    {
        public string EntityDefinitionID { get; set; } = string.Empty;
        // Projectiles per volley; null = 1
#if NET9_0
        [TsOptional]
#endif
        public int? ProjectileCount { get; set; }
        // Total arc of a volley in degrees; 360 = ring
#if NET9_0
        [TsOptional]
#endif
        public float? SpreadAngle { get; set; }
        // Volleys per use; null = 1
#if NET9_0
        [TsOptional]
#endif
        public int? BurstCount { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public float? BurstInterval { get; set; }
        // Degrees added per volley (spirals)
#if NET9_0
        [TsOptional]
#endif
        public float? BurstRotation { get; set; }
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/meta-domain")]
#endif
    public class MeleeConfigDTO
    {
        public string EntityDefinitionID { get; set; } = string.Empty;
        // How far the user jumps toward the target before striking; null = strikes on the spot
#if NET9_0
        [TsOptional]
#endif
        public float? LeapDistance { get; set; }
        // Applied to the attacker when a strike hits someone (e.g. rage)
        public List<string> OnHitEffectDefinitionIDs { get; set; } = new List<string>();
        // How often those effects add up; null = 1
#if NET9_0
        [TsOptional]
#endif
        public int? OnHitMaxStacks { get; set; }
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/meta-domain")]
#endif
    public class TradingConfigDTO
    {
        // What one unit costs and pays; 0 = that currency isn't used. No buy price = the shop doesn't sell it
        public int BuyMoney { get; set; }
        public int BuyDiamond { get; set; }
        public int SellMoney { get; set; }
        public int SellDiamond { get; set; }
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/meta-domain")]
#endif
    public class CostConfigDTO
    {
        public ItemConsumptionMethod Method { get; set; }
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/meta-domain")]
#endif
    public class RequiredMaterialDTO
    {
        public string ItemDefinitionID { get; set; } = string.Empty;
        public string MaterialItemDefinitionID { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}