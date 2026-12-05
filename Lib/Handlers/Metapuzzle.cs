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
    private static Dictionary<int, string[]> _metaPuzzle_WordLists = [];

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

        if (!_metaPuzzle_WordLists.TryGetValue(extractMethod, out var wordList))
        {
            var wordsType = extractMethod switch
            {
                1 => comp.GetType().Assembly.GetType("DoubleLetterWordList") ?? throw new AbandonModuleException("I cannot find the DoubleLetterWordList type."),
                2 => comp.GetType().Assembly.GetType("TripleLetterWordList") ?? throw new AbandonModuleException("I cannot find the TripleLetterWordList type."),
                6 or 7 => comp.GetType().Assembly.GetType("SandwichWordList") ?? throw new AbandonModuleException("I cannot find the SandwichWordList type."),
                _ => comp.GetType().Assembly.GetType("MainWordList") ?? throw new AbandonModuleException("I cannot find the MainWordList type."),
            };

            _metaPuzzle_WordLists[extractMethod] = wordList = extractMethod switch
            {
                6 => "abcdefghijklmnopqrstuvwxyz"
                    .Select(ltr => GetStaticField<string[]>(wordsType, $"{ltr}Meat", isPublic: true))
                    .Aggregate(Enumerable.Empty<string>(), (p, n) => p.Concat(n.Get()))
                    .ToArray(),
                7 => "abcdefghijklmnoprstuvwyz" // NOTE: omitting q and x
                    .Select(ltr => GetStaticField<string[]>(wordsType, $"{ltr}Crust", isPublic: true))
                    .Aggregate(Enumerable.Empty<string>(), (p, n) => p.Concat(n.Get()))
                    .ToArray(),
                _ => GetStaticField<string[]>(wordsType, "List", isPublic: true).Get(),
            };
        }

        var validWords = Enumerable.Range(0, wordList.Length).Select(ix => wordList[ix]).Except([feederAnswers[shownPuzzleIndex]]).ToArray();
        yield return question(SMetapuzzle.ReceivedWord).Answers(receivedWords.ToArray(), preferredWrong: validWords);
    }
}
