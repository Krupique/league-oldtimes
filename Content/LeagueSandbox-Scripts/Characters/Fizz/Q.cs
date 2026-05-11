using GameServerCore.Enums;
using GameServerCore.Scripting.CSharp;
using LeagueSandbox.GameServer.API;
using LeagueSandbox.GameServer.GameObjects.AttackableUnits;
using LeagueSandbox.GameServer.GameObjects.AttackableUnits.AI;
using LeagueSandbox.GameServer.GameObjects.SpellNS;
using LeagueSandbox.GameServer.Scripting.CSharp;
using System.Numerics;
using static LeagueSandbox.GameServer.API.ApiFunctionManager;

namespace Spells
{
    public class FizzPiercingStrike : ISpellScript
    {
        private ObjAIBase _owner;
        private Spell _spell;
        private AttackableUnit _target;

        private const float DASH_SPEED = 1400f;
        private const string DASH_ANIMATION = "Spell1";

        public SpellScriptMetadata ScriptMetadata => new SpellScriptMetadata()
        {
            IsDamagingSpell = true,
            CastingBreaksStealth = true,
            TriggersSpellCasts = true
        };

        public void OnActivate(ObjAIBase owner, Spell spell)
        {
        }

        public void OnSpellPostCast(Spell spell)
        {
            _owner = spell.CastInfo.Owner;
            _spell = spell;
            _target = spell.CastInfo.Targets[0].Unit;

            if (_target == null)
                return;

            // DASH até o target
            ForceMovement(
                _owner,
                DASH_ANIMATION,
                _target.Position,
                DASH_SPEED,
                0,
                0,
                0,
                false
            );

            // aplica dano com pequeno delay (simula chegada)
            ApplyDamage();
        }

        private void ApplyDamage()
        {
            if (_target == null || _target.IsDead)
                return;

            float baseDamage = 10f + (_spell.CastInfo.SpellLevel * 20f);
            float apScaling = _owner.Stats.AbilityPower.Total * 0.55f;

            float damage = baseDamage + apScaling;

            _target.TakeDamage(
                _owner,
                damage,
                DamageType.DAMAGE_TYPE_MAGICAL,
                DamageSource.DAMAGE_SOURCE_SPELL,
                false
            );

            // aplica auto attack (on-hit effects)
            _owner.AutoAttackHit(_target);
        }
    }
}