// Reference stub for Assembly-CSharp.dll (used for offline compilation without game installed)
using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace KMod
{
    public class Mod
    {
    }

    public class UserMod2
    {
        public Mod mod { get; set; }
        public Harmony harmony { get; set; }
        public virtual void OnLoad(Harmony harmony) { }
    }
}

public class Localization
{
    public static void Initialize() { }
}

public static class STRINGS
{
    public static class WORLDS
    {
        public static class SANDSTONE_DEFAULT { public static LocString NAME = ""; public static LocString DESCRIPTION = ""; }
        public static class VANILLASANDSTONEDEFAULT { public static LocString NAME = ""; public static LocString DESCRIPTION = ""; }
        public static class TERRAMOONLET { public static LocString NAME = ""; public static LocString DESCRIPTION = ""; }
        public static class FOREST_DEFAULT { public static LocString NAME = ""; public static LocString DESCRIPTION = ""; }
        public static class VANILLAFORESTDEFAULT { public static LocString NAME = ""; public static LocString DESCRIPTION = ""; }
    }

    public static class SUBWORLDS
    {
        public static class SANDSTONE { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class FOREST { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class SWAMP { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class MARSH { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class JUNGLE { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class FROZEN { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class OIL { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class MAGMA { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class SPACE { public static LocString NAME = ""; public static LocString DESC = ""; }
    }

    public static class ELEMENTS
    {
        public static class DIRT { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class SANDSTONE { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class CLAY { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class ALGAE { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class CARBON { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class CUPRITE { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class COPPER { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class WATER { public static LocString NAME = ""; public static LocString DESC = ""; }
        public static class OXYGEN { public static LocString NAME = ""; public static LocString DESC = ""; }
    }

    public static class DUPLICANTS
    {
        public static class MODEL
        {
            public static class STANDARD
            {
                public static LocString NAME = "Duplicant";
                public static LocString NAME_ADJECTIVE = "Duplicant";
                public static LocString DESC = "";
            }
        }
    }

    public static class CREATURES
    {
        public static class SPECIES
        {
            public static class BASICSINGLEHARVESTPLANT
            {
                public static LocString NAME = "Mealwood";
                public static LocString DESC = "";
                public static LocString DOMESTICATEDDESC = "";
            }

            public static class SEEDS
            {
                public static class BASICSINGLEHARVESTPLANT
                {
                    public static LocString NAME = "Mealwood Seed";
                    public static LocString DESC = "";
                }
            }
        }
    }

    public static class ITEMS
    {
        public static class FOOD
        {
            public static class BASICPLANTFOOD
            {
                public static LocString NAME = "Meal Lice";
                public static LocString DESC = "";
            }
        }
    }

    public static class BUILDINGS
    {
        public static class PREFABS
        {
            public static class HEADQUARTERS { public static LocString NAME = "Printing Pod"; public static LocString DESC = ""; }
            public static class TILE { public static LocString NAME = "Tile"; public static LocString DESC = ""; }
            public static class FARMTILE { public static LocString NAME = "Farm Tile"; public static LocString DESC = ""; }
            public static class MESHTILE { public static LocString NAME = "Mesh Tile"; public static LocString DESC = ""; }
            public static class LADDER { public static LocString NAME = "Ladder"; public static LocString DESC = ""; }
            public static class DOOR { public static LocString NAME = "Pneumatic Door"; public static LocString DESC = ""; }
            public static class MANUALPRESSUREDOOR { public static LocString NAME = "Manual Airlock"; public static LocString DESC = ""; }
            public static class ALGAEHABITAT { public static LocString NAME = "Algae Terrarium"; public static LocString DESC = ""; }
            public static class MINERALDEOXIDIZER { public static LocString NAME = "Oxygen Diffuser"; public static LocString DESC = ""; }
            public static class GASVENT { public static LocString NAME = "Gas Vent"; public static LocString DESC = ""; }
            public static class MANUALGENERATOR { public static LocString NAME = "Manual Generator"; public static LocString DESC = ""; }
            public static class RATIONBOX { public static LocString NAME = "Ration Box"; public static LocString DESC = ""; }
            public static class STORAGELOCKER { public static LocString NAME = "Storage Bin"; public static LocString DESC = ""; }
            public static class BED { public static LocString NAME = "Cot"; public static LocString DESC = ""; }
            public static class OUTHOUSE { public static LocString NAME = "Outhouse"; public static LocString DESC = ""; }
            public static class WASHBASIN { public static LocString NAME = "Wash Basin"; public static LocString DESC = ""; }
            public static class RESEARCHCENTER { public static LocString NAME = "Research Station"; public static LocString DESC = ""; }
            public static class COOKINGSTATION { public static LocString NAME = "Microbe Musher"; public static LocString DESC = ""; }
            public static class GOURMETCOOKINGSTATION { public static LocString NAME = "Electric Grill"; public static LocString DESC = ""; }
            public static class DININGTABLE { public static LocString NAME = "Mess Table"; public static LocString DESC = ""; }
        }
    }
}

public class OxygenBreather : KMonoBehaviour
{
    public float O2toCO2conversion = 0.5f;
    public float ConsumptionRate { get; }
    protected override void OnSpawn() { }
}

public class WorkerBase : KMonoBehaviour { }

public class Workable : KMonoBehaviour
{
    public float workTime = 1f;
    public virtual float GetWorkTime() { return workTime; }
    public virtual float GetEfficiencyMultiplier(WorkerBase worker) { return 1f; }
    protected virtual void OnCompleteWork(WorkerBase worker) { }
}

public class Diggable : Workable
{
    public float GetApproximateDigTime() { return 1f; }
}

public class BuildingDef
{
    public float ExhaustKilowattsWhenActive;
    public float SelfHeatKilowattsWhenActive;
}

public class CookingStationConfig
{
    public virtual BuildingDef CreateBuildingDef() { return new BuildingDef(); }
}

public class GourmetCookingStationConfig
{
    public virtual BuildingDef CreateBuildingDef() { return new BuildingDef(); }
}

public class MinionStartingStats
{
    public string Name;
    private void GenerateStats(string a, string b, bool c, bool d) { }
}

public class MinionIdentity : KMonoBehaviour { }
public class Telepad : KMonoBehaviour { }

public class GameClock : KMonoBehaviour
{
    public int GetCycle() { return 0; }
    public void Render1000ms(float dt) { }
}

public static class Components
{
    public static List<MinionIdentity> LiveMinionIdentities = new List<MinionIdentity>();
    public static List<Telepad> Telepads = new List<Telepad>();
}

public enum NotificationType
{
    Good,
    Neutral
}

public class Notification
{
    public Notification(
        string title,
        NotificationType type,
        Func<List<Notification>, object, string> tooltip = null,
        object tooltip_data = null,
        bool expires = true) { }
}

public class Notifier : KMonoBehaviour
{
    public void Add(Notification notification) { }
}
