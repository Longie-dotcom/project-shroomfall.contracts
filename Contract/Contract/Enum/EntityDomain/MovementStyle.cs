#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.Enum.EntityDomain
{
#if NET9_0
    [ExportTsEnum(OutputDir = "enum/entity-domain")]
#endif
    public enum MovementStyle
    {
        Direct,       // walks up to the preferred distance and stays there
        KeepDistance, // also backs off when the target comes too close
        Orbit         // circles the target at the preferred distance
    }
}
