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
        PickUpDrop = 5,
        ToggleInventory = 6,
        InspectDrop = 7,
        UseEnergyPotion = 8,
        BackHome = 9,
        VisitVillage = 10,
        OpenMap = 11,
        VisitGrocery = 12,
        SellItem = 13,
        BuyItem = 14,
        OpenMapAgain = 15,
        VisitTravelBoard = 16,
        Done = 17,
    }
}
