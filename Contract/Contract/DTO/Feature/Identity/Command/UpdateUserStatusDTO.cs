#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Feature.Identity.Command
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/identity/command")]
#endif
    public class UpdateUserStatusDTO
    {
        public bool IsActive { get; set; }
        // Shown to the user and sent by email when deactivating
#if NET9_0
        [TsOptional]
#endif
        public string? Reason { get; set; }
    }
}
