using System.Collections.Generic;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Definition.WorldDomain
{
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
    public class RunDefinitionDetailDTO : RunDefinitionDTO
    {
        public List<RunLevelDTO> Levels { get; set; } = new List<RunLevelDTO>();
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/world-domain")]
#endif
    public class RunLevelDTO
    {
        public string RunDefinitionID { get; set; } = string.Empty;
        public int LevelNumber { get; set; }
        public string RoomDefinitionID { get; set; } = string.Empty;
    }
}
