using System;
using System.Collections.Generic;
using System.Linq;
using Souvenir;
using static Souvenir.AnswerLayout;

public enum SBarcodeCipher
{
    [Question("What was the screen number in {0}?", TwoColumns4Answers)]
    [AnswerGenerator.Integers(0, 999999, "000000")]
    ScreenNumber,

    [Question("What was the edgework represented by the {1} barcode in {0}?", OneColumn4Answers, "SERIAL NUMBER", "BATTERIES", "BATTERY HOLDERS", "PORTS", "PORT PLATES", "LIT INDICATORS", "UNLIT INDICATORS", "INDICATORS", Arguments = [QandA.Ordinal], ArgumentGroupSize = 1, TranslateAnswers = true)]
    BarcodeEdgework
}

public partial class SouvenirModule
{
    [Handler("BarcodeCipherModule", "Barcode Cipher", typeof(SBarcodeCipher), "Brawlboxgaming")]
    [ManualQuestion("What was the screen number?")]
    [ManualQuestion("What was the edgework represented by each barcode?")]
    private IEnumerator<SouvenirInstruction> ProcessBarcodeCipher(ModuleData module)
    {
        var comp = GetComponent(module, "BarcodeCipherScript");

        var edgeworkInfos = GetField<Array>(comp, "edgework").Get();
        var fldName = GetField<string>(edgeworkInfos.GetValue(0), "Name", isPublic: true);
        var barcodes = new[] { fldName.GetFrom(edgeworkInfos.GetValue(0)), fldName.GetFrom(edgeworkInfos.GetValue(1)), fldName.GetFrom(edgeworkInfos.GetValue(2)) };
        var fldScreenNumber = GetField<string>(comp, "screenNumber").Get(validator: str => str.Length != 6 ? "expected length 6" : str.Any(ch => ch is < '0' or > '9') ? "expected digits 0–9" : null);

        yield return WaitForSolve;
        yield return question(SBarcodeCipher.ScreenNumber).Answers(fldScreenNumber);
        for (var i = 0; i < 3; i++)
            yield return question(SBarcodeCipher.BarcodeEdgework, args: [Ordinal(i + 1)]).Answers(barcodes[i]);
    }
}
