using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace GiveMoneyMod
{
    [BepInPlugin("com.votrenom.givemoney", "GiveMoneyMod", "1.0.0")]
    public class MoneyModPlugin : BaseUnityPlugin
    {
        private readonly Harmony harmony = new Harmony("com.votrenom.givemoney");

        internal static ManualLogSource ModLogger;

        void Awake()
        {
            ModLogger = Logger;

            ModLogger.LogInfo("Le mod 'Give Money' se réveille !");

            harmony.PatchAll(typeof(MoneyModPlugin));

            ModLogger.LogInfo("Patch Harmony appliqué !");
        }

        [HarmonyPatch(typeof(Terminal), "ParsePlayerSentence")]
        [HarmonyPrefix]
        static bool InterceptTerminalInput(Terminal __instance)
        {
            ModLogger.LogInfo("--- InterceptTerminalInput (Prefix) a été appelé ---");

            string fullText = __instance.screenText.text;

            string[] lines = fullText.Split('\n');
            string lastLine = "";

            for (int i = lines.Length - 1; i >= 0; i--)
            {
                if (!string.IsNullOrWhiteSpace(lines[i]))
                {
                    lastLine = lines[i];
                    break;
                }
            }

            ModLogger.LogInfo($"Dernière ligne détectée: [{lastLine}]");

            string trimmedText = lastLine.Trim();
            if (trimmedText.StartsWith(">"))
            {
                trimmedText = trimmedText.Substring(1).Trim();
            }

            ModLogger.LogInfo($"Ligne nettoyée pour vérification: [{trimmedText}]");

            if (trimmedText.ToLower().StartsWith("givemoney"))
            {
                ModLogger.LogInfo("Commande 'givemoney' détectée !");

                string[] args = trimmedText.Split(' ');
                ModLogger.LogInfo($"Arguments trouvés ({args.Length}): {string.Join(", ", args)}");

                if (args.Length >= 2 && int.TryParse(args[1], out int amount))
                {
                    ModLogger.LogInfo($"Succès du parsing ! Montant à ajouter : {amount}");
                    ModLogger.LogInfo($"Crédits actuels (avant) : {__instance.groupCredits}");

                    __instance.groupCredits += amount;

                    ModLogger.LogInfo($"Crédits nouveaux (après) : {__instance.groupCredits}");
                    return false; 
                }
                else
                {
                    ModLogger.LogWarning("Échec du parsing (args.Length < 2 ou int.TryParse a échoué).");
                    return false;
                }
            }

            ModLogger.LogInfo("Ce n'était pas 'givemoney', on laisse le jeu continuer.");
            return true; 
        }
    }
}
    