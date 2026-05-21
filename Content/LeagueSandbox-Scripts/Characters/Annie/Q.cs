using GameServerCore.Enums;
using GameServerCore.Scripting.CSharp;
using LeagueSandbox.GameServer.API;
using LeagueSandbox.GameServer.GameObjects.AttackableUnits;
using LeagueSandbox.GameServer.GameObjects.AttackableUnits.AI;
using LeagueSandbox.GameServer.GameObjects.SpellNS;
using LeagueSandbox.GameServer.GameObjects.SpellNS.Missile;
using LeagueSandbox.GameServer.GameObjects.SpellNS.Sector;
using LeagueSandbox.GameServer.Logging;
using LeagueSandbox.GameServer.Scripting.CSharp;
using log4net;
using static LeagueSandbox.GameServer.API.ApiFunctionManager;

namespace Spells
{
    public class Disintegrate : ISpellScript
    {
        private static ILog _logger = LoggerProvider.GetLogger();

        public SpellScriptMetadata ScriptMetadata => new SpellScriptMetadata()
        {
            TriggersSpellCasts = true,
            IsDamagingSpell = true,
            MissileParameters = new MissileParameters
            {
                Type = MissileType.Target
            }
        };

        public void OnActivate(ObjAIBase owner, Spell spell)
        {
            ApiEventManager.OnSpellHit.AddListener(this, spell, TargetExecute, false);
        }

        public void TargetExecute(Spell spell, AttackableUnit target, SpellMissile missile, SpellSector sector)
        {
            var owner = spell.CastInfo.Owner as Champion;
            var ownerSkinID = owner.SkinID;
            var ap = owner.Stats.AbilityPower.Total * spell.SpellData.MagicDamageCoefficient;
            var damage = 45 + spell.CastInfo.SpellLevel * 35 + ap;

            _logger.Info("######## ANNIE Q ########");
            _logger.Info("Target: " + target.IsDead);
            _logger.Info("Damage: " + damage);
            _logger.Info("AP: " + ap);
            _logger.Info("Spell Level: " + spell.CastInfo.SpellLevel);
            _logger.Info("Spell Level 2: " + spell.CastInfo.Spe);
            _logger.Info("Owner.AbilityPower: " + owner.Stats.AbilityPower.Total);
            _logger.Info("SpellData.MagicDamageCoefficient: " + spell.SpellData.MagicDamageCoefficient);

            target.TakeDamage(owner, damage, DamageType.DAMAGE_TYPE_MAGICAL, DamageSource.DAMAGE_SOURCE_SPELL, false);

            if (ownerSkinID == 5)
            {
                AddParticleTarget(owner, target, "DisintegrateHit_tar_frost", target);
            }
            else
            {
                AddParticleTarget(owner, target, "DisintegrateHit_tar", target);
            }
        }
    }
}
