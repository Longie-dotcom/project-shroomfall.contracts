#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.Enum.MetaDomain.Item
{
#if NET9_0
    [ExportTsEnum(OutputDir = "enum/meta-domain/item")]
#endif
    // Which recipe screen an item belongs to; only Crafting works outside the player's own personal room
    public enum CraftType
    {
        Crafting,
        Upgrading,
        Cooking
    }
}
