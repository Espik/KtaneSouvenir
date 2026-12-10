using System.Collections.Generic;
using System.Linq;
using Souvenir;
using UnityEngine;
using static Souvenir.AnswerLayout;

public enum SSignLanguage
{
    [Question("Which letter was displayed in {0}?", ThreeColumns6Answers, AnswerType = InfoType.Sprites)]
    Letters
}

public partial class SouvenirModule
{
    [Handler("signLanguage", "Sign Language", typeof(SSignLanguage), "Espik")]
    [ManualQuestion("What letters were displayed?")]
    private IEnumerator<SouvenirInstruction> ProcessSignLanguage(ModuleData module)
    {
        var comp = GetComponent(module, "SignLanguageAlphabetScript");
        yield return WaitForSolve;

        var allSigns = GetArrayField<Sprite>(comp, "Signs", isPublic: true).Get(expectedLength: 26).TranslateSprites(1400).ToArray();
        var alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var letters = GetArrayField<char>(comp, "caesaredWord").Get(expectedLength: 7).Select(x => allSigns[alphabet.IndexOf(x.ToString())]).ToArray();

        yield return question(SSignLanguage.Letters).Answers(letters, all: allSigns);

        // Disables buttons
        var arrowButtons = GetArrayField<KMSelectable>(comp, "Arrows", isPublic: true).Get(expectedLength: 2);

        foreach (KMSelectable button in arrowButtons)
        {
            button.OnInteract = delegate
            {
                Audio.PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.ButtonPress, module.Module.transform);
                button.AddInteractionPunch(0.2f);
                return false;
            };
        }
    }
}
