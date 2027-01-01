using Contract.DTO.Definition.MetaDomain;
using System.Collections.Generic;

#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Feature.Game.Response
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/game/response")]
#endif
    public class DailyRewardStatusDTO
    {
        public List<DailyRewardDefinitionDTO> Rewards { get; set; } = new List<DailyRewardDefinitionDTO>();
        // The day the next claim pays (0 = no rewards are set up)
        public int NextDay { get; set; }
        // One claim per account and UTC day
        public bool ClaimedToday { get; set; }
    }
}
