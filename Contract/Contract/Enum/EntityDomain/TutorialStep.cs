#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.Enum.EntityDomain
{
#if NET9_0
    [ExportTsEnum(OutputDir = "enum/entity-domain")]
#endif
    public enum TutorialStep
    {
        Story = 0,
        Move = 1,
        BoardBoat = 2,
        MeetOldMan = 3,
        DefeatEnemies = 4,
        VisitVillage = 5,
        Done = 6,
    }
}
