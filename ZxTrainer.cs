using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GTA;
using GTA.Native;
using GTA.Math;

public class ZxTrainer : Script
{
    #region Constants
    private const float MenuX         = 0.15f;
    private const float MenuY         = 0.08f;
    private const float MenuW         = 0.22f;
    private const float MenuItemH     = 0.038f;
    private const float SpeedStep     = 0.5f;
    private const float MaxSpeedMult  = 30f;
    private const float MinSpeedMult  = 1f;
    private const float FlashCooldown = 25f;
    private const float FlashRange    = 80f;
    private const int   MoneyChunk    = 1000000;
    #endregion

    #region Toggle Flags
    private bool _godMode       = false;
    private bool _noWanted      = false;
    private bool _superSpeed    = false;
    private bool _superJump     = false;
    private bool _infiniteAmmo  = false;
    private bool _invisible     = false;
    private bool _noRagdoll     = false;
    private bool _neverFallOff  = false;
    private bool _flashMode     = false;
    private bool _noclip        = false;
    private bool _explosiveAmmo = false;
    private bool _fireAmmo      = false;
    private bool _oneHitKill    = false;
    private bool _speedBoost    = false;
    private bool _megaJump      = false;
    private bool _noCollision   = false;
    private bool _airbrake      = false;
    private bool _rainbowCar    = false;
    private bool _spikeTrap     = false;
    private bool _timeFreeze    = false;
    private bool _slowmo        = false;
    private bool _nightVision   = false;
    private bool _thermalVision = false;
    private bool _keepVehicle   = false;
    private bool _vehicleGodMode= false;
    private bool _vehicleBoost  = false;
    private bool _hornBoost     = false;
    private bool _beastMode     = false;
    private bool _superPunch    = false;
    #endregion

    #region Numeric State
    private float _speedMult     = 5f;
    private float _flashTimer    = 0f;
    private float _rainbowTimer  = 0f;
    private float _timescale     = 1f;
    private int   _rainbowHue    = 0;
    private int   _spawnVehIdx   = 0;
    private int   _spawnWeapIdx  = 0;
    private int   _currentMenu   = 0;
    private int   _menuIndex     = 0;
    private bool  _menuOpen      = false;
    private int   _wantedLevel   = 0;
    private int   _currentHour   = 12;
    private float _noclipSpeed   = 1f;
    private float _airbrakeSpeed = 1f;
    private Vector3 _savedPos    = Vector3.Zero;
    private float _beastTimer    = 0f;
    private int   _punchDmg      = 500;
    #endregion

    #region Menu Definitions
    private readonly List<string> _mainMenuEntries = new List<string>
    {
        ">> Player",
        ">> Weapons",
        ">> Vehicles",
        ">> World",
        ">> Abilities",
        ">> Teleport",
        ">> Misc",
        "Close Menu"
    };

    private readonly List<string> _playerMenuEntries = new List<string>
    {
        "God Mode",
        "No Wanted",
        "Invisible",
        "No Ragdoll",
        "Never Fall Off Vehicle",
        "Super Jump",
        "Mega Jump (10x)",
        "Super Punch",
        "Beast Mode",
        "Heal Player",
        "Max Armor",
        "Add $1,000,000",
        "Add $10,000,000",
        "Wanted +1",
        "Wanted 0",
        "Night Vision",
        "Thermal Vision",
        "< Back"
    };

    private readonly List<string> _weaponMenuEntries = new List<string>
    {
        "Give All Weapons",
        "Remove All Weapons",
        "Infinite Ammo",
        "Explosive Ammo",
        "Fire Ammo",
        "One Hit Kill",
        "< Prev Weapon",
        "> Next Weapon",
        "Spawn Selected Weapon",
        "Max Ammo Selected",
        "< Back"
    };

    private readonly List<string> _vehicleMenuEntries = new List<string>
    {
        "< Prev Vehicle",
        "> Next Vehicle",
        "Spawn Selected",
        "Vehicle God Mode",
        "Vehicle Boost (Always On)",
        "Horn Boost",
        "Rainbow Car",
        "No Collision",
        "Airbrake Mode",
        "Keep Vehicle On Death",
        "Repair Vehicle",
        "Flip Vehicle",
        "Eject From Vehicle",
        "Max Out Vehicle Mods",
        "Vehicle Speed +",
        "Vehicle Speed -",
        "< Back"
    };

    private readonly List<string> _worldMenuEntries = new List<string>
    {
        "Time Freeze",
        "Slow Motion",
        "Time: 06:00",
        "Time: 12:00",
        "Time: 18:00",
        "Time: 00:00",
        "Weather: Clear",
        "Weather: Rain",
        "Weather: Thunder",
        "Weather: Foggy",
        "Weather: Snow",
        "Weather: Blizzard",
        "Weather: Smog",
        "Weather: Overcast",
        "Gravity Low",
        "Gravity Normal",
        "Gravity High",
        "Explode Nearby Peds",
        "Ragdoll Nearby Peds",
        "Delete Nearby Vehicles",
        "Spawn Bodyguards (3)",
        "Remove All Peds",
        "< Back"
    };

    private readonly List<string> _abilitiesMenuEntries = new List<string>
    {
        "Flash Teleport (F)",
        "Super Speed",
        "Speed Mult +",
        "Speed Mult -",
        "Noclip Mode",
        "Noclip Speed +",
        "Noclip Speed -",
        "Spike Trap",
        "< Back"
    };

    private readonly List<string> _teleportMenuEntries = new List<string>
    {
        "To Waypoint",
        "Save Position",
        "Load Position",
        "LS Airport",
        "Fort Zancudo",
        "Mount Chiliad",
        "Vinewood Sign",
        "Alamo Sea",
        "Sandy Shores",
        "Paleto Bay",
        "LSIA Runway",
        "Maze Bank Tower",
        "Port of LS",
        "Strawberry",
        "Rockford Hills",
        "< Back"
    };

    private readonly List<string> _miscMenuEntries = new List<string>
    {
        "Kill All NPCs Nearby",
        "Freeze All NPCs Nearby",
        "Max Wanted Chaos",
        "Super Gravity Bomb",
        "Nuke Nearby (Explosion Spam)",
        "Drop Money Bag",
        "Summon 10 Random Vehicles",
        "Spawn Army Around Player",
        "Screenshot Mode (HUD Off)",
        "Screenshot Mode (HUD On)",
        "< Back"
    };
    #endregion

