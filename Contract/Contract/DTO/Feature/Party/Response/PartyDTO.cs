using Contract.Enum.WorldDomain;
using System.Collections.Generic;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Feature.Party.Response
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/party/response")]
#endif
    public class PartyDTO
    {
        public string Code { get; set; } = string.Empty;
        public string OwnerUserID { get; set; } = string.Empty;
        public string RunDefinitionID { get; set; } = string.Empty;
        public int StartLevel { get; set; }
        public int CurrentLevel { get; set; }
        public int FinalLevel { get; set; }
        public PartyState State { get; set; }
        public int BossesRemaining { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public float? ExitCountdown { get; set; }
        public List<PartyMemberDTO> Members { get; set; } = new List<PartyMemberDTO>();
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/party/response")]
#endif
    public class PartyMemberDTO
    {
        public string UserID { get; set; } = string.Empty;
        public string PlayerName { get; set; } = string.Empty;
        public string PlayerInstanceID { get; set; } = string.Empty;
        public string EntityDefinitionID { get; set; } = string.Empty;
        public int Level { get; set; }
        public bool IsOnline { get; set; }
        public bool IsDowned { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public float? ReviveRemaining { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public float? ExitRemaining { get; set; }
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/party/response")]
#endif
    public class PartyRemovedDTO
    {
        public string Code { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/party/response")]
#endif
    public class ExperienceChangedDTO
    {
        public string EntityInstanceID { get; set; } = string.Empty;
        public float Experience { get; set; }
        public int Level { get; set; }
        public bool LeveledUp { get; set; }
    }
}
