#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif
using Contract.Enum.IdentityDomain;
using System;

namespace Contract.DTO.Feature.Identity.Response
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/identity/response")]
#endif
    public class UserSummaryDTO
    {
        public string ID { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
#if NET9_0
        [TsOptional]
#endif
        public string? Email { get; set; }
        public Role Role { get; set; }
        public bool IsActive { get; set; }
#if NET9_0
        [TsOptional]
#endif
        public string? DeactivationReason { get; set; }
        public bool HasPassword { get; set; }
        public bool HasGoogle { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastLogin { get; set; }
    }
}