    #region Vehicle Database — Darat, Udara, Air, Militer
    private readonly List<(string Name, VehicleHash Hash, string Cat)> _vehicles = new List<(string, VehicleHash, string)>
    {
        // Darat - Sport
        ("Adder",          VehicleHash.Adder,          "Sport"),
        ("Entity XF",      VehicleHash.EntityXF,       "Sport"),
        ("Zentorno",       VehicleHash.Zentorno,        "Sport"),
        ("T20",            VehicleHash.T20,             "Sport"),
        ("Osiris",         VehicleHash.Osiris,          "Sport"),
        ("Cheetah",        VehicleHash.Cheetah2,        "Sport"),
        ("Turismo R",      VehicleHash.TurismoR,        "Sport"),
        ("Massacro",       VehicleHash.Massacro,        "Sport"),
        ("Jester",         VehicleHash.Jester,          "Sport"),
        ("Comet",          VehicleHash.Comet2,          "Sport"),
        ("Elegy RH8",      VehicleHash.Elegy2,          "Sport"),
        ("Banshee",        VehicleHash.Banshee,         "Sport"),
        ("Infernus Classic", VehicleHash.Infernus,      "Sport"),
        ("Vagner",         VehicleHash.Vagner,          "Sport"),
        ("Nero Custom",    VehicleHash.NeroCustom,      "Sport"),
        ("Reaper",         VehicleHash.Reaper,          "Sport"),
        ("FMJ",            VehicleHash.FMJ,             "Sport"),
        ("Itali GTB",      VehicleHash.ItaliGTB,        "Sport"),
        ("811",            VehicleHash.Pfister811,      "Sport"),
        ("Taipan",         VehicleHash.Taipan,          "Sport"),
        ("Deveste Eight",  VehicleHash.Deveste,         "Sport"),
        ("Krieger",        VehicleHash.Krieger,         "Sport"),
        ("S80RR",          VehicleHash.S80RR,           "Sport"),
        // Darat - Muscle
        ("Dominator",      VehicleHash.Dominator,       "Muscle"),
        ("Gauntlet",       VehicleHash.Gauntlet,        "Muscle"),
        ("Vigero",         VehicleHash.Vigero,          "Muscle"),
        ("Sabre Turbo",    VehicleHash.SabreGT,         "Muscle"),
        ("Dukes",          VehicleHash.Dukes,           "Muscle"),
        ("Impaler",        VehicleHash.Impaler,         "Muscle"),
        ("Ruiner 2000",    VehicleHash.Ruiner2,         "Muscle"),
        // Darat - SUV & Truck
        ("Insurgent",      VehicleHash.Insurgent,       "SUV"),
        ("Insurgent PU",   VehicleHash.InsurgentPU,     "SUV"),
        ("Nightshark",     VehicleHash.Nightshark,      "SUV"),
        ("Dukes Armored",  VehicleHash.DukesO,          "SUV"),
        ("Kuruma Armored", VehicleHash.KurumaArmored,   "SUV"),
        ("Schafter V12",   VehicleHash.SchafterV12,     "SUV"),
        ("Seminole",       VehicleHash.Seminole,        "SUV"),
        ("FQ2",            VehicleHash.FQ2,             "SUV"),
        ("Dubsta",         VehicleHash.Dubsta,          "SUV"),
        ("Contender",      VehicleHash.Contender,       "SUV"),
        // Darat - Bike
        ("Bati 801",       VehicleHash.Bati,            "Bike"),
        ("Akuma",          VehicleHash.Akuma,           "Bike"),
        ("Ruffian",        VehicleHash.Ruffian,         "Bike"),
        ("Thrust",         VehicleHash.Thrust,          "Bike"),
        ("Sanchez",        VehicleHash.Sanchez,         "Bike"),
        ("Shotaro",        VehicleHash.Shotaro,         "Bike"),
        ("Oppressor",      VehicleHash.Oppressor,       "Bike"),
        ("Oppressor MK2",  VehicleHash.Oppressor2,      "Bike"),
        ("Deathbike",      VehicleHash.Deathbike,       "Bike"),
        ("Gargoyle",       VehicleHash.Gargoyle,        "Bike"),
        // Udara - Heli
        ("Buzzard",        VehicleHash.Buzzard,         "Heli"),
        ("Annihilator",    VehicleHash.Annihilator,     "Heli"),
        ("Maverick",       VehicleHash.Maverick,        "Heli"),
        ("Volatus",        VehicleHash.Volatus,         "Heli"),
        ("Swift Deluxe",   VehicleHash.SwiftDeluxe,     "Heli"),
        ("FH1 Hunter",     VehicleHash.Hunter,          "Heli"),
        ("Akula",          VehicleHash.Akula,           "Heli"),
        ("Police Maverick",VehicleHash.PoliceMaverick,  "Heli"),
        ("Sea Sparrow",    VehicleHash.SeaSparrow,      "Heli"),
        ("Havok",          VehicleHash.Havok,           "Heli"),
        // Udara - Plane
        ("Lazer",          VehicleHash.Lazer,           "Plane"),
        ("Hydra",          VehicleHash.Hydra,           "Plane"),
        ("B11 Strikeforce",VehicleHash.B11,             "Plane"),
        ("Molotok",        VehicleHash.Molotok,         "Plane"),
        ("Rogue",          VehicleHash.Rogue,           "Plane"),
        ("P-45 Nokota",    VehicleHash.Nokota,          "Plane"),
        ("Pyro",           VehicleHash.Pyro,            "Plane"),
        ("Luxor Deluxe",   VehicleHash.LuxorDeluxe,     "Plane"),
        ("Titan",          VehicleHash.Titan,           "Plane"),
        ("Cuban 800",      VehicleHash.Cuban800,        "Plane"),
        ("Velum 5",        VehicleHash.Velum2,          "Plane"),
        ("Shamal",         VehicleHash.Shamal,          "Plane"),
        ("Vestra",         VehicleHash.Vestra,          "Plane"),
        ("Alpha Z-1",      VehicleHash.AlphaZ1,         "Plane"),
        // Udara - Lain
        ("Volatol",        VehicleHash.Volatol,         "Air"),
        ("Avenger",        VehicleHash.Avenger,         "Air"),
        ("Tula",           VehicleHash.Tula,            "Air"),
        ("Ultralight",     VehicleHash.Ultralight,      "Air"),
        ("Rocket Voltic",  VehicleHash.VolticRocket,    "Air"),
        // Militer
        ("Rhino Tank",     VehicleHash.Rhino,           "Military"),
        ("APC",            VehicleHash.Apc,             "Military"),
        ("Khanjali",       VehicleHash.TerrorByte,      "Military"),
        ("Barrage",        VehicleHash.Barrage,         "Military"),
        ("Chernobog",      VehicleHash.Chernobog,       "Military"),
        ("Weaponized Tampa",VehicleHash.Tampa3,         "Military"),
        ("Anti-Aircraft Trailer",VehicleHash.TrTypeRemorque,"Military"),
        ("Thruster (Jetpack)",VehicleHash.Thruster,     "Military"),
        ("Half-Track",     VehicleHash.Halftrack,       "Military"),
        ("Scarab",         VehicleHash.Scarab,          "Military"),
        ("Scarab 2",       VehicleHash.Scarab2,         "Military"),
        ("Pounder Custom", VehicleHash.PounderCustom,   "Military"),
        ("Menacer",        VehicleHash.Menacer,         "Military"),
        ("HVY Brickade",   VehicleHash.Brickade,        "Military"),
        // Air - Submarine / Boat
        ("Stromberg",      VehicleHash.Stromberg,       "Boat"),
        ("Speeder",        VehicleHash.Speeder,         "Boat"),
        ("Dinghy",         VehicleHash.Dinghy,          "Boat"),
        ("Jetmax",         VehicleHash.Jetmax,          "Boat"),
        ("Seashark",       VehicleHash.Seashark,        "Boat"),
        ("Tug",            VehicleHash.Tug,             "Boat"),
        ("Submersible",    VehicleHash.Submersible,     "Boat"),
        ("Kosatka (sub)",  VehicleHash.Kosatka,         "Boat"),
    };
    #endregion

    #region Weapon Database
    private readonly List<(string Name, WeaponHash Hash, string Cat)> _weapons = new List<(string, WeaponHash, string)>
    {
        // Pistol
        ("Pistol",             WeaponHash.Pistol,          "Pistol"),
        ("Pistol MkII",        WeaponHash.PistolMk2,       "Pistol"),
        ("Combat Pistol",      WeaponHash.CombatPistol,    "Pistol"),
        ("AP Pistol",          WeaponHash.APPistol,        "Pistol"),
        ("Stun Gun",           WeaponHash.StunGun,         "Pistol"),
        ("Pistol .50",         WeaponHash.Pistol50,        "Pistol"),
        ("SNS Pistol",         WeaponHash.SNSPistol,       "Pistol"),
        ("Heavy Pistol",       WeaponHash.HeavyPistol,     "Pistol"),
        ("Vintage Pistol",     WeaponHash.VintagePistol,   "Pistol"),
        ("Flare Gun",          WeaponHash.FlareGun,        "Pistol"),
        ("Marksman Pistol",    WeaponHash.MarksmanPistol,  "Pistol"),
        ("Navy Revolver",      WeaponHash.Revolver,        "Pistol"),
        ("Revolver MkII",      WeaponHash.RevolverMk2,     "Pistol"),
        ("Double Action",      WeaponHash.DoubleAction,    "Pistol"),
        ("Up-n-Atomizer",      WeaponHash.Raygun,          "Pistol"),
        ("Ceramic Pistol",     WeaponHash.CeramicPistol,   "Pistol"),
        // SMG
        ("Micro SMG",          WeaponHash.MicroSMG,        "SMG"),
        ("SMG",                WeaponHash.SMG,             "SMG"),
        ("SMG MkII",           WeaponHash.SMGMk2,          "SMG"),
        ("Assault SMG",        WeaponHash.AssaultSMG,      "SMG"),
        ("Combat PDW",         WeaponHash.CombatPDW,       "SMG"),
        ("Machine Pistol",     WeaponHash.MachinePistol,   "SMG"),
        ("Mini SMG",           WeaponHash.MiniSMG,         "SMG"),
        ("Unholy Hellbringer", WeaponHash.UnholyHellbringer,"SMG"),
        // Rifle
        ("Assault Rifle",      WeaponHash.AssaultRifle,    "Rifle"),
        ("Assault Rifle MkII", WeaponHash.AssaultRifleMk2, "Rifle"),
        ("Carbine Rifle",      WeaponHash.CarbineRifle,    "Rifle"),
        ("Carbine Rifle MkII", WeaponHash.CarbineRifleMk2, "Rifle"),
        ("Advanced Rifle",     WeaponHash.AdvancedRifle,   "Rifle"),
        ("Special Carbine",    WeaponHash.SpecialCarbine,  "Rifle"),
        ("Special Carbine MkII",WeaponHash.SpecialCarbineMk2,"Rifle"),
        ("Bullpup Rifle",      WeaponHash.BullpupRifle,    "Rifle"),
        ("Bullpup Rifle MkII", WeaponHash.BullpupRifleMk2, "Rifle"),
        ("Compact Rifle",      WeaponHash.CompactRifle,    "Rifle"),
        ("Military Rifle",     WeaponHash.MilitaryRifle,   "Rifle"),
        ("Heavy Rifle",        WeaponHash.HeavyRifle,      "Rifle"),
        // Shotgun
        ("Pump Shotgun",       WeaponHash.PumpShotgun,     "Shotgun"),
        ("Pump Shotgun MkII",  WeaponHash.PumpShotgunMk2,  "Shotgun"),
        ("Sawed-Off Shotgun",  WeaponHash.SawnOffShotgun,  "Shotgun"),
        ("Assault Shotgun",    WeaponHash.AssaultShotgun,  "Shotgun"),
        ("Bullpup Shotgun",    WeaponHash.BullpupShotgun,  "Shotgun"),
        ("Musket",             WeaponHash.Musket,          "Shotgun"),
        ("Heavy Shotgun",      WeaponHash.HeavyShotgun,    "Shotgun"),
        ("Double Barrel",      WeaponHash.DoubleBarrelShotgun,"Shotgun"),
        ("Sweeper Shotgun",    WeaponHash.SweeperShotgun,  "Shotgun"),
        ("Compact Shotgun",    WeaponHash.CompactShotgun,  "Shotgun"),
        // Sniper
        ("Sniper Rifle",       WeaponHash.SniperRifle,     "Sniper"),
        ("Heavy Sniper",       WeaponHash.HeavySniper,     "Sniper"),
        ("Heavy Sniper MkII",  WeaponHash.HeavySniperMk2,  "Sniper"),
        ("Marksman Rifle",     WeaponHash.MarksmanRifle,   "Sniper"),
        ("Marksman Rifle MkII",WeaponHash.MarksmanRifleMk2,"Sniper"),
        // LMG
        ("MG",                 WeaponHash.MG,              "LMG"),
        ("Combat MG",          WeaponHash.CombatMG,        "LMG"),
        ("Combat MG MkII",     WeaponHash.CombatMGMk2,     "LMG"),
        ("Gusenberg",          WeaponHash.Gusenberg,       "LMG"),
        // Heavy
        ("RPG",                WeaponHash.RPG,             "Heavy"),
        ("Minigun",            WeaponHash.Minigun,         "Heavy"),
        ("Grenade Launcher",   WeaponHash.GrenadeLauncher, "Heavy"),
        ("Homing Launcher",    WeaponHash.HomingLauncher,  "Heavy"),
        ("Firework",           WeaponHash.Firework,        "Heavy"),
        ("Railgun",            WeaponHash.Railgun,         "Heavy"),
        ("Compact Launcher",   WeaponHash.CompactGrenadeLauncher,"Heavy"),
        ("Widowmaker",         WeaponHash.Widowmaker,      "Heavy"),
        ("Alien Blaster",      WeaponHash.AlienBlaster,    "Heavy"),
        ("Emplacement",        WeaponHash.Minigun,         "Heavy"),
        // Melee
        ("Knife",              WeaponHash.Knife,           "Melee"),
        ("Bat",                WeaponHash.Bat,             "Melee"),
        ("Crowbar",            WeaponHash.Crowbar,         "Melee"),
        ("Hammer",             WeaponHash.Hammer,          "Melee"),
        ("Golf Club",          WeaponHash.GolfClub,        "Melee"),
        ("Nightstick",         WeaponHash.Nightstick,      "Melee"),
        ("Pipe Wrench",        WeaponHash.PipeWrench,      "Melee"),
        ("Machete",            WeaponHash.Machete,         "Melee"),
        ("Hatchet",            WeaponHash.Hatchet,         "Melee"),
        ("Flashlight",         WeaponHash.Flashlight,      "Melee"),
        ("Poolcue",            WeaponHash.PoolCue,         "Melee"),
        ("Brass Knuckles",     WeaponHash.BrassKnuckles,   "Melee"),
        ("Switchblade",        WeaponHash.Switchblade,     "Melee"),
        ("Broken Bottle",      WeaponHash.Bottle,          "Melee"),
        ("Stone Hatchet",      WeaponHash.StoneHatchet,    "Melee"),
        // Throwable
        ("Grenade",            WeaponHash.Grenade,         "Throw"),
        ("Sticky Bomb",        WeaponHash.StickyBomb,      "Throw"),
        ("Proximity Mine",     WeaponHash.ProximityMine,   "Throw"),
        ("BZ Gas",             WeaponHash.BZGas,           "Throw"),
        ("Tear Gas",           WeaponHash.TearGas,         "Throw"),
        ("Molotov",            WeaponHash.Molotov,         "Throw"),
        ("Fire Extinguisher",  WeaponHash.FireExtinguisher,"Throw"),
        ("Flare",              WeaponHash.Flare,           "Throw"),
        ("Baseball",           WeaponHash.Ball,            "Throw"),
        ("Snowball",           WeaponHash.Snowball,        "Throw"),
        ("Pipe Bomb",          WeaponHash.PipeBomb,        "Throw"),
        ("Homing Bag",         WeaponHash.HomingLauncher,  "Throw"),
    };
    #endregion

