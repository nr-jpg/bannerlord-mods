using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.Localization;
using SandBox.GameComponents;

namespace GrindTweaks
{
    /// <summary>
    /// Allow slice-through for all 2H weapons, not only axe
    /// </summary>
    public class CustomTwoHandedSliceDamageModel : SandboxAgentApplyDamageModel
    {
        public override void DecideWeaponCollisionReaction(
            in Blow registeredBlow,
            in AttackCollisionData collisionData,
            Agent attacker,
            Agent defender,
            in MissionWeapon attackerWeapon,
            bool isFatalHit,
            bool isShruggedOff,
            float momentumRemaining,
            out MeleeCollisionReaction colReaction)
        {
            // Run vanilla logic first so blocks, parries, and fatal-hit rules still work
            base.DecideWeaponCollisionReaction(
                in registeredBlow,
                in collisionData,
                attacker,
                defender,
                in attackerWeapon,
                isFatalHit,
                isShruggedOff,
                momentumRemaining,
                out colReaction);

            // Check if the strike wasn't blocked/parried/shrugged off and still has momentum
            if (!isShruggedOff &&
                !collisionData.AttackBlockedWithShield &&
                !collisionData.IsAlternativeAttack &&
                colReaction != MeleeCollisionReaction.Bounced &&
                colReaction != MeleeCollisionReaction.Staggered &&
                momentumRemaining > 0f)
            {
                if (IsTwoHandedSwing(in attackerWeapon, in collisionData))
                {
                    colReaction = MeleeCollisionReaction.SlicedThrough;
                }
            }
        }

        // this function is copy of CalculateDefaultRemainingMomentum from Bannerlord API, since we cannot override or set extra flags on weapons...
        // replaces CanHitMultipleTargets with custom handling for 2H weapons
        public override float CalculateRemainingMomentum(
            float originalMomentum,
            in Blow b,
            in AttackCollisionData collisionData,
            Agent attacker,
            Agent defender,
            in MissionWeapon attackerWeapon,
            bool isCrushThrough)
        {
            float num = 0f;
            if (isCrushThrough)
            {
                num = originalMomentum * 0.3f;
            }
            else if (b.InflictedDamage > 0 && !collisionData.AttackBlockedWithShield && !collisionData.CollidedWithShieldOnBack && collisionData.IsColliderAgent && !collisionData.IsHorseCharge)
            {
                if (attacker != null && attacker.IsDoingPassiveAttack)
                {
                    num = originalMomentum * 0.5f;
                }
                else if (
                    !MissionCombatMechanicsHelper.HitWithAnotherBone(in collisionData, attacker, in attackerWeapon) &&
                    !attackerWeapon.IsEmpty &&
                    b.StrikeType != StrikeType.Thrust &&
                    !attackerWeapon.IsEmpty &&
                    (attackerWeapon.CurrentUsageItem.CanHitMultipleTargets || CanSliceThroughExt(in attackerWeapon)))
                {
                    num = originalMomentum * (1f - b.AbsorbedByArmor / (float)b.InflictedDamage);
                    num *= 0.5f;
                    if (num < 0.25f)
                    {
                        num = 0f;
                    }
                }
            }

            return num;
        }

        // return if the weapon falls into extended list of slice through weapons (does not handle vanilla impl)
        private bool CanSliceThroughExt(in MissionWeapon weapon)
        {
            // Ignore axe/mace, they are already handled in vanilla (see public bool CanHitMultipleTargets)
            WeaponClass weaponClass = weapon.CurrentUsageItem.WeaponClass;
            return weaponClass == WeaponClass.TwoHandedSword ||
                   weaponClass == WeaponClass.TwoHandedPolearm;
        }

        private bool IsTwoHandedSwing(in MissionWeapon weapon, in AttackCollisionData collisionData)
        {
            if (weapon.IsEmpty || weapon.CurrentUsageItem == null)
                return false;

            // Only apply to swinging attacks (thrusts generally shouldn't cleave horizontally)
            if (collisionData.StrikeType != (int)StrikeType.Swing)
                return false;

            return CanSliceThroughExt(in weapon);
        }
    }
}