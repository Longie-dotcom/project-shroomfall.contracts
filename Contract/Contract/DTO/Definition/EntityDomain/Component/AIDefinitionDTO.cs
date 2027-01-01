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
    [EntityComponent(EntityType.Creature, Required = true)]
    public class AIDefinitionDTO : ComponentDefinitionDTO
    {
        public AIDefinitionDTO() { ComponentType = nameof(AIDefinitionDTO); }

        public float LeashDistance { get; set; }
        public float AggroRadius { get; set; }
        public float ThinkInterval { get; set; }
        public bool IsAIControlled { get; set; }
        public List<AIAttackDTO> Attacks { get; set; } = new List<AIAttackDTO>();
        public float AttackRecoverySeconds { get; set; }
        public MovementStyle MovementStyle { get; set; }
        public float PreferredDistance { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public ChargeConfigDTO? ChargeConfig { get; set; }
        public bool IsBoss { get; set; }
        public float ExperienceReward { get; set; }
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/entity-domain/component")]
#endif
    public class AIAttackDTO
    {
        public string ItemDefinitionID { get; set; } = string.Empty;
        public float Range { get; set; }
        public float WindupSeconds { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public float? BelowHealthPercent { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public MinionConfigDTO? MinionConfig { get; set; }
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/entity-domain/component")]
#endif
    public class MinionConfigDTO
    {
        public string EntityDefinitionID { get; set; } = string.Empty;
        public int Count { get; set; }
        public float Cooldown { get; set; }
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/entity-domain/component")]
#endif
    public class ChargeConfigDTO
    {
        public float TriggerRange { get; set; }
        public float WindupSeconds { get; set; }
        public float SpeedMultiplier { get; set; }
        public float DurationSeconds { get; set; }
        public float Cooldown { get; set; }
        public string HitItemDefinitionID { get; set; } = string.Empty;
    }
}