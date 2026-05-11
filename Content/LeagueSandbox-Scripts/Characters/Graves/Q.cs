using GameServerCore.Enums;
using GameServerCore.Scripting.CSharp;
using LeagueSandbox.GameServer.API;
using LeagueSandbox.GameServer.GameObjects.AttackableUnits;
using LeagueSandbox.GameServer.GameObjects.AttackableUnits.AI;
using LeagueSandbox.GameServer.GameObjects.SpellNS;
using LeagueSandbox.GameServer.GameObjects.SpellNS.Missile;
using LeagueSandbox.GameServer.GameObjects.SpellNS.Sector;
using LeagueSandbox.GameServer.Scripting.CSharp;
using System;
using System.Numerics;
using static LeagueSandbox.GameServer.API.ApiFunctionManager;

/* Não funciona ainda

namespace Spells
{
    public class GravesClusterShot : ISpellScript
    {
        public SpellScriptMetadata ScriptMetadata { get; private set; } = new SpellScriptMetadata()
        {
            TriggersSpellCasts = true,
            IsDamagingSpell = true
        };

        public void OnActivate(ObjAIBase owner, Spell spell) { }

        public void OnSpellPostCast(Spell spell)
        {
            var owner = spell.CastInfo.Owner;
            var targetPos = new Vector2(spell.CastInfo.TargetPosition.X, spell.CastInfo.TargetPosition.Z);

            // Direção e distância baseadas no JSON (900 de distância de cone)
            Vector2 direction = Vector2.Normalize(targetPos - owner.Position);
            float range = 900.0f;
            float angle = 0.267f; // Correspondente aos 15.32 graus do JSON

            // Cálculo das 3 direções
            Vector2 leftDir = RotateVector(direction, angle);
            Vector2 rightDir = RotateVector(direction, -angle);

            // Destinos
            Vector2 centerDest = owner.Position + (direction * range);
            Vector2 leftDest = owner.Position + (leftDir * range);
            Vector2 rightDest = owner.Position + (rightDir * range);

            // --- DESCOBERTA AUTOMÁTICA DO SLOT ---
            // Em vez de fixar 0 ou 1, vamos procurar qual slot extra tem o nome do míssil
            byte missileSlot = 5;

            // Dispara as 3 balas
            SpellCast(owner, missileSlot, SpellSlotType.ExtraSlots, centerDest, centerDest, false, Vector2.Zero);
            SpellCast(owner, missileSlot, SpellSlotType.ExtraSlots, leftDest, leftDest, false, Vector2.Zero);
            SpellCast(owner, missileSlot, SpellSlotType.ExtraSlots, rightDest, rightDest, false, Vector2.Zero);
        }

        private Vector2 RotateVector(Vector2 v, float angle)
        {
            return new Vector2(
                v.X * (float)Math.Cos(angle) - v.Y * (float)Math.Sin(angle),
                v.X * (float)Math.Sin(angle) + v.Y * (float)Math.Cos(angle)
            );
        }
    }

    // Script do Míssil - O nome deve ser IGUAL à pasta/inibin do projétil
    public class GravesClusterShotSoundMissile : ISpellScript
    {
        public SpellScriptMetadata ScriptMetadata { get; private set; } = new SpellScriptMetadata()
        {
            MissileParameters = new MissileParameters { Type = MissileType.Circle },
            IsDamagingSpell = true
        };

        public void OnActivate(ObjAIBase owner, Spell spell)
        {
            ApiEventManager.OnSpellHit.AddListener(this, spell, TargetExecute, false);
        }

        public void TargetExecute(Spell spell, AttackableUnit target, SpellMissile missile, SpellSector sector)
        {
            var owner = spell.CastInfo.Owner;

            // Valores vindos do seu JSON: Effect1Level1Amount = 60, Effect2Level1Amount = 40
            // No Graves original: Dano base + 80% do AD Bônus
            var bonusAd = (owner.Stats.AttackDamage.Total - owner.Stats.AttackDamage.BaseValue);
            var damage = 25 + (spell.CastInfo.SpellLevel * 35) + (bonusAd * 0.8f);

            target.TakeDamage(owner, damage, DamageType.DAMAGE_TYPE_PHYSICAL, DamageSource.DAMAGE_SOURCE_SPELL, false);

            AddParticleTarget(owner, target, "Graves_Base_Q_Hit", target);
            missile.SetToRemove();
        }
    }
}

*/