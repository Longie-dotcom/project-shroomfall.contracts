using Contract.DTO.Runtime.MetaDomain;
using System.Collections.Generic;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Feature.Game.Response
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/game/response")]
#endif
    public class StorageDTO
    {
        public List<ItemInstanceDTO> Items { get; set; } = new List<ItemInstanceDTO>();
        public int SlotCount { get; set; }
        // Diamonds for the next upgrade; null = fully upgraded
#if NET9_0
        [TsOptional]
#endif
        public int? UpgradePrice { get; set; }
    }
}
