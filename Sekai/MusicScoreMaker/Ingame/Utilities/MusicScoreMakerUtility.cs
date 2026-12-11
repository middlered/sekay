// Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility
namespace Sekai.MusicScoreMaker.Ingame.Utilities;

class MusicScoreMakerUtility
{
    static MusicScoreMakerUtility()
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
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetMusicScoreTicksMaxEvent>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetFocusTicksEvent>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreStartTicksEvent>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public static void AddEditedTick(long ticks)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void AddEditedTicks(IEnumerable<long> ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B39;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B29;

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x19 == 0) goto B41;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x0 == 0) goto B40;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x19 != 0) goto B11;

    B29:
        UnresolvedCall();
        goto B42;

    B30:
        if (x20 == 0) goto B38;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);

    B38:
        if (x19 != 0) goto B43;

    B39:
        return;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B31;
        goto B38;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ApplyNoteTicksDeltaWithConnectionConstraint(MusicScoreMakerData MusicScoreMakerData, ref long ticks, MusicScoreNoteBase musicScoreNoteBase, SelectedTargetOperation operation)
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
        if (x21 == 0) goto B53;
        if (x24 == 0) goto B47;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        if (x0 == 0) goto B47;
        // cmp w8, #2
        if (ArmCondition.GE) goto B9;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(/* … */);
        goto B29;

    B9:
        if (x26 == 0) goto B47;
        // cmp w8, #1
        if (x23 == 0) goto B20;
        if (ArmCondition.LT) goto B40;
        goto B14;

    B13:
        // cmp w27, w8
        if (ArmCondition.GE) goto B17;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B47;
        // cmp x8, x25
        goto B13;

    B17:
        if (x24 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.GE) goto B42;
        goto B24;

    B20:
        if (ArmCondition.GE) goto B54;
        if (x24 == 0) goto B47;
        // cmp w8, #0
        if (ArmCondition.GT) goto B55;

    B24:
        // cmp x25, x8
        if (ArmCondition.EQ) goto B28;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(/* … */);

    B28:

    B29:
        if (x20 == 0) goto B47;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.IsSingle;
        if ((w0 & (1UL << 0)) != 0) goto B52;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetAdjacentUnselectedNoteWithSkipCount(/* … */);
        if (x0 == 0) goto B52;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        if (x21 == 0) goto B52;
        // cmp x21, #1
        if (ArmCondition.LT) goto B48;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        System.Math.Min(/* … */);
        goto B51;

    B40:
        if (x24 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B42:
        goto B45;

    B43:
        // cmp x8, x25

    B44:
        // cmp w26, w8
        if (ArmCondition.GE) goto B24;

    B45:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B44;
        if (x8 != 0) goto B43;

    B47:
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        System.Math.Max(/* … */);

    B51:

    B52:

    B53:
        return;

    B54:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B55:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    public static void BeginFloatTicksScope(long startTicksL, long endTicksL, float scale, long focusTicks)
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B3:
        if (w8 == 0) goto B16;

    B4:
        if (x8 == 0) goto B17;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp d9, d10
        if (w8 == 0) goto B18;
        // fcmp d9, d10
        if (ArmCondition.LS) goto B19;

    B11:
        if (w8 != 0) goto B22;
        goto B21;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B16:
        UnresolvedCall();
        if (x8 != 0) goto B5;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        // fcmp d9, d10
        if (ArmCondition.HI) goto B11;

    B19:
        if (w9 == 0) goto B23;
        if (w8 != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        return;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B22;
        goto B21;
    }

    private static void BuildTimeSignatureDictionary(List<MusicScoreEventData> eventDataList, out List<MusicScoreEventData> timeSignatureEvents, out Dictionary<long, ValueTuple<int, int>> timeSignatureByTicks)
    {
        // Generated implementations: 1, 44 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        // cmp w8, #3
        // cmp w23, w8
        if (ArmCondition.LT) goto B5;
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B34;
        // cmp w8, #3
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.TryParseTimeSignature(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B10;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        if (w8 == 0) goto B29;
        if (x20 == 0) goto B30;

    B27:
        if (x19 == 0) goto B33;

    B28:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        return;

    B29:
        UnresolvedCall();
        if (x20 != 0) goto B27;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B28;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        goto B37;

    B35:
        UnresolvedCall();
        goto B37;

    B36:
        UnresolvedCall();

    B37:
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ValueTuple<long, int, long, int> CalcAreaTicksLane(RectTransform notesPreviewRect, PointerEventData pointerEventData, bool quantize = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimelineFocusDiff(/* … */);
        if (x23 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimelineFocusDiff(/* … */);
        if (x23 == 0) goto B18;

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B8:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        if (x21 == 0) goto B18;

    B9:
        _ = UnityEngine.RectTransform.rect;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToTicks(/* … */);
        _ = UnityEngine.RectTransform.rect;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        // fcmp s10, #0.0
        if (ArmCondition.LT) goto B19;
        // fcmp s10, #0.0
        if (ArmCondition.MI) goto B22;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        goto B23;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B17:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        if (x21 != 0) goto B9;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        // fcmp s0, s1
        goto B23;

    B22:

    B23:
        _ = UnityEngine.RectTransform.rect;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToTicks(/* … */);
        _ = UnityEngine.RectTransform.rect;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B31;
        // fcmp s8, #0.0
        if (ArmCondition.MI) goto B36;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B35;
        goto B34;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        // fcmp s0, s1
        if (w8 != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        // cmp w27, w8
        // cmp w27, #0
        // cmp w24, w8
        // cmp w24, #0
        // cmp x23, x22
        // cmp w9, w8
        // cmp x20, #0
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B36:
        if (w8 != 0) goto B35;
        goto B34;
    }

    public static long CalcEventOperation(MusicScoreMakerData MusicScoreMakerData, long ticks, int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B12;

    B7:
        if (x8 == 0) goto B12;
        if (w9 == 0) goto B13;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B10:
        if (w8 == 0) goto B15;

    B11:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreTicksMax(/* … */);
        // cmp x8, x19
        // cmp x19, #0

    B12:
        return Result();

    B13:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B15:
        UnresolvedCall();
        goto B11;

    B16:
        UnresolvedCall();
    }

    public static Vector2 CalcLocalPoint(PointerEventData eventData, Vector2 position, RectTransform rectTransform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.EventSystems.PointerEventData.pressEventCamera;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int CalcMoveLane(float deltaX, float rectWidth)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B7;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B10;
        goto B9;

    B7:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B11;

    B9:
        // tst x8, #1
        goto B12;

    B10:
        goto B12;

    B11:

    B12:
        // fcmp s0, s1
        return Result();
    }

    public static long CalcMoveTicksByDeltaY(float deltaY, float height, long startTicks, long endTicks, bool quantize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s0, s1
        if (w8 == 0) goto B7;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetQuantizeTicks(/* … */);
        if (w19 == 0) goto B8;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.QuantizeTicks);

    B7:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetQuantizeTicks(/* … */);
        if (w19 != 0) goto B4;

    B8:
        return Result();
    }

    public static float CalcMusicScoreEventPreviewPositionX(MusicScoreEventData data, Vector2 parentSizeDelta)
    {
        if (x0 == 0) goto B4;
        // cmp w8, #3
        if (ArmCondition.HI) goto B3;

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public static float CalcNormalizedPositionFromTicks(long startTicks, long endTicks, long ticks)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w9, #1
        if (ArmCondition.NE) goto B20;

    B6:
        if (w9 == 0) goto B9;
        // cmp x9, x20
        if (ArmCondition.EQ) goto B10;
        goto B20;

    B9:
        UnresolvedCall();
        // cmp x9, x20
        if (ArmCondition.NE) goto B20;

    B10:
        if (w9 == 0) goto B13;
        // cmp x9, x21
        if (ArmCondition.EQ) goto B14;
        goto B20;

    B13:
        UnresolvedCall();
        // cmp x9, x21
        if (ArmCondition.NE) goto B20;

    B14:
        if (w9 == 0) goto B19;
        // fcmp d0, #0.0
        if (ArmCondition.LE) goto B20;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        return Result();

    B19:
        UnresolvedCall();
        // fcmp d0, #0.0
        if (ArmCondition.GT) goto B16;

    B20:
        // cmp x8, #1
        if (ArmCondition.LT) goto B22;
        return Result();

    B22:
        return Result();
    }

    public static void CalcNoteOperation(MusicScoreMakerData MusicScoreMakerData, ref long ticks, ref int laneStart, ref int laneEnd, MusicScoreNoteBase musicScoreNoteBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B25;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B25;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B24;
        if (x8 == 0) goto B12;
        if (x24 == 0) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneStart(/* … */);

    B11:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneEnd(/* … */);
        goto B24;

    B12:
        if (x24 == 0) goto B24;
        // cmp w8, #2
        if (ArmCondition.LO) goto B18;
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #3
        if (ArmCondition.NE) goto B26;
        if (w9 != 0) goto B11;
        UnresolvedCall();
        goto B11;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneStart(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneEnd(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ApplyNoteTicksDeltaWithConnectionConstraint(/* … */);
        goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneStart(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static long CalcPressTicks(PointerEventData pointerEventData, RectTransform notesViewRectTransform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B7:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        if (x19 == 0) goto B11;

    B8:
        _ = UnityEngine.RectTransform.rect;
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToTicks);

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        if (x19 != 0) goto B8;

    B11:
        UnresolvedCall();
    }

    public static ValueTuple<long, int> CalcPressTicksAndLane(PointerEventData pointerEventData, RectTransform notesPreviewRect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B7:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        if (x19 == 0) goto B17;

    B8:
        _ = UnityEngine.RectTransform.rect;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToTicks(/* … */);
        _ = UnityEngine.RectTransform.rect;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B18;
        // fcmp s8, #0.0
        if (ArmCondition.MI) goto B21;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        goto B22;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B16:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        if (x19 != 0) goto B8;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s0, s1
        goto B22;

    B21:

    B22:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public static ValueTuple<float, float> CalcPreviewCenterXAndWidth(float laneStart, float laneEnd, float parentWidth, Vector2 parentPosition)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B5:
        if (w8 == 0) goto B12;

    B6:
        goto B14;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        // fcmp s0, s11
        // fcmp s11, #0.0
        // fcmp s2, s10
        // fcmp s10, #0.0
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public static ValueTuple<float, float> CalcPreviewCenterXAndWidth(int laneStart, int laneEnd, float parentWidth)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneStart(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneEnd(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public static float CalcPreviewPositionYFromTicks(long startTicks, long endTicks, Vector2 parentSizeDelta, Vector2 parentPosition, long ticks)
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

    public static float CalcScrollDiffTicksToPreviewY(RectTransform notesPreviewRect)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimelineFocusDiff(/* … */);
        if (x0 == 0) goto B10;

    B3:
        if (w8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreScale(/* … */);
        if (x19 == 0) goto B14;

    B7:
        // fcmp s0, s3
        _ = UnityEngine.RectTransform.rect;
        return Result();

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimelineFocusDiff(/* … */);
        if (x0 != 0) goto B3;

    B10:
        return Result();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreScale(/* … */);
        if (x19 != 0) goto B7;

    B14:
        UnresolvedCall();
    }

    public static ValueTuple<float, float> CalcSkipNoteLane(NoteBase noteBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.<>c__DisplayClass53_0>(/* … */);
        if (x21 == 0) goto B39;
        UnresolvedCall();
        if (x8 == 0) goto B39;
        if (x20 == 0) goto B39;
        // cmp w10, w9
        if (ArmCondition.LO) goto B40;
        // cmp x8, x1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmp w0, #1
        if (ArmCondition.MI) goto B16;
        goto B11;

    B10:
        // cmp w23, #0
        if (ArmCondition.LE) goto B16;

    B11:
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B39;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        CallIndirect(x9);
        // cmp w0, #0xc
        if (ArmCondition.EQ) goto B10;
        goto B17;

    B16:

    B17:
        if (x0 == 0) goto B39;
        goto B20;

    B19:
        if (x0 == 0) goto B39;

    B20:
        // cmp w22, w8
        if (ArmCondition.GE) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B39;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        CallIndirect(x9);
        // cmp w0, #0xc
        if (ArmCondition.EQ) goto B19;
        goto B26;

    B25:

    B26:
        if (x8 == 0) goto B39;
        if (x21 == 0) goto B39;
        if (x23 == 0) goto B39;
        if (w8 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B35;
        // cmp w8, #2
        if (ArmCondition.NE) goto B41;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.Easing.Quad.EaseIn(/* … */);
        goto B38;

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.Easing.Quad.EaseOut(/* … */);

    B38:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ValueTuple<long, float, float> CalcSkipNoteLane(MusicScoreNoteBase targetNote, MusicScoreNoteBase prevNote, MusicScoreNoteBase nextNote, MusicScoreMakerData MusicScoreMakerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B26;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNoteOperation(/* … */);
        if (x22 == 0) goto B26;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNoteOperation(/* … */);
        if (x21 == 0) goto B26;
        if (x20 == 0) goto B26;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        if (x0 == 0) goto B26;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B13;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ApplyNoteTicksDeltaWithConnectionConstraint(/* … */);

    B13:
        if (ArmCondition.NE) goto B15;
        goto B25;

    B15:
        if (w8 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #2
        if (ArmCondition.NE) goto B27;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.Easing.Quad.EaseIn(/* … */);
        goto B24;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.Easing.Quad.EaseOut(/* … */);

    B24:

    B25:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ValueTuple<int, int> CalcSkipNoteLaneForMusicScoreNoteBase(MusicScoreNoteBase note, Dictionary<int, MusicScoreNoteBase> noteIdCache, List<MusicScoreNoteBase> connectedNotesBuffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B64;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        if (x20 == 0) goto B64;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B64;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B12;
        // cmp w22, w8
        if (ArmCondition.LT) goto B6;

    B9:

    B10:

    B11:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B12:
        if (w22 == 0) goto B19;
        goto B15;

    B14:
        // cmp w25, #1
        if (ArmCondition.LE) goto B19;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B64;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        // cmp w8, #0xc
        if (ArmCondition.EQ) goto B14;
        goto B21;

    B19:
        goto B21;

    B20:

    B21:
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B64;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        // cmp w8, #0xc
        if (ArmCondition.EQ) goto B20;
        if (x22 == 0) goto B9;
        if (ArmCondition.NE) goto B28;
        goto B10;

    B28:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B33;
        // cmp w8, #2
        if (ArmCondition.NE) goto B37;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.Easing.Quad.EaseIn(/* … */);
        goto B36;

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        CP.Easing.Quad.EaseOut(/* … */);

    B36:

    B37:
        if ((w8 & (1UL << 0)) == 0) goto B42;
        if (w8 == 0) goto B43;

    B39:
        UnresolvedCall();
        // fcmp s10, #0.0
        if (ArmCondition.GE) goto B44;

    B40:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B47;
        goto B46;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B43:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s10, #0.0
        if (ArmCondition.LT) goto B40;

    B44:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B48;

    B46:
        // tst x8, #1
        goto B49;

    B47:
        goto B49;

    B48:

    B49:
        // fcmp d0, d1
        if ((w8 & (1UL << 0)) == 0) goto B54;
        if (w8 == 0) goto B55;

    B51:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B56;

    B52:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B59;
        goto B58;

    B54:
        UnresolvedCall();
        if (w8 != 0) goto B51;

    B55:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.LT) goto B52;

    B56:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B60;

    B58:
        // tst x8, #1
        goto B61;

    B59:
        goto B61;

    B60:

    B61:
        // fcmp d0, d1
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneStart(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneEnd(/* … */);
        goto B11;

    B64:
        UnresolvedCall();
    }

    public static int CalcTapPositionToLane(Vector2 tapPosition, Vector2 sizeDelta)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B7;
        // fcmp s8, #0.0
        if (ArmCondition.MI) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        return Result();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s1
        return Result();

    B10:
        return Result();
    }

    public static long CalcTapPositionToTicks(Vector2 tapPosition, long startTicks, long endTicks, Vector2 sizeDelta, bool quantize = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (ArmCondition.LE) goto B8;
        // fcmp s0, s1
        if (w20 == 0) goto B7;
        if (w8 == 0) goto B9;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetQuantizeTicks(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B6:
        // cmp w20, #1
        if (ArmCondition.GE) goto B11;

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetQuantizeTicks(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B10:
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.LT) goto B7;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SnapToBarStartPhysical(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.QuantizeTicks(/* … */);
        return Result();
    }

    private static void CalcTime(List<MusicScoreInfo> scoreInfoList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w8, #2
        if (ArmCondition.LT) goto B7;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B6;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public static void CalculateBarAndProgressFromTicks(long ticks, out int bar, out float barProgress, MusicScoreMakerData musicScoreMakerData)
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
        if (x22 == 0) goto B24;
        if (x0 == 0) goto B24;
        // cmp w8, #0
        if (ArmCondition.LE) goto B24;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.BuildTimeSignatureDictionary(/* … */);
        if (x0 == 0) goto B47;
        if (w8 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B44;
        // cmp x8, x20
        if (ArmCondition.GT) goto B37;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s0, s1
        // cmp x8, #1
        if (ArmCondition.LT) goto B22;

    B22:
        if (x0 == 0) goto B45;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        goto B10;

    B24:
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B26:
        if (w8 == 0) goto B36;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogError(/* … */);

    B32:

    B33:
        return;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B36:
        UnresolvedCall();
        goto B27;

    B37:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        // fcmp s0, s1
        // cmp x8, #1
        if (ArmCondition.LT) goto B42;
        goto B43;

    B42:

    B43:
        goto B33;

    B44:
        UnresolvedCall();
        goto B46;

    B45:
        UnresolvedCall();

    B46:

    B47:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B38;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static long CalculateBarStartTicksWithTimeSignature(long targetTicks, List<MusicScoreEventData> timeSignatureEvents, Dictionary<long, ValueTuple<int, int>> timeSignatureByTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateBarStartTicksWithTimeSignature(/* … */);
        return Result();
    }

    private static long CalculateBarStartTicksWithTimeSignature(long targetTicks, List<MusicScoreEventData> timeSignatureEvents, Dictionary<long, ValueTuple<int, int>> timeSignatureByTicks, out int numerator, out int denominator, out int barNumber)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B25;
        // cmp x8, x20
        if (ArmCondition.GT) goto B19;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        // fcmp s0, s1
        // cmp x8, #1
        if (ArmCondition.LT) goto B16;

    B16:
        if (x24 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B4;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        // fcmp s0, s1
        // cmp x8, #0
        if (ArmCondition.LE) goto B24;

    B24:
        return Result();

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:

    B28:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B20;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static float CalculateNoteYScale(float currentMusicScoreScale)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x8 != 0) goto B10;
        goto B25;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B25;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B12:
        if (x8 != 0) goto B16;
        goto B25;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B15:
        UnresolvedCall();
        if (x8 == 0) goto B25;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if (w8 == 0) goto B24;

    B18:
        if (x8 == 0) goto B25;

    B19:
        // fcmp s9, s8
        if (ArmCondition.GT) goto B22;
        // fcmp s10, s8
        if (ArmCondition.LS) goto B22;
        // fcmp s1, s2
        // fcmp s1, #0.0

    B22:
        return Result();

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B24:
        UnresolvedCall();
        if (x8 != 0) goto B19;

    B25:
        UnresolvedCall();
    }

    public static long CalculateQuantizeTicks(int division)
    {
        // cmp w8, #1
        if (ArmCondition.LT) goto B2;

    B2:
        return Result();
    }

    public static long CalculateSnapQuantizedTicks(long deltaTicks, long baseTicks)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetQuantizeTicks(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        // cmp w20, #1
        if (ArmCondition.GE) goto B8;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetQuantizeTicks(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.LT) goto B4;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SnapToBarStartPhysical(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.QuantizeTicks(/* … */);
        return Result();
    }

    public static long CalculateTicksFromBarAndProgress(int bar, float barProgress, List<MusicScoreEventData> eventDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if (w8 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgressInternal);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B12;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B15;
        goto B14;

    B12:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B16;

    B14:
        // tst x8, #1
        goto B17;

    B15:
        goto B17;

    B16:

    B17:
        // fcmp d0, d1
        return Result();
    }

    public static long CalculateTicksFromBarAndProgress(int bar, float barProgress, MusicScoreEventData[] eventDatas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgressInternal);
    }

    public static long CalculateTicksFromBarAndProgress(int bar, float barProgress, MusicScoreInfo[] infos)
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

    B2:
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B18;
        if (x21 == 0) goto B19;

    B6:
        if (x20 == 0) goto B22;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgressSorted);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B15;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B23;
        goto B17;

    B15:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B24;

    B17:
        // tst x8, #1
        goto B25;

    B18:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B7;

    B22:
        UnresolvedCall();

    B23:
        goto B25;

    B24:

    B25:
        // fcmp d0, d1
        return Result();
    }

    private static long CalculateTicksFromBarAndProgressInternal(int bar, float barProgress, MusicScoreEventData[] eventDatas)
    {
        // Generated implementations: 1, 44 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        if (x21 == 0) goto B22;
        goto B8;

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B26;

    B8:
        if (x1 == 0) goto B90;
        // cmp w9, #3
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        goto B7;

    B11:
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B16;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B19;
        goto B18;

    B16:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B20;

    B18:
        // tst x8, #1
        goto B21;

    B19:
        goto B21;

    B20:

    B21:
        // fcmp d0, d1
        goto B89;

    B22:

    B23:
        if (x10 == 0) goto B90;
        // cmp w10, #3
        if (ArmCondition.EQ) goto B90;
        // cmp w9, w8
        if (ArmCondition.LT) goto B23;

    B26:
        if (x21 == 0) goto B90;
        if (w8 == 0) goto B31;
        if (w8 == 0) goto B33;
        if (x20 != 0) goto B37;
        goto B34;

    B31:
        if (w8 != 0) goto B13;
        goto B12;

    B33:
        UnresolvedCall();
        if (x20 != 0) goto B37;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B91;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.TryParseTimeSignature(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B93;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B38;

    B50:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B51:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B57;
        goto B58;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B58;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        // fcmp s0, s1
        // cmp x27, #1
        if (ArmCondition.LT) goto B67;
        if (x24 == 0) goto B94;
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        System.Math.Min(/* … */);
        // cmp w8, #1
        // cmp w21, w19
        if (ArmCondition.GT) goto B71;
        if (x20 != 0) goto B69;
        goto B92;

    B67:
        if (x24 == 0) goto B95;
        if (x20 == 0) goto B92;

    B69:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        goto B52;

    B70:

    B71:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B72:
        // cmp w19, #1
        if (ArmCondition.LT) goto B76;
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        // fcmp s0, s1

    B76:
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        // fcmp s10, s0
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B83;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B86;
        goto B85;

    B83:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B87;

    B85:
        // tst x8, #1
        goto B88;

    B86:
        goto B88;

    B87:

    B88:
        // fcmp d0, d1

    B89:
        return Result();

    B90:
        UnresolvedCall();

    B91:
        UnresolvedCall();
        goto B96;

    B92:
        UnresolvedCall();
        goto B96;

    B93:
        UnresolvedCall();
        goto B96;

    B94:
        UnresolvedCall();
        goto B96;

    B95:
        UnresolvedCall();

    B96:
        goto B111;
        goto B111;
        goto B111;
        goto B116;
        goto B111;
        goto B111;
        goto B116;
        goto B112;
        goto B111;
        goto B110;
        goto B116;
        goto B116;
        goto B116;
        goto B116;

    B110:

    B111:

    B112:
        // cmp w1, #1
        if (ArmCondition.NE) goto B115;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B72;
        UnresolvedCall();

    B115:
        UnresolvedCall();
        goto B120;

    B116:
        // cmp w1, #1
        if (ArmCondition.NE) goto B119;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B51;
        UnresolvedCall();

    B119:
        UnresolvedCall();

    B120:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static long CalculateTicksFromBarAndProgressSorted(int bar, float barProgress, List<MusicScoreInfo> sortedInfos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        if (w8 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        goto B7;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B14;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Math.Min(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        // fcmp s0, s1

    B11:
        // cmp w22, w19
        if (ArmCondition.GT) goto B14;
        if (ArmCondition.NE) goto B6;
        // fcmp s12, s8
        if (ArmCondition.LE) goto B6;

    B14:
        goto B24;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B20;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B32;
        goto B22;

    B20:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B33;

    B22:
        // tst x8, #1
        goto B34;

    B23:

    B24:
        // fcmp s0, s1
        // cmp w8, #1
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B29;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B35;
        goto B31;

    B29:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B36;

    B31:
        // tst x8, #1
        goto B37;

    B32:
        goto B34;

    B33:

    B34:
        // fcmp d0, d1
        goto B38;

    B35:
        goto B37;

    B36:

    B37:
        // fcmp d0, d1

    B38:
        return Result();
    }

    public static bool CanCopySelectedNotes(List<int> selectedNoteIdList, Dictionary<int, MusicScoreNoteBase> noteIdCache)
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

    B2:
        if (x19 == 0) goto B19;
        if (w8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        if (x20 == 0) goto B30;
        if (x21 == 0) goto B20;
        goto B9;

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B27;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B29;
        // cmn w8, #1
        if (ArmCondition.NE) goto B13;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B8;

    B13:
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B28;
        // cmp w23, w8
        if (ArmCondition.LT) goto B15;
        goto B8;

    B19:
        goto B28;

    B20:
        goto B22;

    B21:
        // cmp w21, w8
        if (ArmCondition.GE) goto B27;

    B22:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B21;
        if (x0 == 0) goto B29;
        // cmn w8, #1
        if (ArmCondition.NE) goto B26;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B21;

    B26:
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        UnresolvedCall();

    B27:
        // cmp w8, #0

    B28:
        return Result();

    B29:
        UnresolvedCall();

    B30:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    public static bool CanPlaceConnectionNoteAtTicks(MusicScoreMakerData data, long ticks, float lane, int parentNoteId = -1)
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
        if (x20 == 0) goto B29;
        if (x8 == 0) goto B29;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetParentLongNoteChainIds(/* … */);
        // fcmp s8, s0
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w8, w9
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B35;
        goto B12;

    B10:

    B11:
        if (x0 == 0) goto B35;

    B12:
        // cmp w24, w8
        if (ArmCondition.GE) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B11;
        // cmp x8, x19
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B34;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B32;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // cmp w20, w8
        // cmp w20, #0
        // cmp w10, w8
        // cmp w10, #0
        // cmp w8, w9
        // cmp w8, w9
        // ccmp w10, w8, #8, le
        if (ArmCondition.LT) goto B10;
        // cmn w8, #1
        if (ArmCondition.NE) goto B23;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B11;

    B23:
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        if (x23 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B26:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B35;
        // cmp x9, x27
        // cmp x9, x19
        // tst w11, w10
        // cmp x9, x26
        // tst w12, w10
        // cmp w25, w8
        if (ArmCondition.LT) goto B26;
        goto B11;

    B29:
        goto B34;

    B30:
        if (x21 == 0) goto B33;
        // cmp x8, #1
        if (ArmCondition.GE) goto B33;

    B32:
        goto B34;

    B33:
        // cmp x28, #0
        // ccmp x8, #0, #0, ne

    B34:
        return Result();

    B35:
        UnresolvedCall();
    }

    public static bool CanPlaceNoteAtTicks(MusicScoreMakerData data, long ticks, int excludeNoteId = -1, int parentNoteId = -1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        if (x0 == 0) goto B10;
        // cmn w22, #1
        if (ArmCondition.EQ) goto B22;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetParentLongNoteChainIds(/* … */);
        if (x0 == 0) goto B32;
        if (x22 == 0) goto B22;
        goto B15;

    B10:

    B11:
        return Result();

    B12:
        if (w8 == 0) goto B14;

    B13:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B14:
        if (x0 == 0) goto B32;

    B15:
        // cmp w23, w8
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B14;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B14;
        // cmp x8, x20
        if (ArmCondition.NE) goto B14;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.IsConnectedFirst;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B12;
        // cmn w8, #1
        if (w8 != 0) goto B13;
        goto B14;

    B22:
        goto B25;

    B23:
        if (w8 != 0) goto B31;

    B24:
        if (x0 == 0) goto B32;

    B25:
        // cmp w22, w8
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B24;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B24;
        // cmp x8, x20
        if (ArmCondition.NE) goto B24;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.IsConnectedFirst;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B23;
        // cmn w8, #1
        if (w8 == 0) goto B24;

    B31:
        goto B11;

    B32:
        UnresolvedCall();
    }

    public static float ClampLaneEnd(float laneEnd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s0, s8
        // fcmp s8, #0.0
        return Result();
    }

    public static int ClampLaneEnd(int laneEnd)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B4:
        if ((w20 & (1UL << 31)) == 0) goto B13;
        goto B10;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if ((w20 & (1UL << 31)) == 0) goto B13;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        System.Math.ThrowMinMaxException<__Il2CppFullySharedGenericType>(/* … */);

    B13:
        // cmp w19, w20
        // cmp w19, #0
        return Result();
    }

    public static int ClampLaneEnd(int laneEnd, int laneStart)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B4:
        // cmp w21, w19
        if (ArmCondition.LT) goto B10;
        goto B13;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w21, w19
        if (ArmCondition.GE) goto B13;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        System.Math.ThrowMinMaxException<__Il2CppFullySharedGenericType>(/* … */);

    B13:
        // cmp w20, w21
        // cmp w20, w19
        return Result();
    }

    public static float ClampLaneStart(float laneStart)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s0, s8
        // fcmp s8, #0.0
        return Result();
    }

    public static int ClampLaneStart(int laneStart)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B4:
        if ((w20 & (1UL << 31)) == 0) goto B13;
        goto B10;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if ((w20 & (1UL << 31)) == 0) goto B13;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        System.Math.ThrowMinMaxException<__Il2CppFullySharedGenericType>(/* … */);

    B13:
        // cmp w19, w20
        // cmp w19, #0
        return Result();
    }

    public static int ClampLaneStart(int laneStart, int laneEnd)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if ((w20 & (1UL << 31)) == 0) goto B11;
        goto B8;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w20 & (1UL << 31)) == 0) goto B11;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Math.ThrowMinMaxException<__Il2CppFullySharedGenericType>(/* … */);

    B11:
        // cmp w19, w20
        // cmp w19, #0
        return Result();
    }

    public static long ClampTicksToValidRange(long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreTicksMax(/* … */);
        // cmp x8, x19
        // cmp x19, #0
        return Result();
    }

    private static string ConvertFloatToTimeSignatureString(float timeSignature)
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
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B22;
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        if (x19 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;
        goto B9;

    B6:
        // fcmp d0, d13
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B7:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B49;

    B8:
        // cmp x21, x8
        if (ArmCondition.GE) goto B29;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // fcmp s12, #0.0
        if (ArmCondition.GE) goto B16;
        // fcmp d0, d11
        if (ArmCondition.NE) goto B20;
        goto B18;

    B16:
        // fcmp d0, d14
        if (ArmCondition.NE) goto B6;

    B18:
        // tst x8, #1
        // fcmp d0, d13
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B8;

    B20:
        // fcmp d0, d13
        // cmp w8, #1
        if (ArmCondition.GE) goto B7;
        goto B8;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;
        goto B45;

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B47;
        goto B45;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B37:
        if (w8 == 0) goto B27;

    B38:
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B39:
        if (x21 == 0) goto B46;

    B40:
        CallIndirect(x8);

    B41:
        return Result();

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B43:
        if (w8 == 0) goto B34;

    B44:
        if ((w8 & (1UL << 0)) != 0) goto B47;

    B45:
        UnresolvedCall();
        if (x21 != 0) goto B40;

    B46:
        UnresolvedCall();

    B47:
        if (x21 != 0) goto B40;
        goto B46;

    B49:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B41;
    }

    public static MusicCategory ConvertLiveModeTypeToMusicCategory(LiveSettingData.LiveModeType liveModeType)
    {
        // cmp w0, #4
        if (ArmCondition.HI) goto B2;
        return Result();

    B2:
        return Result();
    }

    public static MusicScoreInfo[] ConvertMusicScoreInfo(List<MusicScoreEventData> eventArray)
    {
        // Generated implementations: 2, 48 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x1 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B167;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B167;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B154;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B163;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if (x0 != 0) goto B40;

    B37:
        UnresolvedCall();
        goto B166;

    B38:

    B39:
        if (x23 == 0) goto B37;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B93;
        if (x23 == 0) goto B107;
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);
        if (x0 == 0) goto B106;
        // cmp w8, #1
        if (ArmCondition.GT) goto B63;
        if (w8 == 0) goto B72;
        // cmp w8, #1
        if (ArmCondition.NE) goto B109;
        if (x0 == 0) goto B39;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B91;
        // cmp x8, x1
        if (ArmCondition.NE) goto B39;
        // cmp x8, x9
        if (ArmCondition.NE) goto B118;
        UnresolvedCall();
        goto B39;

    B63:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B77;
        // cmp w8, #3
        if (ArmCondition.NE) goto B109;
        if (x0 == 0) goto B108;
        CallIndirect(x9);
        if (x0 == 0) goto B110;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B82;
        System.String.Split(/* … */);
        if (x0 == 0) goto B111;
        if (w8 == 0) goto B113;
        System.Single.Parse(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B112;
        System.Single.Parse(/* … */);
        goto B39;

    B72:
        if (x0 == 0) goto B39;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B87;
        // cmp x8, x1
        if (ArmCondition.NE) goto B39;
        // cmp x8, x9
        if (ArmCondition.NE) goto B117;
        UnresolvedCall();
        goto B39;

    B77:
        if (x0 == 0) goto B39;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B89;
        // cmp x8, x1
        if (ArmCondition.NE) goto B39;
        // cmp x8, x9
        if (ArmCondition.NE) goto B119;
        UnresolvedCall();
        goto B39;

    B82:
        System.Single.TryParse(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;
        if (x0 == 0) goto B39;
        // cmp x8, x1
        if (ArmCondition.NE) goto B39;
        // cmp x8, x9
        if (ArmCondition.NE) goto B120;
        UnresolvedCall();
        goto B39;

    B87:
        // cmp x8, x9
        if (ArmCondition.NE) goto B115;
        UnresolvedCall();
        goto B39;

    B89:
        // cmp x8, x9
        if (ArmCondition.NE) goto B114;
        UnresolvedCall();
        goto B39;

    B91:
        // cmp x8, x9
        if (ArmCondition.NE) goto B116;
        UnresolvedCall();
        goto B39;

    B93:
        if (x24 == 0) goto B101;

    B94:
        if (x9 == 0) goto B98;

    B96:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B99;
        if (ArmCondition.NE) goto B96;

    B98:
        UnresolvedCall();
        goto B100;

    B99:

    B100:
        CallIndirect(x8);

    B101:
        if (x23 != 0) goto B164;
        // cmp w28, #0x15
        if (ArmCondition.EQ) goto B104;
        if (w28 != 0) goto B155;

    B104:
        if (x19 == 0) goto B165;
        UnresolvedCall();
        goto B17;

    B106:
        UnresolvedCall();
        goto B166;

    B107:
        UnresolvedCall();
        goto B166;

    B108:
        UnresolvedCall();
        goto B166;

    B109:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B166;

    B110:
        UnresolvedCall();
        goto B166;

    B111:
        UnresolvedCall();
        goto B166;

    B112:
        UnresolvedCall();
        goto B166;

    B113:
        UnresolvedCall();
        goto B166;

    B114:
        UnresolvedCall();
        goto B166;

    B115:
        UnresolvedCall();
        goto B166;

    B116:
        UnresolvedCall();
        goto B166;

    B117:
        UnresolvedCall();
        goto B166;

    B118:
        UnresolvedCall();
        goto B166;

    B119:
        UnresolvedCall();
        goto B166;

    B120:
        UnresolvedCall();
        goto B166;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;
        goto B151;

    B151:
        // cmp w23, #1
        if (ArmCondition.NE) goto B168;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B94;
        goto B101;

    B154:

    B155:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B180;

    B156:
        // cmp w28, #0x16
        if (ArmCondition.EQ) goto B158;
        if (w28 != 0) goto B162;

    B158:
        if (w8 != 0) goto B160;
        UnresolvedCall();

    B160:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTime(/* … */);
        if (x19 == 0) goto B167;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B162:
        return Result();

    B163:
        UnresolvedCall();
        goto B166;

    B164:
        UnresolvedCall();
        goto B166;

    B165:
        UnresolvedCall();

    B166:

    B167:
        UnresolvedCall();

    B168:
        UnresolvedCall();
        goto B178;
        goto B177;
        goto B177;
        goto B177;
        goto B177;
        goto B177;
        goto B177;
        goto B177;
        goto B177;

    B177:

    B178:
        // cmp w23, #1
        if (ArmCondition.NE) goto B181;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B156;

    B180:
        UnresolvedCall();

    B181:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static long CreateEventPreviewDragEvent(Vector2 pressPosition, Vector2 position, RectTransform parentRectTransform)
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B3:
        if (w8 == 0) goto B13;

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        if (x19 == 0) goto B14;

    B5:
        _ = UnityEngine.RectTransform.rect;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s1
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetQuantizeTicks(/* … */);
        return Result();

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        if (x19 != 0) goto B5;

    B14:
        UnresolvedCall();
    }

    public static ValueTuple<int, long> CreateNotePreviewDragEventWithTicks(Vector2 pressPosition, Vector2 position, SelectedTargetOperation.NoteTapPosition tapPosition, RectTransform parentRectTransform, long startTicks, long endTicks, PointerEventData pointerEventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w23, #1
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        if (x19 == 0) goto B19;
        _ = UnityEngine.RectTransform.rect;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcMoveLane(/* … */);
        _ = UnityEngine.RectTransform.rect;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // fcmp s0, s1
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetQuantizeTicks(/* … */);
        goto B18;

    B11:
        // cmp w8, #2
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        if (x19 == 0) goto B19;
        _ = UnityEngine.RectTransform.rect;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcMoveLane(/* … */);
        goto B17;

    B16:

    B17:

    B18:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    public static SelectedTargetOperation CreateSelectedOperation(SelectedTargetOperation.NoteTapPosition noteTapPosition = (SelectedTargetOperation.NoteTapPosition)0, int deltaLane = 0, long deltaTicks = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.SelectedTargetOperation>(/* … */);
        if (x22 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public static List<MusicScoreInfo> CreateSortedMusicScoreInfoList(MusicScoreInfo[] infos)
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x9 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B9;
        if (x20 == 0) goto B10;

    B6:
        if (x19 == 0) goto B13;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B6;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B13:
        UnresolvedCall();
    }

    public static void EndFloatTicksScope()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    public static long FindMaxTick(List<MusicScoreNoteBase> noteList, List<MusicScoreEventData> eventDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        // cmp x8, x20
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;
        if (x19 != 0) goto B10;
        goto B15;

    B9:
        if (x19 == 0) goto B15;

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        // cmp x8, x20
        // cmp w21, w8
        if (ArmCondition.LT) goto B12;

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public static long FindMinTick(List<MusicScoreNoteBase> noteList, List<MusicScoreEventData> eventDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        // cmp x8, x20
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;
        if (x19 != 0) goto B10;
        goto B15;

    B9:
        if (x19 == 0) goto B15;

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        // cmp x8, x20
        // cmp w21, w8
        if (ArmCondition.LT) goto B12;

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public static string FormatTimeSignatureText(float timeSignature)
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

    B2:
        // fcmp s8, s0
        if (ArmCondition.LS) goto B6;
        // fcmp s8, s0
        if (ArmCondition.LS) goto B8;
        // fcmp s8, s0
        if (ArmCondition.NE) goto B12;
        return Result();

    B6:
        // fcmp s8, s0
        if (ArmCondition.NE) goto B10;
        return Result();

    B8:
        // fcmp s8, s0
        if (ArmCondition.NE) goto B14;
        return Result();

    B10:
        // fcmp s8, s0
        if (ArmCondition.NE) goto B16;
        return Result();

    B12:
        // fcmp s8, s0
        if (ArmCondition.NE) goto B18;
        return Result();

    B14:
        // fcmp s8, s0
        if (ArmCondition.NE) goto B18;
        return Result();

    B16:
        // fcmp s8, s0
        if (ArmCondition.NE) goto B18;
        return Result();

    B18:
        if (w8 == 0) goto B20;
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertFloatToTimeSignatureString);

    B20:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertFloatToTimeSignatureString);
    }

    public static MusicScoreInfo GenerateMusicScoreInfoFromTicks(long ticks, MusicScoreInfo[] musicScoreInfoArray, MusicScoreMakerData musicScoreMakerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateBarAndProgressFromTicks(/* … */);
        TailCall(Sekai.Live.MusicScore.GenerateNoteMusicScoreInfo);

    B7:
        if (w8 == 0) goto B14;
        if (x8 == 0) goto B15;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B10:
        if (w8 == 0) goto B17;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B12:
        if (x21 == 0) goto B19;

    B13:
        CallIndirect(x8);
        return Result();

    B14:
        UnresolvedCall();
        if (x8 != 0) goto B9;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B18:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B19:
        UnresolvedCall();
    }

    private static ValueTuple<MusicScoreNoteBase, int> GetAdjacentUnselectedNoteWithSkipCount(long actualMoveDelta, MusicScoreNoteBase musicScoreNoteBase, HashSet<int> selectedNoteIds, Dictionary<int, MusicScoreNoteBase> noteIdCache)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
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

    B27:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.<>c__DisplayClass68_0>(/* … */);
        if (x23 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B25;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmp x22, #1
        if (ArmCondition.LT) goto B13;
        // cmp w22, w8
        if (ArmCondition.GE) goto B20;
        if (x19 == 0) goto B24;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B25;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        // cmp w22, w8
        if (ArmCondition.LT) goto B9;
        goto B21;

    B13:
        if (ArmCondition.MI) goto B20;
        if (x19 == 0) goto B24;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B25;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        // cmn w22, #1
        if (ArmCondition.NE) goto B16;
        goto B21;

    B20:

    B21:

    B22:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B23:
        goto B22;

    B24:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B25:
        UnresolvedCall();
    }

    private static long GetBarLengthTicks(int numerator, int denominator)
    {
        // fcmp s0, s1
        return Result();
    }

    public static float GetBpmAtTicks(long ticks, List<MusicScoreEventData> musicScoreEventDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B7;

    B5:

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B18;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if (w9 != 0) goto B5;
        // cmp x25, x20
        // ccmp x25, x26, #4, le
        if (ArmCondition.LE) goto B5;
        if (x0 == 0) goto B6;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B15;
        // cmp x8, x1
        if (ArmCondition.NE) goto B6;
        // cmp x8, x9
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        goto B6;

    B15:
        // cmp x8, x9
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        goto B6;

    B17:

    B18:
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public static float GetCurrentMusicScoreScale()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static long GetCurrentMusicScoreStartTicks()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static long GetFocusTicks()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float GetHighSpeedAtTicks(long ticks, List<MusicScoreEventData> musicScoreEventDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B7;

    B5:

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B17;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        // cmp x25, x20
        // ccmp x25, x26, #4, le
        if (ArmCondition.LE) goto B5;
        if (x0 == 0) goto B6;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B15;
        // cmp x8, x1
        if (ArmCondition.NE) goto B6;
        // cmp x8, x9
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        goto B6;

    B15:
        // cmp x8, x9
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        goto B6;

    B17:
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private static int GetMusicScoreInfoPropertiesAtBarPosition(MusicScoreInfo[] musicScoreInfoArray, float targetBarPosition, out float currentBpm, out float currentTimeSignature, out float currentSpeedRatio, out float currentSeVolume)
    {
        if (x0 == 0) goto B5;
        if (x9 == 0) goto B5;
        if (ArmCondition.LT) goto B4;
        // fcmp s1, s0
        if (ArmCondition.LS) goto B7;

    B4:
        return Result();

    B5:

    B6:
        return Result();

    B7:

    B8:
        if (x10 == 0) goto B11;
        // fcmp s1, s0
        if (ArmCondition.LS) goto B8;
        goto B6;

    B11:
        return Result();
    }

    public static MusicScoreMakerData GetMusicScoreMakerData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent>(/* … */);
        if (x20 == 0) goto B4;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static long GetMusicScoreTicksMax()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static long GetNextBarStartTicks(long ticks)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SnapToBarStartPhysical(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SnapToBarStartPhysical(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 == 0) goto B15;

    B6:
        if (x20 == 0) goto B15;
        if (w8 == 0) goto B15;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.BuildTimeSignatureDictionary(/* … */);
        if (x20 == 0) goto B16;
        if (w8 == 0) goto B15;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateBarStartTicksWithTimeSignature(/* … */);
        // fcmp s0, s1
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    public static string GetNoteTypeIconSpriteName(NoteCategory noteCategory, NoteDirection noteDirection, NoteType noteType, NoteLineType noteLineType, NoteGroupType groupType, SelectedNoteDataButton.ButtonType buttonType)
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
        // cmp w21, #1
        // cmp w24, #2
        // cmp w23, #1
        // cmp w23, #2
        // cmp w22, #0xe
        if (ArmCondition.HI) goto B32;
        TailJumpIndirect(x13);
        goto B33;
        goto B26;
        goto B26;
        if (w19 == 0) goto B34;
        goto B26;
        goto B26;
        // cmp w9, #1
        if (ArmCondition.HI) goto B27;
        goto B33;
        if (w19 != 0) goto B26;
        goto B34;
        if (w19 == 0) goto B31;
        // cmp w19, #4
        if (ArmCondition.EQ) goto B29;
        // cmp w19, #2
        if (ArmCondition.NE) goto B32;
        goto B26;
        // cmp w8, #4
        if (ArmCondition.NE) goto B21;

    B20:
        return Result();

    B21:
        goto B33;
        if (w19 == 0) goto B28;
        goto B26;
        goto B33;

    B26:
        TailCall(System.String.Concat);

    B27:
        goto B33;

    B28:
        goto B33;

    B29:
        // cmp w25, #1
        if (ArmCondition.EQ) goto B35;
        if (w25 != 0) goto B32;

    B31:
        goto B33;

    B32:

    B33:

    B34:
        TailCall(System.String.Concat);

    B35:
        if (w21 == 0) goto B37;
        goto B20;

    B37:
        goto B20;
    }

    private static HashSet<int> GetParentLongNoteChainIds(Dictionary<int, MusicScoreNoteBase> noteIdCache, int parentNoteId)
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

    B2:
        // cmn w19, #1
        if (ArmCondition.EQ) goto B13;
        if (x20 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        // ccmp x21, #0, #4, ne
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B16;
        // cmp w8, #1
        if (x20 == 0) goto B12;
        if (ArmCondition.LT) goto B14;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B9;
        goto B14;

    B12:
        if (ArmCondition.GE) goto B15;

    B13:

    B14:
        return Result();

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B16:
        UnresolvedCall();
    }

    public static long GetPreviewEndTicks()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreScale(/* … */);
        // fcmp s0, s1
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B4;
    }

    public static long GetPreviewStartTicks()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks);
    }

    public static long GetQuantizeTicks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetQuantizeTicksEvent>(/* … */);
        if (x20 == 0) goto B4;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static IEnumerable<long> GetRecentlyEditedTicks()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B6:
        if (w9 == 0) goto B11;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static IEnumerable<long> GetRecentlyEditedTicksSnapshot()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x8 == 0) goto B8;

    B3:
        if (w9 == 0) goto B9;
        if (w9 == 0) goto B14;
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B11:
        if (w8 == 0) goto B17;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B13:
        return Result();

    B14:
        UnresolvedCall();
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B18:
        UnresolvedCall();
        return Result();
    }

    public static MusicScoreMakerUtility.ToolType GetSelectedToolType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetSelectedToolTypeEvent>(/* … */);
        if (x20 == 0) goto B4;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static long GetShowTicksRange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreScale(/* … */);
        // fcmp s0, s1
        return Result();
    }

    public static long GetTicksFromTime(float currentTimeSec, List<MusicScoreEventData> musicScoreEventDataList)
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

    B2:
        if (x20 == 0) goto B63;
        if (w8 == 0) goto B63;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        goto B8;

    B6:

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B21;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B65;
        if (w8 != 0) goto B7;
        if (x0 == 0) goto B13;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B14;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B16;

    B13:
        goto B18;

    B14:
        // cmp x8, x9
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        goto B18;

    B16:
        // cmp x8, x9
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();

    B18:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B65;
        // cmp w21, w8
        if (ArmCondition.LO) goto B6;

    B20:
        UnresolvedCall();

    B21:
        if (w21 == 0) goto B33;
        UnresolvedCall();
        System.Array.Sort<__Il2CppFullySharedGenericType>(/* … */);
        if (ArmCondition.LT) goto B48;
        if (x19 == 0) goto B65;
        goto B26;

    B25:
        // cmp x11, x9
        if (ArmCondition.EQ) goto B39;

    B26:
        // cmp x10, x8
        if (ArmCondition.NE) goto B28;
        goto B30;

    B28:
        // cmp x11, x12
        if (ArmCondition.HS) goto B20;
        // cmp x13, x14
        if (ArmCondition.EQ) goto B25;

    B30:
        // cmp x10, x12
        if (ArmCondition.HS) goto B20;
        // cmp w20, w12
        if (ArmCondition.HS) goto B20;
        goto B25;

    B33:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B65;
        if (x8 == 0) goto B20;
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        if (w8 == 0) goto B20;
        goto B61;

    B39:
        if (w20 == 0) goto B49;
        if (w8 == 0) goto B20;
        // cmp x8, #1
        if (ArmCondition.LT) goto B52;
        if (ArmCondition.MI) goto B49;

    B44:
        // cmp x8, x10
        if (ArmCondition.HS) goto B20;
        // cmp w9, w10
        if (ArmCondition.HS) goto B20;
        // cmp x8, #0
        if (ArmCondition.GT) goto B44;
        goto B49;

    B48:

    B49:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B65;
        if (w8 == 0) goto B20;

    B52:
        if (w8 == 0) goto B62;
        // cmp w20, #1
        if (ArmCondition.LT) goto B63;

    B54:
        if (x11 == 0) goto B20;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B60;

    B57:
        if (x11 == 0) goto B20;
        // fcmp s2, s8
        if (ArmCondition.GT) goto B60;
        if (x9 != 0) goto B57;

    B60:

    B61:
        // fcmp s0, s1
        goto B64;

    B62:
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.GE) goto B54;

    B63:

    B64:
        return Result();

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
    }

    public static long GetTicksFromTime(float currentTimeSec, MusicScoreInfo[] musicScoreInfoArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B42;
        if (x21 == 0) goto B42;
        UnresolvedCall();
        // cmp w21, #1
        if (ArmCondition.LT) goto B28;
        if (x19 == 0) goto B45;

    B7:
        // cmp x24, x8
        if (ArmCondition.HS) goto B46;
        // fcmp s1, s2
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp x24, x8
        if (ArmCondition.HS) goto B46;
        // cmp x23, x24
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        System.Array.Sort<__Il2CppFullySharedGenericType>(/* … */);
        goto B12;

    B11:
        // cmp x10, x23
        if (ArmCondition.EQ) goto B19;

    B12:
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;
        goto B16;

    B14:
        // cmp x10, x11
        if (ArmCondition.HS) goto B46;
        // cmp x12, x13
        if (ArmCondition.EQ) goto B11;

    B16:
        // cmp x9, x11
        if (ArmCondition.HS) goto B46;
        // cmp w20, w11
        if (ArmCondition.HS) goto B46;
        goto B11;

    B19:
        if (w20 == 0) goto B29;
        if (w8 == 0) goto B46;
        // cmp x8, #1
        if (ArmCondition.LT) goto B32;
        if (ArmCondition.MI) goto B29;

    B24:
        // cmp x8, x10
        if (ArmCondition.HS) goto B46;
        // cmp w9, w10
        if (ArmCondition.HS) goto B46;
        // cmp x8, #0
        if (ArmCondition.GT) goto B24;
        goto B29;

    B28:
        UnresolvedCall();
        System.Array.Sort<__Il2CppFullySharedGenericType>(/* … */);

    B29:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B44;
        if (w8 == 0) goto B46;

    B32:
        if (w8 == 0) goto B41;
        // cmp w20, #1
        if (ArmCondition.LT) goto B42;

    B34:
        if (x11 == 0) goto B46;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B40;

    B37:
        if (x11 == 0) goto B46;
        // fcmp s2, s8
        if (ArmCondition.GT) goto B40;
        if (x9 != 0) goto B37;

    B40:
        // fcmp s0, s1
        goto B43;

    B41:
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.GE) goto B34;

    B42:

    B43:
        return Result();

    B44:
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        // fcmp s1, s2
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
    }

    private static long GetTicksFromTimeBpmOnly(float currentTimeSec, ValueTuple<long, float>[] bpmEvents, int count)
    {
        // cmp w1, #1
        if (ArmCondition.LT) goto B9;
        if (x0 == 0) goto B11;
        if (x11 == 0) goto B10;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B8;

    B5:
        if (x11 == 0) goto B10;
        // fcmp s3, s0
        if (ArmCondition.GT) goto B8;
        if (x9 != 0) goto B5;

    B8:
        // fcmp s0, s1
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public static float GetTimeFromTicks(long ticks, MusicScoreInfo[] musicScoreInfoArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B44;
        if (x19 == 0) goto B44;
        UnresolvedCall();
        // cmp w19, #1
        if (ArmCondition.LT) goto B28;
        if (x20 == 0) goto B46;

    B7:
        // cmp x25, x8
        if (ArmCondition.HS) goto B47;
        // fcmp s1, s2
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp x25, x8
        if (ArmCondition.HS) goto B47;
        // cmp x24, x25
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        System.Array.Sort<__Il2CppFullySharedGenericType>(/* … */);
        goto B12;

    B11:
        // cmp x10, x24
        if (ArmCondition.EQ) goto B19;

    B12:
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;
        goto B16;

    B14:
        // cmp x10, x11
        if (ArmCondition.HS) goto B47;
        // cmp x12, x13
        if (ArmCondition.EQ) goto B11;

    B16:
        // cmp x9, x11
        if (ArmCondition.HS) goto B47;
        // cmp w21, w11
        if (ArmCondition.HS) goto B47;
        goto B11;

    B19:
        if (w21 == 0) goto B27;
        if (w8 == 0) goto B47;
        // cmp x8, #1
        if (ArmCondition.LT) goto B34;
        if (ArmCondition.MI) goto B27;

    B24:
        // cmp x8, x10
        if (ArmCondition.HS) goto B47;
        // cmp w9, w10
        if (ArmCondition.HS) goto B47;
        // cmp x8, #0
        if (ArmCondition.GT) goto B24;

    B27:
        goto B29;

    B28:
        UnresolvedCall();
        System.Array.Sort<__Il2CppFullySharedGenericType>(/* … */);

    B29:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        if (w8 == 0) goto B47;
        if (w8 == 0) goto B35;

    B32:
        // cmp w21, #1
        if (ArmCondition.GE) goto B36;
        goto B44;

    B34:
        if (w8 != 0) goto B32;

    B35:
        UnresolvedCall();
        // cmp w21, #1
        if (ArmCondition.LT) goto B44;

    B36:
        if (x10 == 0) goto B47;
        // cmp w21, #1
        if (ArmCondition.NE) goto B39;

    B38:
        goto B43;

    B39:

    B40:
        if (x10 == 0) goto B47;
        // cmp x14, x22
        if (ArmCondition.GT) goto B38;
        if (x8 != 0) goto B40;

    B43:

    B44:
        return Result();

    B45:
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        // fcmp s1, s2
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
    }

    private static float GetTimeFromTicksBpmOnly(long ticks, ValueTuple<long, float>[] bpmEvents, int count)
    {
        // cmp w2, #1
        if (ArmCondition.LT) goto B5;
        if (x1 == 0) goto B12;
        if (w10 == 0) goto B11;
        if (ArmCondition.NE) goto B6;

    B4:
        goto B10;

    B5:
        return Result();

    B6:

    B7:
        if (w10 == 0) goto B11;
        // cmp x14, x0
        if (ArmCondition.GT) goto B4;
        if (w8 != 0) goto B7;

    B10:
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public static ValueTuple<int, int> GetTimeSignatureAtTicks(long ticks, List<MusicScoreEventData> musicScoreEventDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if (w8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B8;

    B6:

    B7:
        // cmp w21, w8
        if (ArmCondition.GE) goto B18;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        // cmp w9, #3
        if (ArmCondition.NE) goto B6;
        // cmp x28, x20
        // ccmp x28, x22, #4, le
        if (ArmCondition.LE) goto B6;
        if (w8 == 0) goto B14;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.TryParseTimeSignature(/* … */);
        if (w0 == 0) goto B7;
        goto B15;

    B14:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.TryParseTimeSignature(/* … */);
        if (w0 == 0) goto B7;

    B15:
        goto B7;

    B16:
        goto B19;

    B17:

    B18:

    B19:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B20:
        UnresolvedCall();
    }

    public static ValueTuple<int, int> GetTimeSignatureFromChangeValue(object changeValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.TryParseTimeSignature(/* … */);
        if (w0 == 0) goto B6;
        goto B7;

    B6:

    B7:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    private static long GetTimelineFocusDiff()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetTimelineFocusDiffEvent>(/* … */);
        if (x20 == 0) goto B4;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool HasPartiallySelectedConnectedNotes(List<int> selectedNoteIdList, Dictionary<int, MusicScoreNoteBase> noteIdCache)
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

    B2:
        if (x19 == 0) goto B27;
        if (w8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        if (x20 == 0) goto B30;
        if (x21 == 0) goto B20;
        goto B9;

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B28;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B29;
        // cmn w8, #1
        if (ArmCondition.NE) goto B13;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B8;

    B13:
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B19;
        // cmp w23, w8
        if (ArmCondition.LT) goto B15;
        goto B8;

    B19:
        goto B28;

    B20:
        goto B22;

    B21:
        // cmp w21, w8
        if (ArmCondition.GE) goto B27;

    B22:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B21;
        if (x0 == 0) goto B29;
        // cmn w8, #1
        if (ArmCondition.NE) goto B26;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B21;

    B26:
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        UnresolvedCall();

    B27:

    B28:
        return Result();

    B29:
        UnresolvedCall();

    B30:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    public static bool IsAreaSelectMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.IsAreaSelectModeEvent>(/* … */);
        if (x20 == 0) goto B4;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool IsChangeRateBelowThresholdByDisplay(float changeRate, float threshold)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B3:
        if (w8 == 0) goto B12;

    B4:
        System.Math.Round(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Math.Round(/* … */);
        // fcmp s9, s0
        return Result();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        goto B4;
    }

    public static bool IsEditRestricted()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent>(/* … */);
        if (x20 == 0) goto B4;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool IsExcludedFromChangeRateCheck(NoteCategory category)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w19, #0xe
        // cmp w8, #3
        return Result();
    }

    public static bool IsGuideCategory(NoteCategory category)
    {
        // cmp w8, #3
        return Result();
    }

    public static bool IsMusicPlaying()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent>(/* … */);
        if (x20 == 0) goto B4;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool IsNoteCategoryWithoutSe(NoteCategory category)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w19, #0xd
        // ccmp w8, #3, #0, ne
        return Result();
    }

    public static bool IsRemoveMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.IsRemoveModeEvent>(/* … */);
        if (x20 == 0) goto B4;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool IsSameNoteGroup(List<MusicScoreNoteBase> notes, Dictionary<int, MusicScoreNoteBase> noteIdCache, out NoteGroupType groupType)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupUtility.IsSameNoteGroup);
    }

    public static bool IsSameNoteGroup(MusicScoreNoteBase[] notes, Dictionary<int, MusicScoreNoteBase> noteIdCache, out NoteGroupType groupType)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupUtility.IsSameNoteGroup);
    }

    public static long QuantizeTicks(long ticks, int quantizeTicks)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        System.Math.Round(/* … */);
        // fcmp d0, d1
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B4;
    }

    public static long QuantizeTicksInBar(long ticks, int quantizeTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.LT) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SnapToBarStartPhysical(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.QuantizeTicks(/* … */);

    B6:
        return Result();
    }

    public static void RequestTransitionToOutGame(MenuScreenType screenType = (MenuScreenType)3001)
    {
        // Generated implementations: 1, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.<>c__DisplayClass131_0>(/* … */);
        if (x20 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        TailCall(Sekai.ScreenManager.FadeOut);

    B7:
        UnresolvedCall();
    }

    public static float RoundToDisplayedPercent(float rate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Round(/* … */);
        return Result();
    }

    public static void SetFocusTicks(long value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.SetFocusTicksEvent>(/* … */);
        if (x21 == 0) goto B5;
        if (x20 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B5:
        UnresolvedCall();
    }

    public static bool ShouldFlipNoteIcon(NoteCategory noteCategory, NoteDirection noteDirection)
    {
        // cmp w0, #3
        // ccmp w1, #2, #0, eq
        return Result();
    }

    public static long SnapToBarStart(long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateBarAndProgressFromTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 == 0) goto B8;
        if (w8 != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgress);

    B8:
        if (w8 != 0) goto B7;
        goto B6;
    }

    public static long SnapToBarStartOrTimeSignature(long ticks, List<MusicScoreEventData> eventDataList)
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
        if (x21 == 0) goto B11;

    B3:
        if (w8 == 0) goto B44;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SnapToBarStartPhysical(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.BuildTimeSignatureDictionary(/* … */);
        if (x22 == 0) goto B47;
        if (w8 == 0) goto B14;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateBarStartTicksWithTimeSignature(/* … */);
        // fcmp s0, s1
        goto B15;

    B11:
        if (w8 == 0) goto B42;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 != 0) goto B43;
        goto B44;

    B14:

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B18;

    B16:
        if (w8 == 0) goto B27;

    B17:
        // cmp x28, x27
        if (ArmCondition.LT) goto B28;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B46;
        // cmp w8, #3
        if (ArmCondition.NE) goto B18;
        goto B16;

    B27:
        UnresolvedCall();
        goto B17;

    B28:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B18;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        if (w8 == 0) goto B32;
        goto B33;

    B32:
        UnresolvedCall();
        // cmp w8, #0

    B33:
        // cmp x21, x22
        if (w8 == 0) goto B35;
        UnresolvedCall();

    B35:
        System.Math.Min(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B45;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        // cmp x8, x21
        if (ArmCondition.GE) goto B45;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B45;

    B42:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 == 0) goto B44;

    B43:
        if (x21 != 0) goto B3;

    B44:

    B45:
        return Result();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B30;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static long SnapToBarStartPhysical(long ticks, List<MusicScoreEventData> eventDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;

    B3:
        if (w8 == 0) goto B17;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.BuildTimeSignatureDictionary(/* … */);
        if (x20 == 0) goto B21;
        if (w8 == 0) goto B17;
        if (w8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateBarStartTicksWithTimeSignature(/* … */);
        return Result();

    B12:
        if (w8 == 0) goto B15;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 != 0) goto B16;
        goto B17;

    B15:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 == 0) goto B17;

    B16:
        if (x20 != 0) goto B3;

    B17:
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        goto B11;

    B21:
        UnresolvedCall();
    }

    public static void SortAndUniqueInPlace(List<long> list)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (w8 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B8;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B7:
        // cmp w21, w8
        if (ArmCondition.GE) goto B12;

    B8:
        if (w20 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x24, x8
        if (ArmCondition.NE) goto B6;
        goto B7;

    B11:

    B12:
        if (ArmCondition.LE) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveRange(/* … */);

    B14:
        return;
    }

    private static bool TryParseTimeSignature(object changeValue, out int numerator, out int denominator)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        if (x21 == 0) goto B15;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B5;
        System.String.Split(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, #2
        if (ArmCondition.NE) goto B14;
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B5;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B16;
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B5;
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public static bool ValidateLongNoteTicks(List<MusicScoreNoteBase> notes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        // cmp w8, #2
        if (ArmCondition.LT) goto B16;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        if (x20 == 0) goto B13;
        goto B8;

    B7:
        // cmp w21, w8
        if (ArmCondition.GE) goto B16;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B13:

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B19;
        // cmp w20, w8
        if (ArmCondition.LT) goto B14;

    B16:
        return Result();

    B17:
        return Result();

    B18:
        UnresolvedCall();

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
