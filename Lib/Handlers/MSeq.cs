using System.Collections.Generic;
using Souvenir;

using static Souvenir.AnswerLayout;

public enum SMSeq
{
    [Question("What was the {1} obtained digit in {0}?", ThreeColumns6Answers, Arguments = [QandA.Ordinal], ArgumentGroupSize = 1)]
    [AnswerGenerator.Integers(1, 9)]
    Obtained
}

public partial class SouvenirModule
{
    [Handler("mSeq", "M-Seq", typeof(SMSeq), "tandyCake")]
    [ManualQuestion("What were the obtained digits?")]
    private IEnumerator<SouvenirInstruction> ProcessMSeq(ModuleData module)
    {
        var comp = GetComponent(module, "MSeqScript");
        yield return WaitForSolve;

        var obtainedDigits = GetArrayField<int>(comp, "obtainedDigits").Get(expectedLength: 3);

        yield return question(SMSeq.Obtained, args: [Ordinal(1)]).Answers(obtainedDigits[0].ToString());
        yield return question(SMSeq.Obtained, args: [Ordinal(2)]).Answers(obtainedDigits[1].ToString());
        yield return question(SMSeq.Obtained, args: [Ordinal(3)]).Answers(obtainedDigits[2].ToString());
    }
}
