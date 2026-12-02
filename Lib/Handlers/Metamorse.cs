using System.Collections.Generic;
using System.Linq;
using Souvenir;

using static Souvenir.AnswerLayout;

public enum SMetamorse
{
    [Question("Which letter was transmitted, but not the solution, in {0}?", ThreeColumns6Answers)]
    [AnswerGenerator.Strings("A-Z")]
    TransmittedLetter
}

public partial class SouvenirModule
{
    [Handler("metamorse", "Metamorse", typeof(SMetamorse), "Espik")]
    [ManualQuestion("What were the transmitted letters?")]
    private IEnumerator<SouvenirInstruction> ProcessMetamorse(ModuleData module)
    {
        var comp = GetComponent(module, "MetamorseScript");
        var fldTransmittedLetters = GetField<string>(comp, "transmittedMessage");

        yield return WaitForSolve;

        var solutionLetter = GetField<char>(comp, "solution").Get();
        var transmittedLetters = fldTransmittedLetters.Get().ToCharArray().Except([solutionLetter]).Select(x => x.ToString()).ToArray();

        yield return question(SMetamorse.TransmittedLetter).Answers(transmittedLetters, preferredWrong: [solutionLetter.ToString()]);
    }
}
