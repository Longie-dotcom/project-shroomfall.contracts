using System;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Definition.Versioning
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/versioning")]
#endif
    public class DefinitionVersionLogDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Key { get; set; } = string.Empty;
        public long Version { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}