using Contract.Enum.MetaDomain.Effect;
using System;

namespace Contract
{
    public static class DamageFormula
    {
        public static float Raw(
            float power,
            EffectType effectType,
            float effectValue,
            float qualityMultiplier)
        {
            float value = effectType switch
            {
                EffectType.Flat => power + effectValue,
                EffectType.Percentage => power * (1 + effectValue),
                _ => power
            };

            // Item quality scales the whole hit/heal, not just the effect's bonus part
            return value * qualityMultiplier;
        }

        // Penetration can only bring resistance down to 0; resistance already below 0 (weakness) adds damage
        public static float EffectiveResistance(
            float resistance,
            float penetration)
        {
            return Math.Max(Math.Min(resistance, 0f), resistance - penetration);
        }

        public static float Mitigation(
            float effectiveResistance)
        {
            return Math.Clamp(1f - effectiveResistance, 0f, 2f);
        }

        public static AttributeType PowerOf(AttributeType damageType) => damageType switch
        {
            AttributeType.PhysicalDamage => AttributeType.PhysicalPower,
            AttributeType.FireDamage => AttributeType.FirePower,
            AttributeType.IceDamage => AttributeType.IcePower,
            AttributeType.EarthDamage => AttributeType.EarthPower,
            AttributeType.DarkDamage => AttributeType.DarkPower,
            AttributeType.LightDamage => AttributeType.LightPower,
            _ => AttributeType.PhysicalPower
        };

        public static AttributeType ResistanceOf(AttributeType damageType) => damageType switch
        {
            AttributeType.PhysicalDamage => AttributeType.PhysicalResistance,
            AttributeType.FireDamage => AttributeType.FireResistance,
            AttributeType.IceDamage => AttributeType.IceResistance,
            AttributeType.EarthDamage => AttributeType.EarthResistance,
            AttributeType.DarkDamage => AttributeType.DarkResistance,
            AttributeType.LightDamage => AttributeType.LightResistance,
            _ => AttributeType.PhysicalResistance
        };

        public static AttributeType PenetrationOf(AttributeType damageType) => damageType switch
        {
            AttributeType.PhysicalDamage => AttributeType.PhysicalPenetration,
            AttributeType.FireDamage => AttributeType.FirePenetration,
            AttributeType.IceDamage => AttributeType.IcePenetration,
            AttributeType.EarthDamage => AttributeType.EarthPenetration,
            AttributeType.DarkDamage => AttributeType.DarkPenetration,
            AttributeType.LightDamage => AttributeType.LightPenetration,
            _ => AttributeType.PhysicalPenetration
        };
    }
}
