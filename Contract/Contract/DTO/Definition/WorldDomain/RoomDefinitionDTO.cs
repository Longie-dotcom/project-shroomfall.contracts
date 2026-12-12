using Contract.DTO.Definition.LocalizationDomain;
using Contract.Enum.WorldDomain;
using System;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Definition.WorldDomain
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/world-domain")]
#endif
    public class RoomDefinitionDTO
    {
        public string Id { get; set; } = string.Empty;
        public RoomType Type { get; set; }
        public RoomPresentationDefinitionDTO Presentation { get; set; } = new RoomPresentationDefinitionDTO();
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/world-domain")]
#endif
    public class RoomPresentationDefinitionDTO
    {
        public LocalizedTextDTO LocalizedText { get; set; } = new LocalizedTextDTO();
        public string? IconID { get; set; } = string.Empty;
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/world-domain")]
#endif
    public class EntitySpawnRuleDTO
    {
        public Guid ID { get; set; }
        public SpawnRuleType Type { get; set; }
        public int MinX { get; set; }
        public int MinY { get; set; }
        public int MaxX { get; set; }
        public int MaxY { get; set; }
        public int MinCount { get; set; }
        public int MaxCount { get; set; }
        public string RoomDefinitionID { get; set; } = string.Empty;
        public string EntityDefinitionID { get; set; } = string.Empty;
        public string? FromRoomDefinitionID { get; set; } // Player rules only: the room the player arrives from; null = the room's default spawn
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/world-domain")]
#endif
    public class CellDTO
    {
        public string RoomDefinitionID { get; set; } = string.Empty;
        public CellType Type { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/world-domain")]
#endif
    public class RunDefinitionDTO
    {
        public string Id { get; set; } = string.Empty;
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/world-domain")]
#endif
    public class RunLevelDTO
    {
        public string RunDefinitionID { get; set; } = string.Empty;
        public int LevelNumber { get; set; } // 1..N without gaps; N is the run's final level
        public string RoomDefinitionID { get; set; } = string.Empty; // several rooms on one level: one is picked at random
    }
}
