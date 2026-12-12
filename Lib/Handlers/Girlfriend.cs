using System.Collections.Generic;
using Souvenir;
using UnityEngine;
using static Souvenir.AnswerLayout;

public enum SGirlfriend
{
    [Question("Which song clip played in {0}?", TwoColumns4Answers, AnswerType = InfoType.Audio, ForeignAudioID = "Girlfriend", AudioSizeMultiplier = 16)]
    Song
}

public partial class SouvenirModule
{
    [Handler("Girlfriend", "Girlfriend", typeof(SGirlfriend), "Hawker")]
    [ManualQuestion("Which song clip played?")]
    private IEnumerator<SouvenirInstruction> ProcessGirlfriend(ModuleData module)
    {
        var comp = GetComponent(module, "Girlfriend");
        yield return WaitForSolve;

        var songClips = GetArrayField<AudioClip>(comp, "clips").Get(expectedLength: 8);
        var answerIndex = GetIntField(comp, "answerIndex").Get(min: 0, max: songClips.Length - 1);
        yield return question(SGirlfriend.Song).Answers(songClips[answerIndex], all: songClips);
    }
}
