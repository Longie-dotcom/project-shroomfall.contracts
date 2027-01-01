using Contract.Enum.MetaDomain.Quest;
using System;
using System.Collections.Generic;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Runtime.MetaDomain
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/runtime/meta-domain")]
#endif
    public class QuestInstanceDTO
    {
#if NET9_0
        [TsOptional]
#endif
        public string? Id { get; set; } = string.Empty;
        public QuestType Type { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiredAt { get; set; }
        public QuestRewardConfig QuestRewardConfig { get; set; } = new QuestRewardConfig();
#if NET9_0
        [TsOptional]
#endif
        public IdentificationQuestConfig? IdentificationConfig { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public DeliveryQuestConfig? DeliveryConfig { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public ExpeditionQuestConfig? ExpeditionConfig { get; set; }
    }

    #region Identification Config
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/runtime/meta-domain")]
#endif
    public class IdentificationQuestConfig
    {
        public LocaleQuestDTO Description { get; set; } = new LocaleQuestDTO();
        public string TargetMushroomDefinitionId { get; set; } = string.Empty;
        public int RequiredDefeatCount { get; set; }
    }
    #endregion

    #region Delivery Config
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/runtime/meta-domain")]
#endif
    public class DeliveryQuestConfig
    {
        public LocaleQuestDTO Description { get; set; } = new LocaleQuestDTO();
        public List<DeliveryItemConfigDTO> Items { get; set; } = new List<DeliveryItemConfigDTO>();
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/runtime/meta-domain")]
#endif
    public class DeliveryItemConfigDTO
    {
        public string ItemDefinitionId { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
    #endregion

    #region Expedition Config
    // Clear RequiredLevelCount levels between MinLevel and MaxLevel within one run
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/runtime/meta-domain")]
#endif
    public class ExpeditionQuestConfig
    {
        public LocaleQuestDTO Description { get; set; } = new LocaleQuestDTO();
        public int MinLevel { get; set; }
        public int MaxLevel { get; set; }
        public int RequiredLevelCount { get; set; }
        public bool NobodyDowned { get; set; } // a level where any teammate went down restarts the count
    }
    #endregion

    #region Reward Config
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/runtime/meta-domain")]
#endif
    public class QuestRewardConfig
    {
        public int CurrencyAmount { get; set; }
        public List<GachaRewardEntryDTO> Entries { get; set; } = new List<GachaRewardEntryDTO>();
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/runtime/meta-domain")]
#endif
    public class GachaRewardEntryDTO
    {
        public string Id { get; set; } = string.Empty;
        public string ItemDefinitionId { get; set; } = string.Empty;
        public int Amount { get; set; } = 1;
        public float Weight { get; set; }
    }
    #endregion

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/runtime/meta-domain")]
#endif
    public class LocaleQuestDTO
    {
        public List<LocaleEntryDTO> Entries { get; set; } = new List<LocaleEntryDTO>();
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/runtime/meta-domain")]
#endif
    public class LocaleEntryDTO
    {
        public string Key { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;
    }
}