using AO;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Cryptography;

public partial class Crate : Component
{
    [Serialized] public Sprite_Renderer Sprite;

    public Interactable Interactable;
    public float SpriteFocus01;

    public List<string> PossibleItemIds = new List<string>();

    [Serialized] public int AmountOfItemsToSpawn = 1;

    public int Index;

    public override void Awake()
    {
        base.Awake();
        PossibleItemIds.Clear();

        for (int i = 0; i < 200; i++)
        {
            PossibleItemIds.Add("Silver");
        }

        PossibleItemIds.Add("Gold");
        PossibleItemIds.Add("Gold");
        PossibleItemIds.Add("Gold");
        PossibleItemIds.Add("Gold");
        PossibleItemIds.Add("Gold");
        PossibleItemIds.Add("Gold");

        PossibleItemIds.Add("Balloon_Sword");
        PossibleItemIds.Add("Balloon_Sword");
        PossibleItemIds.Add("Balloon_Sword");
        PossibleItemIds.Add("Balloon_Sword");
        PossibleItemIds.Add("Revolver");
        PossibleItemIds.Add("Revolver");
        PossibleItemIds.Add("Revolver");
        PossibleItemIds.Add("Revolver");
        PossibleItemIds.Add("Sniper_Rifle");
        PossibleItemIds.Add("Sniper_Rifle");
        PossibleItemIds.Add("Assault_Rifle");
        PossibleItemIds.Add("Assault_Rifle");
        PossibleItemIds.Add("Rocket_Launcher");
        PossibleItemIds.Add("Rocket_Launcher");
        PossibleItemIds.Add("Health_Potion");
        PossibleItemIds.Add("Health_Potion");
        PossibleItemIds.Add("Health_Potion");
        PossibleItemIds.Add("Health_Potion");
        PossibleItemIds.Add("Speed_Potion");
        PossibleItemIds.Add("Speed_Potion");
        PossibleItemIds.Add("Speed_Potion");
        PossibleItemIds.Add("Speed_Potion");
        PossibleItemIds.Add("Bear_Trap");
        PossibleItemIds.Add("Bear_Trap");
        PossibleItemIds.Add("Air_Strike");
        PossibleItemIds.Add("Mushroom");

        if (Network.IsClient)
        {
            var smoke = Assets.GetAsset<Prefab>("SmokePoof.prefab").Instantiate();
            smoke.Scale = new Vector2(1f, 1f);
            smoke.Position = Entity.Position + new Vector2(0, 0);
        }

        Interactable = Entity.GetComponent<Interactable>();
        Interactable.CanUseCallback = (Player p) =>
        {
            if (GameManager.Instance.State != GameState.Round) return false;
            if (((MyPlayer)p).PlayerRole == PlayerRole.Spectator) return false;
            return true;
        };

        Interactable.OnInteract = (Player p) =>
        {
            BreakOpen((MyPlayer)p);
        };

        Interactable.HoldText = "Opening...";
    }

    [ClientRpc]
    public void RemoteBreak(MyPlayer p)
    {
        BreakOpen(p);
    }

    public void BreakOpen(MyPlayer p)
    {
        if (Network.IsClient)
        {
            var smoke = Assets.GetAsset<Prefab>("SlowSmokePoof.prefab").Instantiate();
            smoke.Scale = new Vector2(1.5f, 1.5f);
            smoke.Position = Entity.Position + new Vector2(0, 0);
            SFXE.Play(Assets.GetAsset<AudioAsset>("sfx/CrateADestroy.wav"), new() { Positional = true, Position = Entity.Position });
            p.CratesOpened++;
        }
        else if (Network.IsServer)
        {
            for (int i = 0; i < AmountOfItemsToSpawn; i++)
            {
                var lrng = new Random();
                PossibleItemIds.Shuffle(lrng);

                if (PossibleItemIds.Count > 0) 
                {
                    ulong rng = RNG.Seed((ulong)Game.FrameNumber + (ulong)i);
                    var item = References.Instance.ItemDropPrefab.Instantiate();
                    item.Position = Entity.Position + new Vector2(RNG.RangeFloat(ref rng, -0.55f, 0.55f), RNG.RangeFloat(ref rng, -0.55f, 0.55f));                   
                    Network.Spawn(item);
                    item.GetComponent<ItemDrop>().CreateItemDrop(PossibleItemIds[0], GetPossibleAmount(PossibleItemIds[0]));
                }
            }
            // Destroy box yo
            Network.Despawn(Entity);
            Entity.Destroy();
            p.CratesOpened++;
        }
    }

    int GetPossibleAmount(string id)
    {
        switch (id)
        {
            case "Silver":
                return new Random().Next(2, 12);

            case "Gold":
                return new Random().Next(5, 10);

            default:
                return 1;
        }
    }

    public override void Update()
    {
        if (Network.LocalPlayer != null)
        {         
            if (Sprite.Alive())
            {
                var player = (MyPlayer)Network.LocalPlayer;
                if (GameManager.Instance.State == GameState.Round)
                {
                    if (Interactable.IsUIShowing())
                    {
                        SpriteFocus01 = AOMath.Lerp(SpriteFocus01, 1f, 10f * Time.DeltaTime);
                    }
                    else
                    {
                        SpriteFocus01 = AOMath.Lerp(SpriteFocus01, 0f, 5f * Time.DeltaTime);
                    }

                    var t = MathF.Max(SpriteFocus01, MathF.Sin(MathF.PI * Time.TimeSinceStartup) * 0.25f + 0.25f);
                    Sprite.Tint = Vector4.Lerp(new Vector4(1, 1, 1, 1), new Vector4(4f, 4f, 4f, 1), t);
                }
                else
                {
                    Sprite.Tint = new Vector4(1f, 1f, 1f, 1f);
                }
            }
        }
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        if (Network.IsServer)
        {
            CrateManager.Instance.CrateList.Remove(Index);
        }
    }
}