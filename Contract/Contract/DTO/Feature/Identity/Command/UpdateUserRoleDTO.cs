#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif
using Contract.Enum.IdentityDomain;

namespace Contract.DTO.Feature.Identity.Command
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/identity/command")]
#endif
    public class UpdateUserRoleDTO
    {
        public Role Role { get; set; }
    }
}
