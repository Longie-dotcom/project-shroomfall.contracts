#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.Enum.WorldDomain
{
#if NET9_0
    [ExportTsEnum(OutputDir = "enum/world-domain")]
#endif
    public enum PartyState
    {
        Pending, // listed on the travel board, open to join by code
        Running  // inside a run; closed to new members, old members may rejoin
    }
}
