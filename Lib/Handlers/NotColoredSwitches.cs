using System.Collections.Generic;
using System.Linq;
using Souvenir;

using static Souvenir.AnswerLayout;

public enum SNotColoredSwitches
{
    [Question("What letter was displayed when the {1} switch was flipped up in {0}?", ThreeColumns6Answers, Arguments = [QandA.Ordinal], ArgumentGroupSize = 1)]
    [AnswerGenerator.Strings('A', 'Z')]
    Letters
}

public partial class SouvenirModule
{
    [Handler("NotColoredSwitchesModule", "Not Colored Switches", typeof(SNotColoredSwitches), "Espik")]
    [ManualQuestion("What letters were displayed when flipping the switches up?")]
    private IEnumerator<SouvenirInstruction> ProcessNotColoredSwitches(ModuleData module)
    {
        var comp = GetComponent(module, "NotColoredSwitchesScript");
        yield return WaitForSolve;

        var alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var letters = GetArrayField<int>(comp, "_otherCipheredLetters").Get(expectedLength: 5).Select(x => alphabet[x].ToString()).ToArray();

        for (var i = 0; i < letters.Length; i++)
            yield return question(SNotColoredSwitches.Letters, args: [Ordinal(i + 1)]).Answers(letters[i], preferredWrong: letters);
    }
}
