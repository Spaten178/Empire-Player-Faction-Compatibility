using System;
using System.Collections;
using System.Reflection;
using RimWorld;
using Verse;

namespace EmpirePlayerFactionCompatibility
{
    [StaticConstructorOnStartup]
    public static class EmpireCompatibility
    {
        private const string ModName =
            "Empire Player Faction Compatibility";

        private const string Version = "1.0.0";

        private const string Prefix =
            "[" + ModName + " v" + Version + "]";

        static EmpireCompatibility()
        {
            Initialize();
        }

        private static void Initialize()
        {
            try
            {
                FactionDef empire =
                    DefDatabase<FactionDef>.GetNamedSilentFail("Empire");

                if (empire == null)
                {
                    Log.Error(Prefix + " Empire FactionDef not found.");
                    return;
                }

                const BindingFlags flags =
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic;

                FieldInfo playerField =
                    typeof(FactionDef).GetField("isPlayer", flags);

                FieldInfo whitelistField =
                    typeof(FactionDef).GetField(
                        "permanentEnemyToEveryoneExcept",
                        flags
                    );

                if (playerField == null)
                {
                    Log.Error(
                        Prefix + " FactionDef.isPlayer was not found."
                    );
                    return;
                }

                if (whitelistField == null)
                {
                    Log.Error(
                        Prefix +
                        " FactionDef.permanentEnemyToEveryoneExcept was not found."
                    );
                    return;
                }

                IList whitelist =
                    whitelistField.GetValue(empire) as IList;

                if (whitelist == null)
                {
                    whitelist =
                        Activator.CreateInstance(
                            whitelistField.FieldType
                        ) as IList;

                    if (whitelist == null)
                    {
                        Log.Error(
                            Prefix +
                            " Could not create the Empire diplomacy whitelist."
                        );
                        return;
                    }

                    whitelistField.SetValue(empire, whitelist);
                }

                int added = 0;

                foreach (
                    FactionDef factionDef
                    in DefDatabase<FactionDef>.AllDefsListForReading
                )
                {
                    if (factionDef == null || factionDef == empire)
                    {
                        continue;
                    }

                    object value = playerField.GetValue(factionDef);
                    bool isPlayer =
                        value is bool && (bool)value;

                    if (!isPlayer || whitelist.Contains(factionDef))
                    {
                        continue;
                    }

                    whitelist.Add(factionDef);
                    added++;

                    Log.Message(
                        Prefix +
                        " Added player faction '" +
                        factionDef.defName +
                        "' to the Empire diplomacy whitelist."
                    );
                }

                Log.Message(
                    Prefix +
                    " Initialization complete. Added " +
                    added +
                    " custom player faction(s) to the Empire whitelist."
                );
            }
            catch (Exception exception)
            {
                Log.Error(
                    Prefix +
                    " Failed safely:\n" +
                    exception
                );
            }
        }
    }
}