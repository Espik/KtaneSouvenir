using System.Collections.Generic;
using System.Linq;
using Souvenir;

using static Souvenir.AnswerLayout;

public enum SMetapuzzle
{
    [Question("Which of these words appeared when you solved a sub-puzzle in {0}?", OneColumn4Answers, ExampleAnswers = ["HEADED", "DEICING", "USURPING", "FAIRTRADE", "OUTRUNNING", "CARAMELISED", "SELFLESSNESS"])]
    ReceivedWord
}

public partial class SouvenirModule
{
    [Handler("metapuzzle", "Metapuzzle", typeof(SMetapuzzle), "Espik")]
    [ManualQuestion("What words appeared when solving the sub-puzzles?")]
    private IEnumerator<SouvenirInstruction> ProcessMetapuzzle(ModuleData module)
    {
        var comp = GetComponent(module, "metapuzzleScript");
        yield return WaitForSolve;

        var feederAnswers = GetArrayField<string>(comp, "feederAnswers").Get(expectedLength: 7);
        var solvedPuzzles = GetArrayField<bool>(comp, "solvedPuzzles").Get(expectedLength: 7);
        var shownPuzzleIndex = GetIntField(comp, "shownPuzzle").Get();

        var receivedWords = new List<string>();
        for (var i = 0; i < solvedPuzzles.Length; i++)
            if (solvedPuzzles[i] && i != shownPuzzleIndex)
                receivedWords.Add(feederAnswers[i]);

        if (receivedWords.Count == 0) // Only possible with logfile solve
            yield return legitimatelyNoQuestion(module, "The module was solved without receiving any words, or the only received word is still displayed on the module.");

        var extractMethod = GetIntField(comp, "extractionMethod").Get();

        var wordsType = extractMethod switch
        {
            1 => comp.GetType().Assembly.GetType("DoubleLetterWordList") ?? throw new AbandonModuleException("I cannot find the DoubleLetterWordList type."),
            2 => comp.GetType().Assembly.GetType("TripleLetterWordList") ?? throw new AbandonModuleException("I cannot find the TripleLetterWordList type."),
            6 or 7 => comp.GetType().Assembly.GetType("SandwichWordList") ?? throw new AbandonModuleException("I cannot find the SandwichWordList type."),
            _ => comp.GetType().Assembly.GetType("MainWordList") ?? throw new AbandonModuleException("I cannot find the MainWordList type."),
        };

        var wordList = extractMethod switch
        {
            6 => GetStaticField<string[]>(wordsType, "aMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "bMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "cMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "dMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "eMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "fMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "gMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "hMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "iMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "jMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "kMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "lMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "mMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "nMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "oMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "pMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "qMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "rMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "sMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "tMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "uMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "vMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "wMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "xMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "yMeat", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "zMeat", isPublic: true).Get()))))))))))))))))))))))))).ToArray(),
            7 => GetStaticField<string[]>(wordsType, "aCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "bCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "cCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "dCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "eCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "fCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "gCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "hCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "iCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "jCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "kCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "lCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "mCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "nCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "oCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "pCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "rCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "sCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "tCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "uCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "vCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "wCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "yCrust", isPublic: true).Get().Concat(GetStaticField<string[]>(wordsType, "zCrust", isPublic: true).Get()))))))))))))))))))))))).ToArray(),
            _ => GetStaticField<string[]>(wordsType, "List", isPublic: true).Get(),
        }; // NOTE: "qCrust" and "xCrust" are not present

        var validWords = Enumerable.Range(0, wordList.Length).Select(ix => wordList[ix]).Except([feederAnswers[shownPuzzleIndex]]).ToArray();
        yield return question(SMetapuzzle.ReceivedWord).Answers(receivedWords.ToArray(), preferredWrong: validWords);
    }
}
