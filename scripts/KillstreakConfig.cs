using AO;


public struct Killstreak
{
    public int ID;
    public string Name;
    public int KillsNeeded;
    public string ItemID;
    public string IconPath;
}

public class KillstreakConfig
{
    public static List<Killstreak> Killstreaks = new() {
        new () { ID = 1, Name = "Medpack", ItemID = "Medpack", KillsNeeded = 2, IconPath = "ItemIcons/Medpack.png"},                
        new () { ID = 2, Name = "Stealth Potion", ItemID = "Stealth_Potion", KillsNeeded = 5, IconPath = "ItemIcons/StealthPotion.png"},
        new () { ID = 3, Name = "Air Strike", ItemID = "Air_Strike", KillsNeeded = 8, IconPath = "AbilityIcons/Remote.png"},
        new () { ID = 4, Name = "Chicken Sword", ItemID = "Chicken_Sword", KillsNeeded = 11, IconPath = "AbilityIcons/ChickenSword.png"},
        new () { ID = 5, Name = "RCX", ItemID = "RCX", KillsNeeded = 14, IconPath = "AbilityIcons/rc_car.png"},
        new () { ID = 6, Name = "Mr. Cloud", ItemID = "MrCloud", KillsNeeded = 17, IconPath = "AbilityIcons/mrcloud.png"},
        new () { ID = 7, Name = "Shotgun", ItemID = "Shotgun", KillsNeeded = 20, IconPath = "AbilityIcons/Shotgun.png"},
        new () { ID = 8, Name = "Bee Cannon", ItemID = "Bee_Cannon", KillsNeeded = 23, IconPath = "AbilityIcons/BeeCanon.png"},
        new () { ID = 9, Name = "Raygun", ItemID = "Raygun", KillsNeeded = 26, IconPath = "AbilityIcons/Raygun.png"},
        new () { ID = 10, Name = "Mushroom", ItemID = "Mushroom", KillsNeeded = 29, IconPath = "ItemIcons/Mushroom.png"},
        new () { ID = 11, Name = "Meteor Storm", ItemID = "Meteor Storm", KillsNeeded = 32, IconPath = "AbilityIcons/Meteor.png"},
        new () { ID = 12, Name = "Nuke", ItemID = "Nuke", KillsNeeded = 35, IconPath = "AbilityIcons/Nuke.png"},
    };
}
