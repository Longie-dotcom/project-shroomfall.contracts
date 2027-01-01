#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Definition.Versioning
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/definition/versioning")]
#endif
    public class DefinitionChangeDTO
    {
        public string Category { get; set; } = string.Empty;
        public string RootID { get; set; } = string.Empty;
    }
}
