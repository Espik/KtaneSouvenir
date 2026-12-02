using System.Collections.Generic;
using System.Linq;
using Souvenir;

using static Souvenir.AnswerLayout;

public enum SPuzzleIdentification
{
    [Question("What was the {1} puzzle number in {0}?", ThreeColumns6Answers, ExampleAnswers = ["001", "002", "003", "004", "005", "006"], Arguments = [QandA.Ordinal], ArgumentGroupSize = 1)]
    [AnswerGenerator.Integers(1, 185, 1, "000")]
    Num,

    [Question("What music played for the {1} puzzle in {0}?", TwoColumns4Answers, AnswerType = InfoType.Audio, ForeignAudioID = "GSPuzzleIdentification", Arguments = [QandA.Ordinal], ArgumentGroupSize = 1)]
    Music
}

public partial class SouvenirModule
{
    [Handler("GSPuzzleIdentification", "Puzzle Identification", typeof(SPuzzleIdentification), "GhostSalt")]
    [ManualQuestion("What music played for each puzzle?")]
    [ManualQuestion("What was the number of each puzzle?")]
    private IEnumerator<SouvenirInstruction> ProcessPuzzleIdentification(ModuleData module)
    {
        var comp = GetComponent(module, "PuzzleIdentificationScript");
        yield return WaitForSolve;

        // Grabs the first two puzzle numbers and their games of origin
        var puzzlesOneAndTwo = GetArrayField<int>(comp, "ChosenPuzzles").Get();
        // Grabs the third puzzle number
        var puzzleThree = GetField<int>(comp, "ChosenPuzzle").Get();
        // Grabs the third game of origin
        var gameThree = GetField<int>(comp, "ChosenGame").Get();

        var songNames = GetField<string[]>(comp, "PuzzleMusicNames").Get();
        var gameMusic = songNames.Select(name => Sounds.GetForeignClip("GSPuzzleIdentification", name)).ToArray();

        yield return question(SPuzzleIdentification.Num, args: [Ordinal(1)]).Answers((puzzlesOneAndTwo[0] + 1).ToString("000"));
        yield return question(SPuzzleIdentification.Num, args: [Ordinal(2)]).Answers((puzzlesOneAndTwo[1] + 1).ToString("000"));
        yield return question(SPuzzleIdentification.Num, args: [Ordinal(3)]).Answers((puzzleThree + 1).ToString("000"));
        yield return question(SPuzzleIdentification.Music, args: [Ordinal(1)]).Answers(gameMusic[puzzlesOneAndTwo[2]], all: gameMusic);
        yield return question(SPuzzleIdentification.Music, args: [Ordinal(2)]).Answers(gameMusic[puzzlesOneAndTwo[3]], all: gameMusic);
        yield return question(SPuzzleIdentification.Music, args: [Ordinal(3)]).Answers(gameMusic[gameThree], all: gameMusic);
    }
}
