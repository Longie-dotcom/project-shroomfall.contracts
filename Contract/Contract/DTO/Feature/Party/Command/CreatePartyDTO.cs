#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Feature.Party.Command
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/party/command")]
#endif
    public class CreatePartyDTO
    {
        public string RunDefinitionID { get; set; } = string.Empty;
        public int StartLevel { get; set; } // at most the owner's level; fixed once created
    }
}