    #region Teleport Locations
    private readonly List<(string Name, Vector3 Pos)> _locations = new List<(string, Vector3)>
    {
        ("LS Airport",      new Vector3(-1336.0f, -3044.0f, 13.9f)),
        ("Fort Zancudo",    new Vector3(-2047.4f, 3132.1f,  32.8f)),
        ("Mount Chiliad",   new Vector3(502.1f,   5604.3f,  797.9f)),
        ("Vinewood Sign",   new Vector3(685.6f,   1264.9f,  360.9f)),
        ("Alamo Sea",       new Vector3(1213.1f,  4034.4f,  36.1f)),
        ("Sandy Shores",    new Vector3(1848.3f,  3689.5f,  34.3f)),
        ("Paleto Bay",      new Vector3(-257.9f,  6232.5f,  31.5f)),
        ("LSIA Runway",     new Vector3(-1416.9f, -2812.8f, 13.9f)),
        ("Maze Bank Tower", new Vector3(-75.0f,   -819.3f,  243.4f)),
        ("Port of LS",      new Vector3(1118.4f,  -2766.1f, 19.6f)),
        ("Strawberry",      new Vector3(195.7f,   -1704.6f, 29.3f)),
        ("Rockford Hills",  new Vector3(-1261.0f, -775.6f,  57.0f)),
    };
    #endregion

    #region Constructor
    public ZxTrainer()
    {
        KeyDown += OnKeyDown;
        Tick    += OnTick;
        Interval = 0;
    }
    #endregion

