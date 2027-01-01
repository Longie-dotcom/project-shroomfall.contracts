using System.Collections.Generic;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Messaging
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/messaging")]
#endif
    public class DefinitionDeltaDTO
    {
        public long BaseVersion { get; set; }
        public long Version { get; set; }

        // The changed definitions, each with all its children (components, cells, spawn rules, materials)
        public DefinitionCacheDTO Changes { get; set; } = new DefinitionCacheDTO();

        // Definitions touched since BaseVersion: drop their old copy, then add what Changes holds (absent = removed)
        public List<string> EntityIDs { get; set; } = new List<string>();
        public List<string> ItemIDs { get; set; } = new List<string>();
        public List<string> EffectIDs { get; set; } = new List<string>();
        public List<string> RoomIDs { get; set; } = new List<string>();

        // When set, Changes holds that whole category: replace it instead of merging
        public bool FullEntities { get; set; }
        public bool FullItems { get; set; }
        public bool FullEffects { get; set; }
        public bool FullRooms { get; set; }
        public bool FullLocales { get; set; }
        public bool FullDailyRewards { get; set; } // always resent whole, like runs
        public bool FullRuns { get; set; } // runs always resend whole: they are small
    }
}
