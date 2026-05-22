using GameServerCore.Enums;
using GameServerCore.Scripting.CSharp;
using LeagueSandbox.GameServer.API;
using LeagueSandbox.GameServer.GameObjects.AttackableUnits;
using LeagueSandbox.GameServer.GameObjects.AttackableUnits.AI;
using LeagueSandbox.GameServer.GameObjects.SpellNS;
using LeagueSandbox.GameServer.GameObjects.SpellNS.Missile;
using LeagueSandbox.GameServer.GameObjects.SpellNS.Sector;
using LeagueSandbox.GameServer.GameObjects.StatsNS;
using LeagueSandbox.GameServer.Logging;
using LeagueSandbox.GameServer.Scripting.CSharp;
using log4net;
using System.Numerics;
using static LeagueSandbox.GameServer.API.ApiFunctionManager;


namespace Spells
{
    public class VeigarBalefulStrike : ISpellScript
    {
        private static ILog _logger = LoggerProvider.GetLogger();
        public StatsModifier StatsModifier { get; private set; } = new StatsModifier();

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
            var owner = spell.CastInfo.Owner;
            var ap = owner.Stats.AbilityPower.Total; //* spell.SpellData.MagicDamageCoefficient;
            var damage = 10 + spell.CastInfo.SpellLevel * 20 + ap;

            _logger.Info("######## VEIGAR Q ########");
            _logger.Info("Damage: " + damage);
            _logger.Info("AP: " + ap);
            _logger.Info("Spell Level: " + spell.CastInfo.SpellLevel);
            _logger.Info("Owner.AbilityPower: " + owner.Stats.AbilityPower.Total);
            _logger.Info("SpellData.MagicDamageCoefficient: " + spell.SpellData.MagicDamageCoefficient);



            target.TakeDamage(owner, damage, DamageType.DAMAGE_TYPE_MAGICAL, DamageSource.DAMAGE_SOURCE_SPELL, false);

            AddParticleTarget(owner, target, "Veigar_Base_Q_Tar", target);

            _logger.Info("Target: " + target.IsDead);
            _logger.Info("CharData: " + target.CharData.UnitTags);
            _logger.Info("CharData: " + target.CharData.IsUseable);
            _logger.Info("Stats: " + target.Stats.IsInvulnerable);

            if (target.IsDead)
            {
                StatsModifier.AbilityPower.FlatBonus = 2;
                owner.AddStatModifier(StatsModifier);
            }
            else
            {
                AddBuff("Silence", 5f, 1, spell, target, owner);
                //AddBuff("Silence", 5f, 1, spell, owner, owner);
                //AddBuff("Stun", 5f, 1, spell, owner, owner);
                //AddBuff("Fear", 5f, 1, spell, owner, owner);
                AddBuff("Invulnerable", 5f, 1, spell, owner, owner);
            }
        }

        //public void OnSpellPostCast(Spell spell)
        //{
        //    var owner = spell.CastInfo.Owner;
        //    var target = spell.CastInfo.Targets[0].Unit;

        //    if (target != null)
        //    {
        //        AddParticleTarget(owner, target, "Veigar_Base_Q_Cas.troy", target);
        //    }
        //    else
        //    {
        //        var castPos = new Vector2(spell.CastInfo.TargetPosition.X, spell.CastInfo.TargetPosition.Z);
        //        FaceDirection(castPos, owner, true);
        //        var endPoint = GetPointFromUnit(owner, 900f);
        //        AddParticle(owner, owner, "Veigar_Base_Q_Cas.troy", endPoint, bone: "C_BUFFBONE_GLB_CENTER_LOC", lifetime: 1.0f);
        //    }   
        //}

    }
}