    #region Input Handler
    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.F5:
                _menuOpen  = !_menuOpen;
                _menuIndex = 0;
                _currentMenu = 0;
                break;
            case Keys.NumPad8: case Keys.Up:
                if (_menuOpen) NavigateUp();
                break;
            case Keys.NumPad2: case Keys.Down:
                if (_menuOpen) NavigateDown();
                break;
            case Keys.NumPad5: case Keys.Return:
                if (_menuOpen) ExecuteCurrentEntry();
                break;
            case Keys.NumPad4: case Keys.Left:
                if (_menuOpen) AdjustLeft();
                break;
            case Keys.NumPad6: case Keys.Right:
                if (_menuOpen) AdjustRight();
                break;
            case Keys.F:
                if (_flashMode) DoFlashTeleport();
                break;
            case Keys.NumPad0:
                if (_noclip) ToggleNoclip();
                break;
        }
    }
    #endregion

    #region Navigation
    private List<string> CurrentEntries()
    {
        switch (_currentMenu)
        {
            case 1: return _playerMenuEntries;
            case 2: return _weaponMenuEntries;
            case 3: return _vehicleMenuEntries;
            case 4: return _worldMenuEntries;
            case 5: return _abilitiesMenuEntries;
            case 6: return _teleportMenuEntries;
            case 7: return _miscMenuEntries;
            default: return _mainMenuEntries;
        }
    }

    private void NavigateUp()
    {
        var e = CurrentEntries();
        _menuIndex = (_menuIndex - 1 + e.Count) % e.Count;
    }

    private void NavigateDown()
    {
        var e = CurrentEntries();
        _menuIndex = (_menuIndex + 1) % e.Count;
    }
    #endregion

    #region Adjust Values (Left/Right)
    private void AdjustLeft()
    {
        string entry = CurrentEntries()[_menuIndex];
        switch (entry)
        {
            case "Speed Mult -":
            case "Speed Mult +":
                _speedMult = Math.Max(MinSpeedMult, _speedMult - SpeedStep);
                Notify("Speed Mult: " + _speedMult.ToString("F1"));
                break;
            case "Noclip Speed -":
            case "Noclip Speed +":
                _noclipSpeed = Math.Max(0.5f, _noclipSpeed - 0.5f);
                Notify("Noclip Speed: " + _noclipSpeed.ToString("F1"));
                break;
            case "< Prev Vehicle":
                _spawnVehIdx = (_spawnVehIdx - 1 + _vehicles.Count) % _vehicles.Count;
                Notify("Vehicle: " + _vehicles[_spawnVehIdx].Name + " [" + _vehicles[_spawnVehIdx].Cat + "]");
                break;
            case "< Prev Weapon":
                _spawnWeapIdx = (_spawnWeapIdx - 1 + _weapons.Count) % _weapons.Count;
                Notify("Weapon: " + _weapons[_spawnWeapIdx].Name + " [" + _weapons[_spawnWeapIdx].Cat + "]");
                break;
        }
    }

    private void AdjustRight()
    {
        string entry = CurrentEntries()[_menuIndex];
        switch (entry)
        {
            case "Speed Mult +":
            case "Speed Mult -":
                _speedMult = Math.Min(MaxSpeedMult, _speedMult + SpeedStep);
                Notify("Speed Mult: " + _speedMult.ToString("F1"));
                break;
            case "Noclip Speed +":
            case "Noclip Speed -":
                _noclipSpeed = Math.Min(10f, _noclipSpeed + 0.5f);
                Notify("Noclip Speed: " + _noclipSpeed.ToString("F1"));
                break;
            case "> Next Vehicle":
                _spawnVehIdx = (_spawnVehIdx + 1) % _vehicles.Count;
                Notify("Vehicle: " + _vehicles[_spawnVehIdx].Name + " [" + _vehicles[_spawnVehIdx].Cat + "]");
                break;
            case "> Next Weapon":
                _spawnWeapIdx = (_spawnWeapIdx + 1) % _weapons.Count;
                Notify("Weapon: " + _weapons[_spawnWeapIdx].Name + " [" + _weapons[_spawnWeapIdx].Cat + "]");
                break;
        }
    }
    #endregion

    #region Execute Entry
    private void ExecuteCurrentEntry()
    {
        string entry = CurrentEntries()[_menuIndex];

        // Main menu submenu routing
        if (_currentMenu == 0)
        {
            switch (entry)
            {
                case ">> Player":    _currentMenu = 1; _menuIndex = 0; return;
                case ">> Weapons":   _currentMenu = 2; _menuIndex = 0; return;
                case ">> Vehicles":  _currentMenu = 3; _menuIndex = 0; return;
                case ">> World":     _currentMenu = 4; _menuIndex = 0; return;
                case ">> Abilities": _currentMenu = 5; _menuIndex = 0; return;
                case ">> Teleport":  _currentMenu = 6; _menuIndex = 0; return;
                case ">> Misc":      _currentMenu = 7; _menuIndex = 0; return;
                case "Close Menu":   _menuOpen = false; return;
            }
            return;
        }

        if (entry == "< Back") { _currentMenu = 0; _menuIndex = 0; return; }

        Ped player = Game.Player.Character;
        if (player == null || !player.Exists()) return;

        switch (entry)
        {
            // ── Player ──────────────────────────────────────
            case "God Mode":
                _godMode = !_godMode;
                if (!_godMode)
                {
                    Function.Call(Hash.SET_ENTITY_INVINCIBLE, player.Handle, false);
                    Function.Call(Hash.SET_PLAYER_INVINCIBLE, Game.Player.Handle, false);
                }
                Notify("God Mode: " + (_godMode ? "~g~ON" : "~r~OFF"));
                break;

            case "No Wanted":
                _noWanted = !_noWanted;
                if (_noWanted) Game.Player.WantedLevel = 0;
                Notify("No Wanted: " + (_noWanted ? "~g~ON" : "~r~OFF"));
                break;

            case "Invisible":
                _invisible = !_invisible;
                Function.Call(Hash.SET_ENTITY_VISIBLE, player.Handle, !_invisible, false);
                Function.Call(Hash.SET_PLAYER_VISIBLE_LOCALLY, Game.Player.Handle, !_invisible);
                Notify("Invisible: " + (_invisible ? "~g~ON" : "~r~OFF"));
                break;

            case "No Ragdoll":
                _noRagdoll = !_noRagdoll;
                Function.Call(Hash.SET_PED_CAN_RAGDOLL, player.Handle, !_noRagdoll);
                Notify("No Ragdoll: " + (_noRagdoll ? "~g~ON" : "~r~OFF"));
                break;

            case "Never Fall Off Vehicle":
                _neverFallOff = !_neverFallOff;
                Notify("Never Fall Off: " + (_neverFallOff ? "~g~ON" : "~r~OFF"));
                break;

            case "Super Jump":
                _superJump = !_superJump;
                Notify("Super Jump: " + (_superJump ? "~g~ON" : "~r~OFF"));
                break;

            case "Mega Jump (10x)":
                _megaJump = !_megaJump;
                Notify("Mega Jump: " + (_megaJump ? "~g~ON" : "~r~OFF"));
                break;

            case "Super Punch":
                _superPunch = !_superPunch;
                Notify("Super Punch: " + (_superPunch ? "~g~ON" : "~r~OFF"));
                break;

            case "Beast Mode":
                _beastMode = !_beastMode;
                Notify("Beast Mode: " + (_beastMode ? "~g~ON" : "~r~OFF"));
                break;

            case "Heal Player":
                player.Health = player.MaxHealth;
                Notify("~g~Full HP restored");
                break;

            case "Max Armor":
                player.Armor = 100;
                Function.Call(Hash.SET_PED_ARMOUR, player.Handle, 100);
                Notify("~g~Max Armor");
                break;

            case "Add $1,000,000":
                Game.Player.Money += MoneyChunk;
                Notify("~g~+$1,000,000");
                break;

            case "Add $10,000,000":
                Game.Player.Money += MoneyChunk * 10;
                Notify("~g~+$10,000,000");
                break;

            case "Wanted +1":
                Game.Player.WantedLevel = Math.Min(Game.Player.WantedLevel + 1, 5);
                Notify("Wanted: " + Game.Player.WantedLevel);
                break;

            case "Wanted 0":
                Game.Player.WantedLevel = 0;
                Notify("Wanted ~g~cleared");
                break;

            case "Night Vision":
                _nightVision = !_nightVision;
                Function.Call(Hash.SET_NIGHTVISION, _nightVision);
                Notify("Night Vision: " + (_nightVision ? "~g~ON" : "~r~OFF"));
                break;

            case "Thermal Vision":
                _thermalVision = !_thermalVision;
                Function.Call(Hash.SET_SEETHROUGH, _thermalVision);
                Notify("Thermal Vision: " + (_thermalVision ? "~g~ON" : "~r~OFF"));
                break;

            // ── Weapons ─────────────────────────────────────
            case "Give All Weapons":
                GiveAllWeapons(player);
                break;

            case "Remove All Weapons":
                player.Weapons.RemoveAll();
                Notify("~r~All weapons removed");
                break;

            case "Infinite Ammo":
                _infiniteAmmo = !_infiniteAmmo;
                Function.Call(Hash.SET_PED_INFINITE_AMMO_CLIP, player.Handle, _infiniteAmmo);
                Notify("Infinite Ammo: " + (_infiniteAmmo ? "~g~ON" : "~r~OFF"));
                break;

            case "Explosive Ammo":
                _explosiveAmmo = !_explosiveAmmo;
                Notify("Explosive Ammo: " + (_explosiveAmmo ? "~g~ON" : "~r~OFF"));
                break;

            case "Fire Ammo":
                _fireAmmo = !_fireAmmo;
                Notify("Fire Ammo: " + (_fireAmmo ? "~g~ON" : "~r~OFF"));
                break;

            case "One Hit Kill":
                _oneHitKill = !_oneHitKill;
                Notify("One Hit Kill: " + (_oneHitKill ? "~g~ON" : "~r~OFF"));
                break;

            case "< Prev Weapon":
                _spawnWeapIdx = (_spawnWeapIdx - 1 + _weapons.Count) % _weapons.Count;
                Notify("Selected: " + _weapons[_spawnWeapIdx].Name + " [" + _weapons[_spawnWeapIdx].Cat + "]");
                break;

            case "> Next Weapon":
                _spawnWeapIdx = (_spawnWeapIdx + 1) % _weapons.Count;
                Notify("Selected: " + _weapons[_spawnWeapIdx].Name + " [" + _weapons[_spawnWeapIdx].Cat + "]");
                break;

            case "Spawn Selected Weapon":
                player.Weapons.Give(_weapons[_spawnWeapIdx].Hash, 999, true, true);
                Notify("~g~Spawned: " + _weapons[_spawnWeapIdx].Name);
                break;

            case "Max Ammo Selected":
                Function.Call(Hash.SET_PED_AMMO, player.Handle,
                    (int)_weapons[_spawnWeapIdx].Hash, 9999);
                Notify("~g~Max ammo: " + _weapons[_spawnWeapIdx].Name);
                break;

            // ── Vehicles ────────────────────────────────────
            case "< Prev Vehicle":
                _spawnVehIdx = (_spawnVehIdx - 1 + _vehicles.Count) % _vehicles.Count;
                Notify("Selected: " + _vehicles[_spawnVehIdx].Name + " [" + _vehicles[_spawnVehIdx].Cat + "]");
                break;

            case "> Next Vehicle":
                _spawnVehIdx = (_spawnVehIdx + 1) % _vehicles.Count;
                Notify("Selected: " + _vehicles[_spawnVehIdx].Name + " [" + _vehicles[_spawnVehIdx].Cat + "]");
                break;

            case "Spawn Selected":
                SpawnVehicle(_vehicles[_spawnVehIdx].Hash, _vehicles[_spawnVehIdx].Name);
                break;

            case "Vehicle God Mode":
                _vehicleGodMode = !_vehicleGodMode;
                if (player.IsInVehicle())
                    Function.Call(Hash.SET_ENTITY_INVINCIBLE,
                        player.CurrentVehicle.Handle, _vehicleGodMode);
                Notify("Vehicle God: " + (_vehicleGodMode ? "~g~ON" : "~r~OFF"));
                break;

            case "Vehicle Boost (Always On)":
                _vehicleBoost = !_vehicleBoost;
                Notify("Vehicle Boost: " + (_vehicleBoost ? "~g~ON" : "~r~OFF"));
                break;

            case "Horn Boost":
                _hornBoost = !_hornBoost;
                Notify("Horn Boost: " + (_hornBoost ? "~g~ON" : "~r~OFF"));
                break;

            case "Rainbow Car":
                _rainbowCar = !_rainbowCar;
                Notify("Rainbow Car: " + (_rainbowCar ? "~g~ON" : "~r~OFF"));
                break;

            case "No Collision":
                _noCollision = !_noCollision;
                if (player.IsInVehicle())
                    Function.Call(Hash.SET_ENTITY_COLLISION,
                        player.CurrentVehicle.Handle, !_noCollision, false);
                Notify("No Collision: " + (_noCollision ? "~g~ON" : "~r~OFF"));
                break;

            case "Airbrake Mode":
                _airbrake = !_airbrake;
                Notify("Airbrake: " + (_airbrake ? "~g~ON" : "~r~OFF"));
                break;

            case "Keep Vehicle On Death":
                _keepVehicle = !_keepVehicle;
                Notify("Keep Vehicle: " + (_keepVehicle ? "~g~ON" : "~r~OFF"));
                break;

            case "Repair Vehicle":
                if (player.IsInVehicle())
                {
                    player.CurrentVehicle.Repair();
                    Notify("~g~Vehicle repaired");
                }
                break;

            case "Flip Vehicle":
                if (player.IsInVehicle())
                {
                    Vehicle v = player.CurrentVehicle;
                    v.Rotation = new Vector3(0f, 0f, v.Rotation.Z);
                    v.Velocity = Vector3.Zero;
                    Notify("~g~Vehicle flipped");
                }
                break;

            case "Eject From Vehicle":
                if (player.IsInVehicle())
                    player.Task.LeaveVehicle(player.CurrentVehicle, true);
                break;

            case "Max Out Vehicle Mods":
                if (player.IsInVehicle())
                    MaxVehicleMods(player.CurrentVehicle);
                break;

            case "Vehicle Speed +":
                if (player.IsInVehicle())
                {
                    _airbrakeSpeed = Math.Min(200f, _airbrakeSpeed + 10f);
                    Function.Call(Hash.SET_VEHICLE_FORWARD_SPEED,
                        player.CurrentVehicle.Handle, _airbrakeSpeed);
                    Notify("Speed set: " + _airbrakeSpeed);
                }
                break;

            case "Vehicle Speed -":
                if (player.IsInVehicle())
                {
                    _airbrakeSpeed = Math.Max(0f, _airbrakeSpeed - 10f);
                    Function.Call(Hash.SET_VEHICLE_FORWARD_SPEED,
                        player.CurrentVehicle.Handle, _airbrakeSpeed);
                    Notify("Speed set: " + _airbrakeSpeed);
                }
                break;

            // ── World ───────────────────────────────────────
            case "Time Freeze":
                _timeFreeze = !_timeFreeze;
                Notify("Time Freeze: " + (_timeFreeze ? "~g~ON" : "~r~OFF"));
                break;

            case "Slow Motion":
                _slowmo = !_slowmo;
                _timescale = _slowmo ? 0.3f : 1f;
                Function.Call(Hash.SET_TIME_SCALE, _timescale);
                Notify("Slowmo: " + (_slowmo ? "~g~ON" : "~r~OFF"));
                break;

            case "Time: 06:00": World.CurrentDayTime = new TimeSpan(6,  0, 0); Notify("Time → 06:00"); break;
            case "Time: 12:00": World.CurrentDayTime = new TimeSpan(12, 0, 0); Notify("Time → 12:00"); break;
            case "Time: 18:00": World.CurrentDayTime = new TimeSpan(18, 0, 0); Notify("Time → 18:00"); break;
            case "Time: 00:00": World.CurrentDayTime = new TimeSpan(0,  0, 0); Notify("Time → 00:00"); break;

            case "Weather: Clear":    World.Weather = Weather.Clear;       Notify("Weather → Clear");    break;
            case "Weather: Rain":     World.Weather = Weather.Raining;     Notify("Weather → Rain");     break;
            case "Weather: Thunder":  World.Weather = Weather.ThunderStorm;Notify("Weather → Thunder");  break;
            case "Weather: Foggy":    World.Weather = Weather.Foggy;       Notify("Weather → Foggy");    break;
            case "Weather: Snow":     World.Weather = Weather.Snowlight;   Notify("Weather → Snow");     break;
            case "Weather: Blizzard": World.Weather = Weather.Blizzard;    Notify("Weather → Blizzard"); break;
            case "Weather: Smog":     World.Weather = Weather.Smoggy;      Notify("Weather → Smog");     break;
            case "Weather: Overcast": World.Weather = Weather.Overcast;    Notify("Weather → Overcast"); break;

            case "Gravity Low":
                Function.Call(Hash.SET_GRAVITY_LEVEL, 1);
                Notify("Gravity ~g~Low");
                break;
            case "Gravity Normal":
                Function.Call(Hash.SET_GRAVITY_LEVEL, 3);
                Notify("Gravity ~g~Normal");
                break;
            case "Gravity High":
                Function.Call(Hash.SET_GRAVITY_LEVEL, 9);
                Notify("Gravity ~g~High");
                break;

            case "Explode Nearby Peds":    ExplodeNearbyPeds(player);    break;
            case "Ragdoll Nearby Peds":    RagdollNearbyPeds(player);    break;
            case "Delete Nearby Vehicles": DeleteNearbyVehicles(player); break;
            case "Spawn Bodyguards (3)":   SpawnBodyguards(player, 3);   break;
            case "Remove All Peds":        RemoveAllNearbyPeds(player);  break;

            // ── Abilities ───────────────────────────────────
            case "Flash Teleport (F)":
                _flashMode = !_flashMode;
                Notify("Flash Teleport: " + (_flashMode ? "~g~ON (press F)" : "~r~OFF"));
                break;

            case "Super Speed":
                _superSpeed = !_superSpeed;
                if (!_superSpeed)
                    Function.Call(Hash.SET_PED_MOVE_RATE_OVERRIDE, player.Handle, 1.0f);
                Notify("Super Speed: " + (_superSpeed ? "~g~ON" : "~r~OFF"));
                break;

            case "Speed Mult +":
                _speedMult = Math.Min(MaxSpeedMult, _speedMult + SpeedStep);
                Notify("Speed Mult: " + _speedMult.ToString("F1"));
                break;

            case "Speed Mult -":
                _speedMult = Math.Max(MinSpeedMult, _speedMult - SpeedStep);
                Notify("Speed Mult: " + _speedMult.ToString("F1"));
                break;

            case "Noclip Mode":
                _noclip = !_noclip;
                Function.Call(Hash.SET_ENTITY_COLLISION, player.Handle, !_noclip, false);
                Notify("Noclip: " + (_noclip ? "~g~ON" : "~r~OFF"));
                break;

            case "Noclip Speed +":
                _noclipSpeed = Math.Min(10f, _noclipSpeed + 0.5f);
                Notify("Noclip Speed: " + _noclipSpeed.ToString("F1"));
                break;

            case "Noclip Speed -":
                _noclipSpeed = Math.Max(0.5f, _noclipSpeed - 0.5f);
                Notify("Noclip Speed: " + _noclipSpeed.ToString("F1"));
                break;

            case "Spike Trap":
                SpawnSpikeTrap(player);
                break;

            // ── Teleport ────────────────────────────────────
            case "To Waypoint":    TeleportToWaypoint();  break;
            case "Save Position":  _savedPos = player.Position; Notify("Position ~g~saved"); break;
            case "Load Position":
                if (_savedPos != Vector3.Zero)
                    TeleportSafe(player, _savedPos);
                else
                    Notify("~r~No saved position");
                break;

            case "LS Airport":      TeleportSafe(player, _locations[0].Pos);  break;
            case "Fort Zancudo":    TeleportSafe(player, _locations[1].Pos);  break;
            case "Mount Chiliad":   TeleportSafe(player, _locations[2].Pos);  break;
            case "Vinewood Sign":   TeleportSafe(player, _locations[3].Pos);  break;
            case "Alamo Sea":       TeleportSafe(player, _locations[4].Pos);  break;
            case "Sandy Shores":    TeleportSafe(player, _locations[5].Pos);  break;
            case "Paleto Bay":      TeleportSafe(player, _locations[6].Pos);  break;
            case "LSIA Runway":     TeleportSafe(player, _locations[7].Pos);  break;
            case "Maze Bank Tower": TeleportSafe(player, _locations[8].Pos);  break;
            case "Port of LS":      TeleportSafe(player, _locations[9].Pos);  break;
            case "Strawberry":      TeleportSafe(player, _locations[10].Pos); break;
            case "Rockford Hills":  TeleportSafe(player, _locations[11].Pos); break;

            // ── Misc ────────────────────────────────────────
            case "Kill All NPCs Nearby":    KillNearbyPeds(player);        break;
            case "Freeze All NPCs Nearby":  FreezeNearbyPeds(player);      break;
            case "Max Wanted Chaos":        Game.Player.WantedLevel = 5;   break;
            case "Super Gravity Bomb":      SuperGravityBomb(player);      break;
            case "Nuke Nearby (Explosion Spam)": NukeNearby(player);       break;
            case "Drop Money Bag":          DropMoneyBag(player);          break;
            case "Summon 10 Random Vehicles": SummonRandomVehicles(player);break;
            case "Spawn Army Around Player": SpawnArmy(player);            break;
            case "Screenshot Mode (HUD Off)":
                Function.Call(Hash.DISPLAY_HUD, false);
                Function.Call(Hash.DISPLAY_RADAR, false);
                Notify("HUD ~g~OFF");
                break;
            case "Screenshot Mode (HUD On)":
                Function.Call(Hash.DISPLAY_HUD, true);
                Function.Call(Hash.DISPLAY_RADAR, true);
                Notify("HUD ~g~ON");
                break;
        }
    }
    #endregion

    #region Tick
    private void OnTick(object sender, EventArgs e)
    {
        Ped player = Game.Player.Character;
        if (player == null || !player.Exists()) return;

        float dt = Game.LastFrameTime;
        _flashTimer   = Math.Max(0f, _flashTimer   - dt);
        _rainbowTimer += dt;
        _beastTimer   += dt;

        ApplyGodMode(player);
        ApplyNoWanted();
        ApplySuperSpeed(player);
        ApplySuperJump(player);
        ApplyNoclipMovement(player);
        ApplyAirbrake(player);
        ApplyExplosiveAmmo(player);
        ApplyFireAmmo(player);
        ApplyOneHitKill(player);
        ApplyVehicleGodMode(player);
        ApplyVehicleBoost(player);
        ApplyRainbowCar(player, dt);
        ApplyBeastMode(player, dt);
        ApplySuperPunch(player);
        ApplyNeverFallOff(player);
        ApplyKeepVehicle(player);

        if (_timeFreeze) Game.Pause(true);

        if (_menuOpen) DrawMenu();
    }
    #endregion

    #region Apply Toggles
    private void ApplyGodMode(Ped player)
    {
        if (!_godMode) return;
        player.Health = player.MaxHealth;
        player.Armor  = 100;
        Function.Call(Hash.SET_ENTITY_INVINCIBLE,  player.Handle, true);
        Function.Call(Hash.SET_PLAYER_INVINCIBLE,  Game.Player.Handle, true);
        Function.Call(Hash.SET_PED_SUFFERS_CRITICAL_HITS, player.Handle, false);
    }

    private void ApplyNoWanted()
    {
        if (_noWanted) Game.Player.WantedLevel = 0;
    }

    private void ApplySuperSpeed(Ped player)
    {
        if (!_superSpeed) return;
        if (player.IsOnFoot)
            Function.Call(Hash.SET_PED_MOVE_RATE_OVERRIDE, player.Handle, _speedMult);
    }

    private void ApplySuperJump(Ped player)
    {
        if (_superJump)
            Function.Call(Hash.SET_SUPER_JUMP_THIS_FRAME, Game.Player.Handle);
        if (_megaJump && player.IsJumping)
            player.Velocity = new Vector3(player.Velocity.X, player.Velocity.Y, 25f);
    }

    private void ApplyNoclipMovement(Ped player)
    {
        if (!_noclip) return;
        Vector3 dir = GameplayCamera.Direction;
        if (Game.IsKeyPressed(Keys.W))
            player.Position += dir * _noclipSpeed * Game.LastFrameTime * 10f;
        if (Game.IsKeyPressed(Keys.S))
            player.Position -= dir * _noclipSpeed * Game.LastFrameTime * 10f;
        if (Game.IsKeyPressed(Keys.A))
            player.Position -= GameplayCamera.RightVector * _noclipSpeed * Game.LastFrameTime * 10f;
        if (Game.IsKeyPressed(Keys.D))
            player.Position += GameplayCamera.RightVector * _noclipSpeed * Game.LastFrameTime * 10f;
        if (Game.IsKeyPressed(Keys.Space))
            player.Position += Vector3.WorldUp * _noclipSpeed * Game.LastFrameTime * 10f;
        if (Game.IsKeyPressed(Keys.ControlKey))
            player.Position -= Vector3.WorldUp * _noclipSpeed * Game.LastFrameTime * 10f;
        player.Velocity = Vector3.Zero;
        Function.Call(Hash.SET_ENTITY_COLLISION, player.Handle, false, false);
    }

    private void ApplyAirbrake(Ped player)
    {
        if (!_airbrake || !player.IsInVehicle()) return;
        Vehicle v = player.CurrentVehicle;
        if (Game.IsKeyPressed(Keys.NumPad8))
            v.Velocity += GameplayCamera.Direction * _airbrakeSpeed * Game.LastFrameTime * 5f;
        if (Game.IsKeyPressed(Keys.NumPad2))
            v.Velocity -= GameplayCamera.Direction * _airbrakeSpeed * Game.LastFrameTime * 5f;
        if (Game.IsKeyPressed(Keys.NumPad4))
            v.Velocity -= GameplayCamera.RightVector * _airbrakeSpeed * Game.LastFrameTime * 5f;
        if (Game.IsKeyPressed(Keys.NumPad6))
            v.Velocity += GameplayCamera.RightVector * _airbrakeSpeed * Game.LastFrameTime * 5f;
        if (Game.IsKeyPressed(Keys.NumPad9))
            v.Velocity += Vector3.WorldUp * _airbrakeSpeed * Game.LastFrameTime * 5f;
        if (Game.IsKeyPressed(Keys.NumPad3))
            v.Velocity -= Vector3.WorldUp * _airbrakeSpeed * Game.LastFrameTime * 5f;
        if (Game.IsKeyPressed(Keys.NumPad5))
            v.Velocity = Vector3.Zero;
    }

    private void ApplyExplosiveAmmo(Ped player)
    {
        if (_explosiveAmmo)
            Function.Call(Hash.SET_EXPLOSIVE_AMMO_THIS_FRAME, Game.Player.Handle);
    }

    private void ApplyFireAmmo(Ped player)
    {
        if (_fireAmmo)
            Function.Call(Hash.SET_FIRE_AMMO_THIS_FRAME, Game.Player.Handle);
    }

    private void ApplyOneHitKill(Ped player)
    {
        if (!_oneHitKill) return;
        Ped[] peds = World.GetNearbyPeds(player, 50f);
        foreach (Ped p in peds)
        {
            if (p == null || !p.Exists() || p.IsPlayer) continue;
            if (p.IsBeingShootAt || p.Health < p.MaxHealth)
                p.Kill();
        }
    }

    private void ApplyVehicleGodMode(Ped player)
    {
        if (!_vehicleGodMode || !player.IsInVehicle()) return;
        Vehicle v = player.CurrentVehicle;
        Function.Call(Hash.SET_ENTITY_INVINCIBLE, v.Handle, true);
        Function.Call(Hash.SET_VEHICLE_ENGINE_HEALTH, v.Handle, 1000f);
        Function.Call(Hash.SET_VEHICLE_PETROL_TANK_HEALTH, v.Handle, 1000f);
    }

    private void ApplyVehicleBoost(Ped player)
    {
        if (!_vehicleBoost || !player.IsInVehicle()) return;
        Vehicle v = player.CurrentVehicle;
        if (Game.IsKeyPressed(Keys.ShiftKey))
            Function.Call(Hash.SET_VEHICLE_FORWARD_SPEED, v.Handle, 80f);
    }

    private void ApplyRainbowCar(Ped player, float dt)
    {
        if (!_rainbowCar || !player.IsInVehicle()) return;
        _rainbowHue = (_rainbowHue + 2) % 360;
        Color c = HsvToRgb(_rainbowHue, 1f, 1f);
        player.CurrentVehicle.PrimaryColor   = VehicleColor.BrushedSteel;
        player.CurrentVehicle.SecondaryColor = VehicleColor.BrushedSteel;
        Function.Call(Hash.SET_VEHICLE_CUSTOM_PRIMARY_COLOUR,
            player.CurrentVehicle.Handle, c.R, c.G, c.B);
        Function.Call(Hash.SET_VEHICLE_CUSTOM_SECONDARY_COLOUR,
            player.CurrentVehicle.Handle, c.R, c.G, c.B);
    }

    private void ApplyBeastMode(Ped player, float dt)
    {
        if (!_beastMode) return;
        Function.Call(Hash.SET_SUPER_JUMP_THIS_FRAME, Game.Player.Handle);
        Function.Call(Hash.SET_EXPLOSIVE_AMMO_THIS_FRAME, Game.Player.Handle);
        Function.Call(Hash.SET_FIRE_AMMO_THIS_FRAME, Game.Player.Handle);
        player.Health = player.MaxHealth;
        Function.Call(Hash.SET_ENTITY_INVINCIBLE, player.Handle, true);
        if (_beastTimer > 1f)
        {
            _beastTimer = 0f;
            Function.Call(Hash.SET_PLAYER_INVINCIBLE, Game.Player.Handle, true);
        }
    }

    private void ApplySuperPunch(Ped player)
    {
        if (!_superPunch) return;
        Ped[] peds = World.GetNearbyPeds(player, 3f);
        foreach (Ped p in peds)
        {
            if (p == null || !p.Exists() || p.IsPlayer) continue;
            if (player.IsInMeleeCombat)
                Function.Call(Hash.APPLY_DAMAGE_TO_PED, p.Handle, _punchDmg, true);
        }
    }

    private void ApplyNeverFallOff(Ped player)
    {
        if (_neverFallOff && player.IsOnVehicle())
            Function.Call(Hash.SET_PED_CAN_BE_KNOCKED_OFF_VEHICLE, player.Handle, 1);
    }

    private void ApplyKeepVehicle(Ped player)
    {
        if (!_keepVehicle || !player.IsInVehicle()) return;
        Function.Call(Hash.SET_VEHICLE_UNDRIVEABLE, player.CurrentVehicle.Handle, false);
    }
    #endregion

    #region Helper Methods
    private void DoFlashTeleport()
    {
        if (_flashTimer > 0f) return;
        Ped player = Game.Player.Character;
        if (player == null) return;
        Vector3 camDir = GameplayCamera.Direction;
        Vector3 target = player.Position + camDir * FlashRange;
        float groundZ  = target.Z;
        bool  found    = Function.Call<bool>(Hash.GET_GROUND_Z_FOR_3D_COORD,
            target.X, target.Y, target.Z + 10f, ref groundZ, false);
        if (found) target = new Vector3(target.X, target.Y, groundZ + 1f);
        player.Position = target;
        _flashTimer = FlashCooldown * Game.LastFrameTime;
        World.AddExplosion(player.Position, ExplosionType.Grenade, 0f, 0.1f, false, true);
        Notify("~b~FLASH");
    }

    private void TeleportToWaypoint()
    {
        Vector3 wp = World.GetWaypointPosition();
        if (wp == Vector3.Zero) { Notify("~r~Set waypoint first"); return; }
        Ped player = Game.Player.Character;
        float gz   = wp.Z;
        bool  ok   = Function.Call<bool>(Hash.GET_GROUND_Z_FOR_3D_COORD,
            wp.X, wp.Y, 1000f, ref gz, false);
        player.Position = new Vector3(wp.X, wp.Y, ok ? gz + 1f : wp.Z);
        Notify("~g~Teleported to waypoint");
    }

    private void TeleportSafe(Ped player, Vector3 pos)
    {
        float gz  = pos.Z;
        bool  ok  = Function.Call<bool>(Hash.GET_GROUND_Z_FOR_3D_COORD,
            pos.X, pos.Y, pos.Z + 50f, ref gz, false);
        player.Position = new Vector3(pos.X, pos.Y, ok ? gz + 1f : pos.Z);
        Notify("~g~Teleported");
    }

    private void SpawnVehicle(VehicleHash hash, string name)
    {
        Ped     player = Game.Player.Character;
        Vector3 pos    = player.Position + player.ForwardVector * 5f;
        pos.Z += 1f;
        Vehicle v = World.CreateVehicle(hash, pos, player.Heading);
        if (v == null || !v.Exists()) { Notify("~r~Spawn failed: " + name); return; }
        v.PlaceOnGround();
        player.SetIntoVehicle(v, VehicleSeat.Driver);
        if (_vehicleGodMode)
            Function.Call(Hash.SET_ENTITY_INVINCIBLE, v.Handle, true);
        Notify("~g~Spawned: " + name);
    }

    private void GiveAllWeapons(Ped player)
    {
        foreach (var w in _weapons)
            player.Weapons.Give(w.Hash, 999, false, true);
        player.Weapons.Give(WeaponHash.AssaultRifle, 999, true, true);
        Notify("~g~All weapons granted (" + _weapons.Count + ")");
    }

    private void MaxVehicleMods(Vehicle v)
    {
        Function.Call(Hash.SET_VEHICLE_MOD_KIT, v.Handle, 0);
        for (int i = 0; i < 50; i++)
        {
            int count = Function.Call<int>(Hash.GET_NUM_VEHICLE_MODS, v.Handle, i);
            if (count > 0)
                Function.Call(Hash.SET_VEHICLE_MOD, v.Handle, i, count - 1, true);
        }
        Function.Call(Hash.TOGGLE_VEHICLE_MOD, v.Handle, 18, true);
        Function.Call(Hash.TOGGLE_VEHICLE_MOD, v.Handle, 20, true);
        Function.Call(Hash.TOGGLE_VEHICLE_MOD, v.Handle, 22, true);
        Function.Call(Hash.SET_VEHICLE_TYRES_CAN_BURST, v.Handle, false);
        Function.Call(Hash.SET_VEHICLE_ENGINE_HEALTH, v.Handle, 1000f);
        v.Mods.WindowTint = VehicleWindowTint.PureBlack;
        Notify("~g~Vehicle maxed out");
    }

    private void ExplodeNearbyPeds(Ped player)
    {
        Ped[] peds = World.GetNearbyPeds(player, 50f);
        foreach (Ped p in peds)
        {
            if (p == null || !p.Exists() || p.IsPlayer) continue;
            World.AddExplosion(p.Position, ExplosionType.Grenade, 5f, 1f, true, false);
        }
        Notify("~r~Kaboom: " + peds.Length + " targets");
    }

    private void RagdollNearbyPeds(Ped player)
    {
        Ped[] peds = World.GetNearbyPeds(player, 50f);
        foreach (Ped p in peds)
        {
            if (p == null || !p.Exists() || p.IsPlayer) continue;
            Function.Call(Hash.SET_PED_TO_RAGDOLL, p.Handle, 3000, 3000, 0, false, false, false);
        }
        Notify("~y~Ragdolled " + peds.Length + " peds");
    }

    private void DeleteNearbyVehicles(Ped player)
    {
        Vehicle[] vehs = World.GetNearbyVehicles(player, 50f);
        int count = 0;
        foreach (Vehicle v in vehs)
        {
            if (v == null || !v.Exists()) continue;
            if (player.IsInVehicle() && v == player.CurrentVehicle) continue;
            Function.Call(Hash.DELETE_ENTITY, v.Handle);
            count++;
        }
        Notify("~r~Deleted " + count + " vehicles");
    }

    private void SpawnBodyguards(Ped player, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 pos = player.Position + new Vector3(i * 2f - 2f, -2f, 0f);
            Ped g = World.CreatePed(PedHash.Bodyguard01SMM, pos, player.Heading);
            if (g == null || !g.Exists()) continue;
            g.Weapons.Give(WeaponHash.AssaultRifle, 999, true, true);
            g.RelationshipGroup = player.RelationshipGroup;
            g.IsInvincible      = true;
            g.BlockPermanentEvents = false;
            Function.Call(Hash.SET_PED_AS_GROUP_MEMBER, g.Handle,
                Function.Call<int>(Hash.GET_PLAYER_GROUP, Game.Player.Handle));
        }
        Notify("~g~" + count + " bodyguards spawned");
    }

    private void RemoveAllNearbyPeds(Ped player)
    {
        Ped[] peds = World.GetNearbyPeds(player, 100f);
        int count  = 0;
        foreach (Ped p in peds)
        {
            if (p == null || !p.Exists() || p.IsPlayer) continue;
            Function.Call(Hash.DELETE_ENTITY, p.Handle);
            count++;
        }
        Notify("~r~Removed " + count + " peds");
    }

    private void KillNearbyPeds(Ped player)
    {
        Ped[] peds = World.GetNearbyPeds(player, 60f);
        foreach (Ped p in peds)
        {
            if (p == null || !p.Exists() || p.IsPlayer) continue;
            p.Kill();
        }
        Notify("~r~Killed nearby peds");
    }

    private void FreezeNearbyPeds(Ped player)
    {
        Ped[] peds = World.GetNearbyPeds(player, 60f);
        foreach (Ped p in peds)
        {
            if (p == null || !p.Exists() || p.IsPlayer) continue;
            Function.Call(Hash.FREEZE_ENTITY_POSITION, p.Handle, true);
        }
        Notify("~y~Froze nearby peds");
    }

    private void SuperGravityBomb(Ped player)
    {
        Vector3 center = player.Position;
        Ped[] peds = World.GetNearbyPeds(player, 80f);
        Vehicle[] vehs = World.GetNearbyVehicles(player, 80f);
        foreach (Ped p in peds)
        {
            if (p == null || !p.Exists() || p.IsPlayer) continue;
            Vector3 dir = (center - p.Position);
            dir.Normalize();
            p.ApplyForce(dir * 50f);
        }
        foreach (Vehicle v in vehs)
        {
            if (v == null || !v.Exists()) continue;
            if (player.IsInVehicle() && v == player.CurrentVehicle) continue;
            Vector3 dir = (center - v.Position);
            dir.Normalize();
            v.ApplyForce(dir * 80f);
        }
        World.AddExplosion(center, ExplosionType.Grenade, 10f, 2f, true, false);
        Notify("~r~GRAVITY BOMB");
    }

    private void NukeNearby(Ped player)
    {
        for (int i = 0; i < 10; i++)
        {
            float rx = (float)(new Random(i).NextDouble() * 60f - 30f);
            float ry = (float)(new Random(i * 2).NextDouble() * 60f - 30f);
            Vector3 pos = player.Position + new Vector3(rx, ry, 0f);
            World.AddExplosion(pos, ExplosionType.Rocket, 15f, 2f, true, false);
        }
        Notify("~r~NUKE");
    }

    private void DropMoneyBag(Ped player)
    {
        int model = Function.Call<int>(Hash.GET_HASH_KEY, "prop_money_bag_01");
        Function.Call(Hash.REQUEST_MODEL, model);
        int t = 0;
        while (!Function.Call<bool>(Hash.HAS_MODEL_LOADED, model) && t < 500)
        { Script.Wait(10); t++; }
        int obj = Function.Call<int>(Hash.CREATE_OBJECT, model,
            player.Position.X, player.Position.Y, player.Position.Z + 1f, true, true, true);
        Function.Call(Hash.SET_ENTITY_VELOCITY, obj, 0f, 0f, 5f);
        Function.Call(Hash.SET_MODEL_AS_NO_LONGER_NEEDED, model);
        Game.Player.Money += 50000;
        Notify("~g~Money bag dropped (+$50k)");
    }

    private void SummonRandomVehicles(Ped player)
    {
        Random rng = new Random();
        VehicleHash[] pool =
        {
            VehicleHash.Adder, VehicleHash.Lazer, VehicleHash.Rhino,
            VehicleHash.Buzzard, VehicleHash.T20, VehicleHash.Hydra,
            VehicleHash.Oppressor2, VehicleHash.Hunter, VehicleHash.B11,
            VehicleHash.Zentorno
        };
        for (int i = 0; i < 10; i++)
        {
            float ang = i * 36f * (float)(Math.PI / 180f);
            Vector3 pos = player.Position + new Vector3(
                (float)Math.Cos(ang) * 10f, (float)Math.Sin(ang) * 10f, 2f);
            VehicleHash h = pool[rng.Next(pool.Length)];
            Vehicle v = World.CreateVehicle(h, pos, (float)(rng.NextDouble() * 360f));
        }
        Notify("~g~10 random vehicles summoned");
    }

    private void SpawnArmy(Ped player)
    {
        PedHash[] soldiers =
        {
            PedHash.Marine01SMM, PedHash.Marine02SMM,
            PedHash.Soldier01SMM, PedHash.Soldier02SMM
        };
        Random rng = new Random();
        for (int i = 0; i < 8; i++)
        {
            float ang = i * 45f * (float)(Math.PI / 180f);
            Vector3 pos = player.Position + new Vector3(
                (float)Math.Cos(ang) * 8f, (float)Math.Sin(ang) * 8f, 0f);
            Ped s = World.CreatePed(soldiers[rng.Next(soldiers.Length)], pos, player.Heading);
            if (s == null || !s.Exists()) continue;
            s.Weapons.Give(WeaponHash.AssaultRifle, 999, true, true);
            s.RelationshipGroup = player.RelationshipGroup;
            Function.Call(Hash.SET_PED_AS_GROUP_MEMBER, s.Handle,
                Function.Call<int>(Hash.GET_PLAYER_GROUP, Game.Player.Handle));
        }
        Notify("~g~Army spawned");
    }

    private void SpawnSpikeTrap(Ped player)
    {
        int model = Function.Call<int>(Hash.GET_HASH_KEY, "prop_speedo_wheels");
        Function.Call(Hash.REQUEST_MODEL, model);
        int t = 0;
        while (!Function.Call<bool>(Hash.HAS_MODEL_LOADED, model) && t++ < 500)
            Script.Wait(10);
        for (int i = -2; i <= 2; i++)
        {
            Vector3 pos = player.Position + player.ForwardVector * 6f
                        + player.RightVector * (i * 1.2f);
            Function.Call<int>(Hash.CREATE_OBJECT, model,
                pos.X, pos.Y, pos.Z, true, true, false);
        }
        Function.Call(Hash.SET_MODEL_AS_NO_LONGER_NEEDED, model);
        Notify("~r~Spike trap laid");
    }

    private void ToggleNoclip()
    {
        Ped player = Game.Player.Character;
        _noclip = !_noclip;
        Function.Call(Hash.SET_ENTITY_COLLISION, player.Handle, !_noclip, false);
        Notify("Noclip: " + (_noclip ? "~g~ON" : "~r~OFF"));
    }

    private Color HsvToRgb(int h, float s, float v)
    {
        float hf = h / 60f;
        int   i  = (int)Math.Floor(hf);
        float f  = hf - i;
        float p  = v * (1f - s);
        float q  = v * (1f - s * f);
        float t  = v * (1f - s * (1f - f));
        float r, g, b;
        switch (i % 6)
        {
            case 0: r = v; g = t; b = p; break;
            case 1: r = q; g = v; b = p; break;
            case 2: r = p; g = v; b = t; break;
            case 3: r = p; g = q; b = v; break;
            case 4: r = t; g = p; b = v; break;
            default: r = v; g = p; b = q; break;
        }
        return Color.FromArgb((int)(r*255), (int)(g*255), (int)(b*255));
    }

    private void Notify(string msg)
    {
        UI.ShowSubtitle(msg, 2000);
    }
    #endregion

    #region Draw Menu
    private void DrawMenu()
    {
        List<string> entries = CurrentEntries();
        string title = GetMenuTitle();

        float y = MenuY;
        DrawRect(MenuX, y, MenuW, MenuItemH, Color.FromArgb(220, 0, 0, 0));
        DrawText(title, MenuX, y + 0.005f, 0.45f, Color.FromArgb(255, 255, 215, 0));

        for (int i = 0; i < entries.Count; i++)
        {
            float iy = MenuY + MenuItemH * (i + 1);
            bool  sel = i == _menuIndex;
            Color bg  = sel
                ? Color.FromArgb(220, 200, 20, 20)
                : Color.FromArgb(180, 10, 10, 10);
            DrawRect(MenuX, iy, MenuW, MenuItemH, bg);

            string label = entries[i];
            label = AppendState(label);
            DrawText(label, MenuX + 0.005f, iy + 0.005f,
                sel ? 0.38f : 0.35f,
                sel ? Color.White : Color.FromArgb(220, 220, 220, 220));
        }

        // Vehicle / weapon preview
        if (_currentMenu == 3)
        {
            string vInfo = _vehicles[_spawnVehIdx].Name + " [" + _vehicles[_spawnVehIdx].Cat + "]";
            DrawText("» " + vInfo, MenuX, MenuY + MenuItemH * (entries.Count + 1) + 0.005f,
                0.33f, Color.FromArgb(255, 100, 200, 100));
        }
        if (_currentMenu == 2)
        {
            string wInfo = _weapons[_spawnWeapIdx].Name + " [" + _weapons[_spawnWeapIdx].Cat + "]";
            DrawText("» " + wInfo, MenuX, MenuY + MenuItemH * (entries.Count + 1) + 0.005f,
                0.33f, Color.FromArgb(255, 100, 200, 255));
        }
    }

    private string GetMenuTitle()
    {
        switch (_currentMenu)
        {
            case 1: return "ZX │ PLAYER";
            case 2: return "ZX │ WEAPONS";
            case 3: return "ZX │ VEHICLES";
            case 4: return "ZX │ WORLD";
            case 5: return "ZX │ ABILITIES";
            case 6: return "ZX │ TELEPORT";
            case 7: return "ZX │ MISC";
            default: return "ZX TRAINER v2";
        }
    }

    private string AppendState(string label)
    {
        switch (label)
        {
            case "God Mode":                return label + (_godMode        ? " ~g~[ON]" : " ~r~[OFF]");
            case "No Wanted":               return label + (_noWanted       ? " ~g~[ON]" : " ~r~[OFF]");
            case "Invisible":               return label + (_invisible      ? " ~g~[ON]" : " ~r~[OFF]");
            case "No Ragdoll":              return label + (_noRagdoll      ? " ~g~[ON]" : " ~r~[OFF]");
            case "Never Fall Off Vehicle":  return label + (_neverFallOff   ? " ~g~[ON]" : " ~r~[OFF]");
            case "Super Jump":              return label + (_superJump      ? " ~g~[ON]" : " ~r~[OFF]");
            case "Mega Jump (10x)":         return label + (_megaJump       ? " ~g~[ON]" : " ~r~[OFF]");
            case "Super Punch":             return label + (_superPunch     ? " ~g~[ON]" : " ~r~[OFF]");
            case "Beast Mode":              return label + (_beastMode      ? " ~g~[ON]" : " ~r~[OFF]");
            case "Night Vision":            return label + (_nightVision    ? " ~g~[ON]" : " ~r~[OFF]");
            case "Thermal Vision":          return label + (_thermalVision  ? " ~g~[ON]" : " ~r~[OFF]");
            case "Infinite Ammo":           return label + (_infiniteAmmo   ? " ~g~[ON]" : " ~r~[OFF]");
            case "Explosive Ammo":          return label + (_explosiveAmmo  ? " ~g~[ON]" : " ~r~[OFF]");
            case "Fire Ammo":               return label + (_fireAmmo       ? " ~g~[ON]" : " ~r~[OFF]");
            case "One Hit Kill":            return label + (_oneHitKill     ? " ~g~[ON]" : " ~r~[OFF]");
            case "Vehicle God Mode":        return label + (_vehicleGodMode ? " ~g~[ON]" : " ~r~[OFF]");
            case "Vehicle Boost (Always On)":return label + (_vehicleBoost  ? " ~g~[ON]" : " ~r~[OFF]");
            case "Horn Boost":              return label + (_hornBoost      ? " ~g~[ON]" : " ~r~[OFF]");
            case "Rainbow Car":             return label + (_rainbowCar     ? " ~g~[ON]" : " ~r~[OFF]");
            case "No Collision":            return label + (_noCollision    ? " ~g~[ON]" : " ~r~[OFF]");
            case "Airbrake Mode":           return label + (_airbrake       ? " ~g~[ON]" : " ~r~[OFF]");
            case "Keep Vehicle On Death":   return label + (_keepVehicle    ? " ~g~[ON]" : " ~r~[OFF]");
            case "Flash Teleport (F)":      return label + (_flashMode      ? " ~g~[ON]" : " ~r~[OFF]");
            case "Super Speed":             return label + (_superSpeed     ? " ~g~[ON][x" + _speedMult.ToString("F1") + "]" : " ~r~[OFF]");
            case "Noclip Mode":             return label + (_noclip         ? " ~g~[ON]" : " ~r~[OFF]");
            case "Time Freeze":             return label + (_timeFreeze     ? " ~g~[ON]" : " ~r~[OFF]");
            case "Slow Motion":             return label + (_slowmo         ? " ~g~[ON]" : " ~r~[OFF]");
            case "Speed Mult +":            return "Speed Mult [" + _speedMult.ToString("F1") + "] ◄►";
            case "Noclip Speed +":          return "Noclip Speed [" + _noclipSpeed.ToString("F1") + "] ◄►";
            case "< Prev Vehicle":          return "◄ " + _vehicles[_spawnVehIdx].Name;
            case "> Next Vehicle":          return _vehicles[_spawnVehIdx].Name + " ►";
            case "< Prev Weapon":           return "◄ " + _weapons[_spawnWeapIdx].Name;
            case "> Next Weapon":           return _weapons[_spawnWeapIdx].Name + " ►";
            default: return label;
        }
    }

    private void DrawRect(float x, float y, float w, float h, Color c)
    {
        Function.Call(Hash.DRAW_RECT, x, y + h / 2f, w, h, c.R, c.G, c.B, c.A);
    }

    private void DrawText(string text, float x, float y, float scale, Color c)
    {
        Function.Call(Hash.SET_TEXT_FONT,       4);
        Function.Call(Hash.SET_TEXT_SCALE,      0f, scale);
        Function.Call(Hash.SET_TEXT_COLOUR,     c.R, c.G, c.B, c.A);
        Function.Call(Hash.SET_TEXT_WRAP,       x, x + MenuW);
        Function.Call(Hash.SET_TEXT_DROPSHADOW, 1, 0, 0, 0, 200);
        Function.Call(Hash.BEGIN_TEXT_COMMAND_DISPLAY_TEXT, "STRING");
        Function.Call(Hash.ADD_TEXT_COMPONENT_SUBSTRING_PLAYER_NAME, text);
        Function.Call(Hash.END_TEXT_COMMAND_DISPLAY_TEXT, x, y);
    }
    #endregion
}
