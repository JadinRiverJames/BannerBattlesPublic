using AO;
using System.Diagnostics;

public class ItemManager : Component
{
    [AOIgnore] public static ItemManager Instance;

    public List<Item_Definition> AllItemDefinitions = new List<Item_Definition>();

    public static string GetArticle(Item_Definition defn)
    {
        switch (defn.Id)
        {
            case "Gold":
            case "Silver":          
                {
                    return "some";
                }
            case "Axe":
                {
                    return "an";
                }
        }
        return "a";
    }

    public static Item_Instance CreateItem(string itemId)
    {
        var defn = ItemManager.Instance.TryFindItem(itemId);
        if (defn == null)
        {
            Util.Assert(false, "Unknown item " + itemId);
            return null;
        }
        return CreateItem(defn);
    }

    public static Item_Instance CreateItem(Item_Definition defn, long count = 1)
    {
        var instance = Inventory.CreateItem(defn, count);
        if (defn.Id == "Balloon_Sword") instance.Durability = 1f;
        if (defn.Id == "Mushroom") instance.Durability = 1f;
        if (defn.Id == "Revolver") instance.Durability = 1f;
        if (defn.Id == "Sniper_Rifle") instance.Durability = 1f;
        if (defn.Id == "Rocket_Launcher") instance.Durability = 1f;
        if (defn.Id == "Assault_Rifle") instance.Durability = 1f;
        if (defn.Id == "Beam_Saber") instance.Durability = 1f;
        if (defn.Id == "Chicken_Sword") instance.Durability = 1f;
        if (defn.Id == "Katana") instance.Durability = 1f;
        if (defn.Id == "Raygun") instance.Durability = 1f;
        if (defn.Id == "Bee_Cannon") instance.Durability = 1f;
        if (defn.Id == "Baseball_Bat") instance.Durability = 1f;
        if (defn.Id == "Shotgun") instance.Durability = 1f;
        return instance;
    }

