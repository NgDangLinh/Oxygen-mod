// Reference stub for Assembly-CSharp.dll (used for offline compilation without game installed)
using UnityEngine;

public class Localization
{
    public static void Initialize() { }
}

public static class Strings
{
    public static void Add(params string[] value) { }
    public static string Get(string key) { return key; }
}

public static class STRINGS
{
    public static class DUPLICANTS
    {
        public static class MODELS
        {
            public static class STANDARD
            {
                public static LocString NAME = "Duplicant";
                public static LocString PLURAL_STRING = "Duplicants";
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
            public static class ALGAETERRARIUM
            {
                public static LocString NAME = "Algae Terrarium";
                public static LocString DESC = "";
                public static LocString EFFECT = "";
            }

            public static class MANUALGENERATOR
            {
                public static LocString NAME = "Manual Generator";
                public static LocString DESC = "";
                public static LocString EFFECT = "";
            }

            public static class RATIONBOX
            {
                public static LocString NAME = "Ration Box";
                public static LocString DESC = "";
                public static LocString EFFECT = "";
            }

            public static class BED
            {
                public static LocString NAME = "Cot";
                public static LocString DESC = "";
                public static LocString EFFECT = "";
            }
        }
    }
}

namespace TUNING
{
    public class DUPLICANTSTATS
    {
        public static class STANDARD
        {
            public static class BaseStats
            {
                public static float OXYGEN_USED_PER_SECOND = 0.1f;
            }
        }
    }
}

public class OxygenBreather : KMonoBehaviour
{
    public float O2toCO2conversion = 0.5f;
    public float consumptionRate = 0.1f;
    protected override void OnSpawn() { }
}

public class Workable : KMonoBehaviour
{
    protected float workTime = 1f;
    public virtual float GetWorkTime() { return workTime; }
}

public class Diggable : Workable
{
    public static float GetApproximateDigTime(int cell) { return 1f; }
}

public class ColonyAchievement
{
}

public class Db
{
    public static Db Get() { return null; }
}
