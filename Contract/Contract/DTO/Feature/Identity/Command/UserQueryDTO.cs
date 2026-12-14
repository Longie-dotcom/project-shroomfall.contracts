#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif
using Contract.Enum.IdentityDomain;

namespace Contract.DTO.Feature.Identity.Command
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/identity/command")]
#endif
    public class UserQueryDTO
    {
#if NET9_0
        [TsOptional]
#endif
        public string? SearchTerm { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public Role? Role { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