    public override void Awake()
    {
        Instance = this;

        var silverItem = Item_Definition.Create(new ItemDescription()
        {
            Id = "Silver",
            Name = "Silver",
            Icon = "ItemIcons/Silver.png",
            StackSize = 9999,
        });
        AllItemDefinitions.Add(silverItem);

        var goldItem = Item_Definition.Create(new ItemDescription()
        {
            Id = "Gold",
            Name = "Gold",
            Icon = "ItemIcons/Gold.png",
            StackSize = 9999,
        });
        AllItemDefinitions.Add(goldItem);

        var balloonSword = Item_Definition.Create(new ItemDescription()
        {
            Id = "Balloon_Sword",
            Name = "Balloon Sword",
            Icon = "AbilityIcons/BalloonSword.png",
            StackSize = 1,
        });
        balloonSword.RegisterUseHandler(TryUseItem);
        AllItemDefinitions.Add(balloonSword);

        var mushroom = Item_Definition.Create(new ItemDescription()
        {
            Id = "Mushroom",
            Name = "Mushroom",
            Icon = "ItemIcons/Mushroom.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(mushroom);

        var remote = Item_Definition.Create(new ItemDescription()
        {
            Id = "Air_Strike",
            Name = "Air Strike",
            Icon = "AbilityIcons/Remote.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(remote);

        var revolver = Item_Definition.Create(new ItemDescription()
        {
            Id = "Revolver",
            Name = "Revolver",
            Icon = "AbilityIcons/Revolver.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(revolver);

        var sniper = Item_Definition.Create(new ItemDescription()
        {
            Id = "Sniper_Rifle",
            Name = "Sniper Rifle",
            Icon = "AbilityIcons/Sniper.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(sniper);

        var rocket = Item_Definition.Create(new ItemDescription()
        {
            Id = "Rocket_Launcher",
            Name = "Rocket Launcher",
            Icon = "AbilityIcons/RocketLauncher.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(rocket);

        var ar = Item_Definition.Create(new ItemDescription()
        {
            Id = "Assault_Rifle",
            Name = "Assault Rifle",
            Icon = "AbilityIcons/AssaultRifle.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(ar);

        var beartrap = Item_Definition.Create(new ItemDescription()
        {
            Id = "Bear_Trap",
            Name = "Bear Trap",
            Icon = "AbilityIcons/BearTrap.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(beartrap);

        var healthPotion = Item_Definition.Create(new ItemDescription()
        {
            Id = "Health_Potion",
            Name = "Health Potion",
            Icon = "ItemIcons/HealthPotion.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(healthPotion);

        var speedPotion = Item_Definition.Create(new ItemDescription()
        {
            Id = "Speed_Potion",
            Name = "Speed Potion",
            Icon = "ItemIcons/SpeedPotion.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(speedPotion);

        var beamSaber = Item_Definition.Create(new ItemDescription()
        {
            Id = "Beam_Saber",
            Name = "Beam Saber",
            Icon = "AbilityIcons/BeamSaber.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(beamSaber);

        var nuke = Item_Definition.Create(new ItemDescription()
        {
            Id = "Nuke",
            Name = "Nuke",
            Icon = "AbilityIcons/Nuke.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(nuke);

        var chickenSword = Item_Definition.Create(new ItemDescription()
        {
            Id = "Chicken_Sword",
            Name = "Chicken Sword",
            Icon = "AbilityIcons/ChickenSword.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(chickenSword);

        var invisPotion = Item_Definition.Create(new ItemDescription()
        {
            Id = "Stealth_Potion",
            Name = "Stealth Potion",
            Icon = "ItemIcons/StealthPotion.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(invisPotion);

        var expPotion = Item_Definition.Create(new ItemDescription()
        {
            Id = "EXP_Potion",
            Name = "EXP Potion",
            Icon = "ItemIcons/InvincibilityPotion.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(expPotion);

        var medpack = Item_Definition.Create(new ItemDescription()
        {
            Id = "Medpack",
            Name = "Medpack",
            Icon = "ItemIcons/Medpack.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(medpack);

        var katana = Item_Definition.Create(new ItemDescription()
        {
            Id = "Katana",
            Name = "Katana",
            Icon = "AbilityIcons/Katana.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(katana);

        var mrcloud = Item_Definition.Create(new ItemDescription()
        {
            Id = "MrCloud",
            Name = "Mr. Cloud",
            Icon = "AbilityIcons/mrcloud.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(mrcloud);

        var raygun = Item_Definition.Create(new ItemDescription()
        {
            Id = "Raygun",
            Name = "Raygun",
            Icon = "AbilityIcons/Raygun.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(raygun);

        var beecannon = Item_Definition.Create(new ItemDescription()
        {
            Id = "Bee_Cannon",
            Name = "Bee Cannon",
            Icon = "AbilityIcons/BeeCanon.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(beecannon);

        var rc = Item_Definition.Create(new ItemDescription()
        {
            Id = "RCX",
            Name = "RCX",
            Icon = "AbilityIcons/rc_car.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(rc);

        var baseballBat = Item_Definition.Create(new ItemDescription()
        {
            Id = "Baseball_Bat",
            Name = "Baseball Bat",
            Icon = "AbilityIcons/BaseballBat.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(baseballBat);

        var shotgun = Item_Definition.Create(new ItemDescription()
        {
            Id = "Shotgun",
            Name = "Shotgun",
            Icon = "AbilityIcons/Shotgun.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(shotgun);

        var foamfinger = Item_Definition.Create(new ItemDescription()
        {
            Id = "Foam_Finger",
            Name = "Foam Finger",
            Icon = "AbilityIcons/FoamFinger.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(foamfinger);

        var meteorStorm = Item_Definition.Create(new ItemDescription()
        {
            Id = "Meteor_Storm",
            Name = "Meteor Storm",
            Icon = "AbilityIcons/Meteor.png",
            StackSize = 1,
        });
        AllItemDefinitions.Add(meteorStorm);
    }

    void TryUseItem(Player player, Item_Instance item)
    {
        if (player.IsLocal)
        {
            MyPlayer myPlayer = ((MyPlayer)player);

            switch (item.Definition.Id)
            {
                case "Balloon_Sword":
                    myPlayer.CallServer_UseBalloonSword();
                    break;

                case null:
                case "":
                    Log.Warn("Tried to use an empty item");
                    break;
            }
        }
    }

    public void ResetItems()
    {
        
    }

    public Vector2 GetPickupScale(string itemId)
    {
        Vector2 thescale = new Vector2(1f, 1f);
        switch (itemId)
        {
            case "Bullet":
                {
                    thescale = new Vector2(5f, 5f);
                    break;
                }
            case "Revolver":
                {
                    thescale = new Vector2(0.5f, 0.5f);
                    break;
                }
        }

        return thescale;
    }

    public Item_Definition FindItem(string itemId)
    {
        Item_Definition defn = AllItemDefinitions.First(item => item.Id == itemId);
        return defn;
    }

    public Item_Definition TryFindItem(string itemId)
    {
        Item_Definition defn = AllItemDefinitions.FirstOrDefault(item => item.Id == itemId);
        return defn;
    }
}
