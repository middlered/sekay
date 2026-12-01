// Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview
namespace Sekai.MusicScoreMaker.Ingame.Views;

class BarLinePreview
{
    public BarLinePreview()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Dictionary<long, BarLinePreview.TimeSignatureInfo> BuildTimeSignatureMap(List<MusicScoreEventData> musicScoreEventDataArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x20 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x28 == 0) goto B36;
        // cmp w8, #3
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        goto B16;

    B15:

    B16:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x20 == 0) goto B37;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        System.String.Split(/* … */);
        if (x0 == 0) goto B41;
        // cmp w8, #2
        if (ArmCondition.NE) goto B27;
        System.Int32.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B43;
        System.Int32.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B25:
        System.Single.TryParse(/* … */);
        // fcmp s0, s8
        if ((w8 & (1UL << 0)) == 0) goto B27;
        // fcmp s0, s1
        goto B28;

    B27:

    B28:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp w24, #1
        // cmp w21, #1
        if (x0 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B32:
        if (x0 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B5;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        return Result();

    B36:
        UnresolvedCall();
        goto B44;

    B37:
        UnresolvedCall();
        goto B44;

    B38:
        UnresolvedCall();
        goto B44;

    B39:
        UnresolvedCall();
        goto B44;

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();

    B44:
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B35;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private int CalculateBarDisplayInterval(long startTicks, long endTicks, BarLinePreview.TimeSignatureInfo initialTimeSignature, List<long> sortedTimeSignatureTicks, Dictionary<long, BarLinePreview.TimeSignatureInfo> timeSignatureByTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp x24, #1
        if (ArmCondition.LT) goto B23;
        if (x23 == 0) goto B25;
        // cmp x8, #0
        if (x19 == 0) goto B25;
        // cmp w8, #1
        if (x22 == 0) goto B13;
        if (ArmCondition.LT) goto B18;
        goto B9;

    B8:
        // cmp w23, w8
        if (ArmCondition.GE) goto B18;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x8, x20
        if (ArmCondition.GT) goto B18;
        // cmp x8, x21
        if (ArmCondition.LE) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        // fcmp s0, s1
        // cmp x8, x25
        // cmp x8, #0
        goto B8;

    B13:
        if (ArmCondition.LT) goto B18;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x8, x20
        if (ArmCondition.GT) goto B18;
        // cmp x8, x21
        if (ArmCondition.GT) goto B25;
        // cmp w22, w8
        if (ArmCondition.LT) goto B15;

    B18:
        // cmp x8, x9
        if (ArmCondition.LO) goto B23;
        // fcmp s0, s1
        // cmp w8, #0x1f
        if (ArmCondition.LT) goto B23;

    B21:
        // cmp w10, #0x1e
        if (ArmCondition.GT) goto B21;
        goto B24;

    B23:

    B24:
        return Result();

    B25:
        UnresolvedCall();
    }

    private float CalculatePositionYFromTicks(long ticks, long startTicks, long endTicks, float height)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNormalizedPositionFromTicks(/* … */);
        return Result();
    }

    private bool CheckSkipBeatLines(long startTicks, long endTicks, BarLinePreview.TimeSignatureInfo initialTimeSignature, List<long> sortedTimeSignatureTicks, Dictionary<long, BarLinePreview.TimeSignatureInfo> timeSignatureByTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp x24, #1
        if (ArmCondition.LT) goto B9;
        if (x23 == 0) goto B38;
        // fcmp s0, s1
        // cmp x10, #1
        if (ArmCondition.LT) goto B14;
        // cmp w9, #8
        if (ArmCondition.LT) goto B10;
        // cmp w8, #5
        if (ArmCondition.LE) goto B10;
        if (w11 != 0) goto B10;
        goto B11;

    B9:
        goto B37;

    B10:
        // cmp w9, #5
        if (ArmCondition.LT) goto B12;

    B11:

    B12:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B14;

    B14:
        if (x19 == 0) goto B38;
        // cmp w8, #1
        if (x22 == 0) goto B31;
        if (ArmCondition.LT) goto B36;
        goto B19;

    B18:
        // cmp w23, w8
        if (ArmCondition.GE) goto B36;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x8, x20
        if (ArmCondition.GT) goto B36;
        // cmp x8, x21
        if (ArmCondition.LE) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B38;
        // fcmp s0, s1
        // cmp x10, #1
        if (ArmCondition.LT) goto B18;
        // cmp w9, #8
        if (ArmCondition.LT) goto B27;
        // cmp w8, #5
        if (ArmCondition.LE) goto B27;
        if (w11 != 0) goto B27;
        goto B28;

    B27:
        // cmp w9, #5
        if (ArmCondition.LT) goto B29;

    B28:

    B29:
        // fcmp s0, s8
        if (ArmCondition.LE) goto B18;
        goto B18;

    B31:
        if (ArmCondition.LT) goto B36;

    B33:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x8, x20
        if (ArmCondition.GT) goto B36;
        // cmp x8, x21
        if (ArmCondition.GT) goto B38;
        // cmp w22, w8
        if (ArmCondition.LT) goto B33;

    B36:
        // fcmp s0, s1

    B37:
        return Result();

    B38:
        UnresolvedCall();
    }

    private static bool CheckSkipQuantizeLines(long startTicks, long endTicks)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowQuantizeLines;
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowQuantizeLines;
        if (w0 == 0) goto B3;

    B6:
        if (w8 == 0) goto B9;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetQuantizeTicks(/* … */);
        // cmp x0, #1
        if (ArmCondition.LT) goto B10;

    B8:
        // cmp x8, #0x30
        return Result();

    B9:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetQuantizeTicks(/* … */);
        // cmp x0, #1
        if (ArmCondition.GE) goto B8;

    B10:
        return Result();
    }

    private void DisplayBarAndBeatLines(long startTicks, long endTicks, float height, List<MusicScoreEventData> musicScoreEventDataArray, bool showQuantizeLines = true, bool showBarNumbers = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w23 == 0) goto B4;
        MusicScoreMaker.Ingame.Views.BarLinePreview.CheckSkipQuantizeLines(/* … */);

    B4:
        MusicScoreMaker.Ingame.Views.BarLinePreview.BuildTimeSignatureMap(/* … */);
        if (x20 == 0) goto B68;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        goto B9;

    B8:

    B9:
        if (x28 == 0) goto B68;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B68;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B67;
        UnresolvedCall();
        goto B12;

    B20:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x0 == 0) goto B68;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        MusicScoreMaker.Ingame.Views.BarLinePreview.GetInitialBarState(/* … */);
        MusicScoreMaker.Ingame.Views.BarLinePreview.CheckSkipBeatLines(/* … */);
        MusicScoreMaker.Ingame.Views.BarLinePreview.CalculateBarDisplayInterval(/* … */);
        // cmp x28, x21
        if (ArmCondition.LE) goto B25;

    B24:
        MusicScoreMaker.Ingame.Views.BarLinePreview.HideUnusedLines(/* … */);
        return;

    B25:
        goto B28;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        // cmp x25, x21
        if (ArmCondition.GT) goto B24;

    B28:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 != 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B30:
        if (w8 == 0) goto B36;

    B31:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNormalizedPositionFromTicks(/* … */);
        // cmp w20, #2
        if (ArmCondition.GE) goto B37;
        if (w8 != 0) goto B39;
        goto B38;

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B36:
        UnresolvedCall();
        goto B31;

    B37:
        // cmp w8, #0
        if (w8 != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowBarLines;
        if ((w8 & (1UL << 0)) == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B41:
        if (w8 != 0) goto B46;

    B42:
        if (x8 != 0) goto B47;
        goto B68;

    B44:
        // cmp w9, #0
        MusicScoreMaker.Ingame.Views.BarLinePreview.DisplayBarLine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B45:
        MusicScoreMaker.Ingame.Views.BarLinePreview.DisplayBeatLinesForBar(/* … */);
        if (w8 == 0) goto B42;

    B46:
        MusicScoreMaker.Ingame.Views.BarLinePreview.DisplayQuantizeLinesForBar(/* … */);
        if (x8 == 0) goto B68;

    B47:
        // fcmp s0, s1
        // cmp x25, x28
        if (ArmCondition.LE) goto B24;
        if (x24 == 0) goto B68;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B50:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B55;
        goto B56;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B56;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x23, x28
        if (ArmCondition.GT) goto B58;
        // cmp x23, x25
        if (ArmCondition.LT) goto B50;

    B58:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        // cmp x23, x28
        if (ArmCondition.LE) goto B27;
        // cmp x23, x25
        if (ArmCondition.GE) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B62;

    B62:
        goto B27;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B27;
        UnresolvedCall();

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B77;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
    }

    private int DisplayBarLine(int index, float positionY, float alpha, int barNumber = -1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        // cmp w8, w19
        if (ArmCondition.LE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B9;

    B5:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();

    B9:
        if (x22 == 0) goto B18;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B16;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        if (x23 == 0) goto B18;
        CallIndirect(x9);
        CallIndirect(x9);

    B16:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        MusicScoreMaker.Ingame.Views.BarLinePreview.SetBarNumber(/* … */);
        return Result();

    B18:
        UnresolvedCall();
    }

    private int DisplayBeatLine(int index, float positionY, float alpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        // cmp w8, w19
        if (ArmCondition.LE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B9;

    B5:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B18;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B16;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        if (x21 == 0) goto B18;
        CallIndirect(x9);
        CallIndirect(x9);

    B16:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        return Result();

    B18:
        UnresolvedCall();
    }

    private int DisplayBeatLinesForBar(long barStartTicks, long startTicks, long endTicks, float height, BarLinePreview.TimeSignatureInfo timeSignature, int barLineIndex, int beatLineIndex, bool skipAdditionalBarLines = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowBeatLines;
        if (w0 != 0) goto B6;
        goto B30;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowBeatLines;
        if (w0 == 0) goto B30;

    B6:
        if (x20 == 0) goto B31;
        // cmp w28, #2
        if (ArmCondition.LT) goto B30;
        // fcmp s2, s13
        // fcmp s1, s0
        // fcmp s1, s2
        goto B12;

    B9:
        if (w8 == 0) goto B15;

    B10:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNormalizedPositionFromTicks(/* … */);
        MusicScoreMaker.Ingame.Views.BarLinePreview.DisplayBeatLine(/* … */);

    B11:
        // cmp w28, w25
        if (ArmCondition.EQ) goto B16;

    B12:
        // fcmp s0, s13
        // cmp x26, x22
        // ccmp x26, x21, #0, ge
        if (ArmCondition.GT) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        goto B9;

    B15:
        UnresolvedCall();
        goto B10;

    B16:
        // cmp w8, #6
        if (ArmCondition.LT) goto B30;
        if (w9 != 0) goto B30;
        // cmp w9, #8
        if (ArmCondition.LT) goto B30;
        // fcmp s1, s0
        // fcmp s1, s2
        goto B23;

    B20:
        if (w8 == 0) goto B29;

    B21:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNormalizedPositionFromTicks(/* … */);
        MusicScoreMaker.Ingame.Views.BarLinePreview.DisplayBeatLine(/* … */);

    B22:
        // cmp w25, w28
        if (ArmCondition.EQ) goto B30;

    B23:
        // cmp w8, #6
        // ccmp w9, #0, #0, ge
        if (ArmCondition.EQ) goto B25;
        goto B26;

    B25:
        // cmp w9, #7

    B26:
        // fcmp s0, s11
        // cmp x26, x22
        // ccmp x26, x21, #0, ge
        if (ArmCondition.GT) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        goto B20;

    B29:
        UnresolvedCall();
        goto B21;

    B30:
        return Result();

    B31:
        UnresolvedCall();
    }

    private int DisplayQuantizeLine(int index, float positionY, float alpha)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B22;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B6:
        if (x0 == 0) goto B23;
        // cmp w8, w19
        if (ArmCondition.LE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B13;

    B9:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B23;
        UnresolvedCall();

    B13:
        if (x21 == 0) goto B23;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B20;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B18:
        if (x20 == 0) goto B23;
        CallIndirect(x9);
        CallIndirect(x9);

    B20:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    private int DisplayQuantizeLinesForBar(long barStartTicks, long startTicks, long endTicks, float height, BarLinePreview.TimeSignatureInfo timeSignature, int quantizeLineIndex)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowQuantizeLines;
        // cmp w21, #0x2f
        if (ArmCondition.LE) goto B6;
        goto B33;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowQuantizeLines;
        // cmp w21, #0x2f
        if (ArmCondition.GT) goto B33;

    B6:
        if (w0 == 0) goto B33;
        if (x22 == 0) goto B34;
        // fcmp s0, s1
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetQuantizeTicks(/* … */);
        // cmp x0, #0
        // cmp x21, x26
        if (ArmCondition.LE) goto B33;
        // cmp x9, #0
        goto B14;

    B12:

    B13:
        // cmp x26, x21
        if (ArmCondition.GE) goto B33;

    B14:
        // cmp x26, x27
        if (ArmCondition.LT) goto B13;
        // cmp x26, x23
        if (ArmCondition.GT) goto B13;
        // cmp w23, #2
        if (ArmCondition.LT) goto B27;
        if (w8 == 0) goto B22;

    B19:
        // fcmp s0, s1
        // cmp x9, x25
        if (ArmCondition.LT) goto B12;
        // cmp w23, w8
        if (ArmCondition.NE) goto B19;
        goto B27;

    B22:

    B23:
        // fcmp s0, s1
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        // cmp x8, x25
        if (ArmCondition.LT) goto B12;
        // cmp w23, w19
        if (ArmCondition.NE) goto B23;

    B27:
        // cmp x26, x8
        if (ArmCondition.EQ) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNormalizedPositionFromTicks(/* … */);
        MusicScoreMaker.Ingame.Views.BarLinePreview.DisplayQuantizeLine(/* … */);
        // cmp w0, #0x2f
        if (ArmCondition.LE) goto B13;

    B33:
        return Result();

    B34:
        UnresolvedCall();
    }

    private static int EstimateBeatLinesPerBar(BarLinePreview.TimeSignatureInfo timeSignature)
    {
        if (x0 == 0) goto B6;
        // cmp w8, #5
        // ccmp w10, #0, #0, gt
        // ccmp w9, #8, #8, eq
        if (ArmCondition.GE) goto B4;
        // cmp w9, #5
        if (ArmCondition.GE) goto B5;
        return Result();

    B4:

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private long GetBarLengthTicks(BarLinePreview.TimeSignatureInfo timeSignature)
    {
        if (x1 == 0) goto B2;
        // fcmp s0, s1
        return Result();

    B2:
        UnresolvedCall();
    }

    private void GetInitialBarState(long startTicks, List<long> sortedTimeSignatureTicks, Dictionary<long, BarLinePreview.TimeSignatureInfo> timeSignatureByTicks, out BarLinePreview.TimeSignatureInfo currentTimeSignature, out long currentBarStartTicks, out int barNumber)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x8, x21
        if (ArmCondition.GT) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        // fcmp s0, s1
        // cmp x8, #1
        if (ArmCondition.LT) goto B9;

    B9:
        if (x23 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B5;
        goto B15;

    B12:
        if (x8 == 0) goto B20;
        // fcmp s0, s1
        goto B18;

    B14:

    B15:
        if (x8 == 0) goto B20;
        // fcmp s0, s1
        // cmp x8, #1
        if (ArmCondition.LT) goto B19;

    B18:

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void HideUnusedLines(int barLineCount, int beatLineCount, int quantizeLineCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;

    B4:
        // cmp w23, w8
        if (ArmCondition.GE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B4;
        goto B26;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);

    B12:
        if (x0 == 0) goto B26;
        // cmp w22, w8
        if (ArmCondition.LT) goto B9;
        goto B18;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);

    B18:
        if (x0 == 0) goto B26;
        // cmp w21, w8
        if (ArmCondition.LT) goto B15;
        if (x0 == 0) goto B26;

    B22:
        // cmp w19, w8
        if (ArmCondition.GE) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B22;

    B26:
        UnresolvedCall();

    B27:
        return;
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>);

    B4:
        UnresolvedCall();
    }

    private void OnUpdateBarLinePreview(UpdateBarLinePreviewEvent arg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent>(/* … */);
        if (x21 == 0) goto B10;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreStartTicksEvent>(/* … */);
        if (x21 == 0) goto B10;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent>(/* … */);
        if (x22 == 0) goto B10;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        // fcmp s0, s1
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B9;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.rect;
        MusicScoreMaker.Ingame.Views.BarLinePreview.DisplayBarAndBeatLines(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void SetBarNumber(int index, float positionY, int barNumber)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmn w19, #1
        if (ArmCondition.EQ) goto B9;
        if (w8 == 0) goto B8;
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowBarLines;
        if (w0 == 0) goto B9;

    B5:
        if (x0 == 0) goto B33;
        // cmp w8, w21
        if (ArmCondition.LE) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B22;

    B8:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowBarLines;
        if (w0 != 0) goto B5;

    B9:
        if (x0 == 0) goto B33;
        // cmp w8, w21
        if (ArmCondition.LE) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B32;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        goto B31;

    B18:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();

    B22:
        if (x21 == 0) goto B33;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.RectTransform.anchoredPosition;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B33;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        System.Int32.ToString(/* … */);
        CallIndirect(x9);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B27;
        CallIndirect(x9);

    B27:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;

    B31:
        UnityEngine.GameObject.SetActive(/* … */);

    B32:
        return;

    B33:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 != 0) goto B4;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void UpdateView(float scale, long startTicks, long endTicks, List<MusicScoreEventData> musicScoreEventDataArray, bool showQuantizeLines = true, bool showBarNumbers = true)
    {
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B3;
        if (x0 == 0) goto B4;
        _ = UnityEngine.RectTransform.rect;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview.DisplayBarAndBeatLines);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

}
