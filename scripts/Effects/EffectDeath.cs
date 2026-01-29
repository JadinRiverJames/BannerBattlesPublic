using AO;
using System.Xml.Linq;

public class EffectHPDeath : MyEffect
{
    public override bool IsActiveEffect => true;
    public override bool FreezePlayer => false;
    public override bool IsValidTarget => false;
    public override float DefaultDuration => 10f;
    public override bool BlockAbilityActivation => true;

    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            Player.PlaceCorpseAndDropItems();
            if (!Player.IsLocal) Player.AddInvisibilityReason(nameof(EffectHPDeath));
            else
            {
                Player.SpineAnimator.SpineInstance.ColorMultiplier = new Vector4(1, 1, 1, 0.5f);
            }
            Player.AddNameInvisibilityReason(nameof(EffectHPDeath));
        }

        if (Player.HasEffect<EffectInvisPotion>())
        {
            Player.RemoveEffect<EffectInvisPotion>(true);
        }

        Player.DequipAllItems(typeof(EffectHPDeath));

        Player.AddEffect<SpectatorEffect>();

        if (Network.IsServer)
        {
            Player.CurrentHealth = 100;
            Player.KillStreak.Set(0);
            Player.KillStreakIndex.Set(-1);
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        Player.RemoveInvisibilityReason(nameof(EffectHPDeath));
        Player.RemoveNameInvisibilityReason(nameof(EffectHPDeath));
        Player.deathFlagPickupCD = 2f;
        Player.RemoveEffect<SpectatorEffect>(true);
        // TP them to spawn
        Player.Teleport(Player.PlayerRole == PlayerRole.Red ? References.Instance.RedSpawn.Position : References.Instance.BlueSpawn.Position);
        // remove corpse
        if (Network.IsServer)
        {
            Network.Despawn(Player.PlayerCorpse.Value);
            Player.PlayerCorpse.Value.Destroy();
        }

        Player.SpineAnimator.SpineInstance.ColorMultiplier = new Vector4(1, 1, 1, 1);
        Player.AddEffect<EffectDeathInvuln>();
    }

    bool tp;
    public override void OnEffectUpdate()
    {
        if (Player.IsLocal)
        {
            using var _ = UI.PUSH_LAYER(200);

            var rtRect = UI.ScreenRect.CutBottom(350).Offset(0, 0);

            var rts = GameManager.Instance.GetTextSettingsColor(40, new Vector4(1, 1, 1, 1), 0f, null);
            UI.TextAsync(rtRect, "Respawn in: " + ((int)DurationRemaining).ToString(), rts);

        }
        /*
        if (ElapsedTime >= 9 && !tp)
        {
            // TP them to spawn
            Player.Teleport(Player.PlayerRole == PlayerRole.Red ? References.Instance.RedSpawn.Position : References.Instance.BlueSpawn.Position);

            tp = true;
        }
        */
    }
}

public partial class EffectDeathInvuln : MyEffect
{
    public override bool IsActiveEffect => false;

    public override bool BlockAbilityActivation => false;

    public override float DefaultDuration => 3f;
    public override bool IsValidTarget => false;

    public override void OnEffectStart(bool isDropIn)
    {
        Player.SpineAnimator.SpineInstance.ColorMultiplier = new Vector4(1, 1, 1, 0.95f);
        Player.RemoveEffect<SpectatorEffect>(true);
    }

    public override void OnEffectUpdate()
    {
        if (Player.IsLocal)
        {
            using var _ = UI.PUSH_LAYER(200);

            var rtRect = UI.ScreenRect.CutBottom(350).Offset(0, 0);

            var rts = GameManager.Instance.GetTextSettingsColor(40, new Vector4(1, 1, 1, 1), 0f, null);
            UI.TextAsync(rtRect, "Invulnerable for: " + ((int)DurationRemaining).ToString(), rts);

        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        Player.SpineAnimator.SpineInstance.ColorMultiplier = new Vector4(1, 1, 1, 1f);
    }

}

public class EffectHit : MyEffect
{
    public override bool IsActiveEffect => false;

    public override bool BlockAbilityActivation => true;

    public override float DefaultDuration => 0.383f;
    public override bool FreezePlayer => !IsStunImmune(Player);

    public int Damage;

    public bool IsStunImmune(MyPlayer player)
    {
        if (Player.HasEffect<EffectMushroom>()) return true;
        return false;
    }

    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            Player.SpineAnimator.SpineInstance.StateMachine.SetTrigger("hit");
        }
        if (Network.IsServer)
        {
            if (!Player.HasEffect<EffectDeathInvuln>() && !Player.HasEffect<EffectHPDeath>())
            {
                Player.CurrentHealth -= Damage;
            }
        }
    }

    public override void OnEffectUpdate()
    {

    }

    public override void OnEffectEnd(bool interrupt)
    {

    }
}

public class EffectFlyingHit : MyEffect
{
    public override bool IsActiveEffect => false;

    public override bool BlockAbilityActivation => true;

    public override bool IsValidTarget => false;

    public override float DefaultDuration => 1.195f + 0.383333f;
    public override bool FreezePlayer => !IsStunImmune(Player);

    public int Damage;

    public bool IsStunImmune(MyPlayer player)
    {
        if (Player.HasEffect<EffectMushroom>()) return true;
        return false;
    }

    public override void OnEffectStart(bool isDropIn)
    {
        if (!isDropIn)
        {
            Player.SpineAnimator.SpineInstance.StateMachine.SetTrigger("hit_fly");
        }
        Player.SetFacingDirection(Player.Position.X < Caster.Position.X);

        if (Network.IsServer)
        {
            if (Player.CarriedFlag.Value.Alive())
            {
                Player.CarriedFlag.Value.GetComponent<Flag>().Drop();
            }
        }
    }

    bool tp;
    public override void OnEffectUpdate()
    {
        if (ElapsedTime >= 0.383333f && !tp)
        {
            // TP them to spawn
            Player.Teleport(Player.PlayerRole == PlayerRole.Red ? References.Instance.RedSpawn.Position : References.Instance.BlueSpawn.Position);
            tp = true;
        }
    }

    public override void OnEffectEnd(bool interrupt)
    {
        if (Network.IsServer)
        {
            if (!Player.HasEffect<EffectDeathInvuln>())
            {
                Player.CurrentHealth -= Damage;
                Player.oldIndex = 0;
            }
        }
    }
}