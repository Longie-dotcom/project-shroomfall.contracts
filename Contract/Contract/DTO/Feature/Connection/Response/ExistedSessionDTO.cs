using Contract.DTO.Runtime.EntityDomain.Component;
using System;
using System.Collections.Generic;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Feature.Connection.Response
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/connection/response")]
#endif
    public class ExistedSessionDTO
    {
        public List<ExistedSessionEntryDTO> Sessions { get; set; } = new List<ExistedSessionEntryDTO>();
    }

#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/connection/response")]
#endif
    public class ExistedSessionEntryDTO
    {
        public string PlayerInstanceID { get; set; } = string.Empty;
        public AppearanceInstanceDTO PlayerAppearance { get; set; } = new AppearanceInstanceDTO();
        public string PlayerName { get; set; } = string.Empty;
        // The player class (entity definition id)
        public string PlayerDefinitionID { get; set; } = string.Empty;
        // Null for sessions made before these dates were recorded
#if NET9_0
        [TsOptional]
#endif
        public DateTime? CreatedAt { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public DateTime? LastSavedAt { get; set; }
        // Created but never loaded yet
        public bool IsNew { get; set; }
    }
}