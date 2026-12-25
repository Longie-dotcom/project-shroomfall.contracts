using Contract.Enum.MetaDomain.Effect;
#if NET9_0
using TypeGen.Core.TypeAnnotations;
#endif

namespace Contract.DTO.Feature.Game.Response
{
#if NET9_0
    [ExportTsInterface(OutputDir = "dto/feature/game/response")]
#endif
    public class EntityVitalChangedDTO
    {
        public string EntityInstanceID { get; set; } = string.Empty;
        public AttributeType AttributeType { get; set; }
        public float NewValue { get; set; }
        public VitalChangeReason VitalChangeReason { get; set; }
        public float Amount { get; set; } // how much really changed (no overkill or overheal); 0 for a level-up or respawn refill
#if NET9_0
        [TsOptional]
#endif
        public AttributeType? DamageType { get; set; } // e.g. FireDamage; only set on hits
    }
}