// Sekai.LiveUtility
namespace Sekai;

class LiveUtility
{
    static LiveUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        return Result();
    }

    public static void CalcExcuteNoteLane(NoteBase noteBase, ref INote currentNote, ref INote nextNote, ref MusicScoreInfo currentFrameInfo, MusicScoreInfo MusicScoreInfo, INote childNote)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Live.LiveConfig.GetNoteLineParentProgress(/* … */);
        if (x25 == 0) goto B41;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x26 != 0) goto B12;
        goto B41;

    B11:
        CallIndirect(x8);
        if (x26 == 0) goto B41;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        // fcmp s8, s0
        // fcmp s8, #0.0
        if (x19 == 0) goto B41;
        CallIndirect(x9);
        if (x24 == 0) goto B41;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B27;
        goto B41;

    B26:
        CallIndirect(x8);
        if (x23 == 0) goto B41;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        CallIndirect(x9);
        if (x20 == 0) goto B41;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x9);
        // fcmp s1, s0
        return;

    B41:
        UnresolvedCall();
    }

    public static float CalcLaneTransformX(float lane)
    {
        return Result();
    }

    public static float CalcLaneTransformX(int lane)
    {
        return Result();
    }

    public static float CalcNoteShowRate(Vector2 position)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Core.CameraUtility.GetFrontCamera(/* … */);
        if (x0 == 0) goto B6;

    B3:
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        _ = UnityEngine.Screen.height;
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Core.CameraUtility.GetFrontCamera(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float CalcNoteShowRate(float settingsNoteShowRate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        LiveUtility.CalcNoteShowRatePosition(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Core.CameraUtility.GetFrontCamera(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        _ = UnityEngine.Screen.height;
        return Result();

    B8:
        UnresolvedCall();
    }

    public static Vector2 CalcNoteShowRatePosition(float settingsNoteShowRate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s0, #0.0
        // fcmp s3, #0.0
        return Result();
    }

    public static Vector2 CalcNoteShowRatePosition(float settingsNoteShowRate, Vector2 spawnPosition, Vector2 judgmentPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s0, #0.0
        // fcmp s0, #0.0
        return Result();
    }

    public static float CalcNoteShowRateProgress(float showRate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Live.LiveConfig.GetNoteViewProgress(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        return Result();
    }

    public static int CalcNoteSortingOrder(float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s0, s1
        return Result();
    }

    public static Vector2 CalcSpriteRendererSize(float size)
    {
        return Result();
    }

    private static void CalculateAllNoteDisplayTime(NoteBase[] noteArray, MusicScoreInfo[] musicScoreInfoArray, float baseDisplayTime, ref Dictionary<ValueTuple<NoteCategory, NoteType>, List<ValueTuple<float, float>>> allNoteDisplayTime)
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

    B2:
        if (x24 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B6;

    B5:
        UnresolvedCall();
        // cmp w9, w8
        if (ArmCondition.GE) goto B31;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        LiveUtility.CalculateNoteDisplayTime(/* … */);
        if (x22 == 0) goto B30;
        CallIndirect(x9);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        CallIndirect(x9);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B13:
        if (x0 == 0) goto B30;
        // cmp w8, #2
        if (ArmCondition.LT) goto B28;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        LiveUtility.CalculateChilledNoteDisplayTime(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B30;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B30;
        // cmp w23, w8
        if (ArmCondition.LT) goto B16;
        CallIndirect(x9);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 != 0) goto B5;
        goto B30;

    B28:
        CallIndirect(x9);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 != 0) goto B5;

    B30:
        UnresolvedCall();

    B31:
        return;
    }

    private static void CalculateChilledNoteDisplayTime(NoteBase note, MusicScoreInfo[] musicScoreInfoArray, float baseDisplayTime, ref Dictionary<ValueTuple<NoteCategory, NoteType>, List<ValueTuple<float, float>>> allNoteDisplayTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        LiveUtility.CalculateNoteDisplayTime(/* … */);
        if (x19 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        LiveUtility.CalculateNoteDisplayTime(/* … */);
        if (x19 == 0) goto B13;

    B6:
        CallIndirect(x9);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        CallIndirect(x9);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B10:
        CallIndirect(x9);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        return;

    B13:
        UnresolvedCall();
    }

    private static int CalculateMaxSimultaneousNotes(List<ValueTuple<float, float>> noteTypeDisplayTimes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B7;

    B5:

    B6:
        // cmp w25, w20
        // cmp w21, w8
        if (ArmCondition.GE) goto B18;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        goto B11;

    B9:

    B10:
        // cmp w22, w8
        if (ArmCondition.GE) goto B6;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B14;
        // fcmp s8, s11
        if (ArmCondition.LS) goto B9;
        goto B15;

    B14:
        UnresolvedCall();
        // fcmp s8, s11
        if (ArmCondition.LS) goto B9;

    B15:
        // fcmp s11, s8
        // fcmp s9, s11
        // fcmp s9, s10
        // fcmp s8, s10
        // fcmp s10, s9
        // cmp w9, #0
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        goto B10;

    B17:

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public static Dictionary<ValueTuple<NoteCategory, NoteType>, int> CalculateMaxSimultaneousNotes(MusicScore musicScore, float baseDisplayTime)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B35;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        LiveUtility.CalculateAllNoteDisplayTime(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        LiveUtility.CalculateMaxSimultaneousNotes(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B8;

    B33:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B34:
        return Result();

    B35:
        UnresolvedCall();
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B34;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static float CalculateNoteDisplayTime(NoteBase note, MusicScoreInfo[] musicScoreInfoArray, float baseDisplayTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B21;
        if (x20 == 0) goto B21;

    B5:
        if (ArmCondition.MI) goto B14;
        // cmp w22, w9
        if (ArmCondition.HS) goto B20;
        // fcmp s0, s10
        if (ArmCondition.PL) goto B5;
        goto B27;

    B26:
        // cmp w22, w8
        if (ArmCondition.HS) goto B20;

    B27:
        // cmp w22, #0
        if (ArmCondition.LE) goto B15;
        // fcmp s12, s8
        if (ArmCondition.GT) goto B16;
        if (w9 != 0) goto B26;
        UnresolvedCall();
        goto B26;

    B14:
        goto B19;

    B15:

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:

    B19:
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public static MusicScore ConvertToMusicScore(MusicScoreMakerData musicScoreMakerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B7:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B9:
        if (w8 == 0) goto B21;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B17:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ToMusicScore);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B23:
        UnresolvedCall();
    }

    public static Vector2 EarlyVec2Lerp(Vector2 a, Vector2 b, float t)
    {
        // fcmp s4, #0.0
        return Result();
    }

    public static JudgeFrameType GetINoteToJudgeFrameType(INote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B132;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B133;

    B8:

    B133:
        CallIndirect(x8);
        // cmp w8, #3
        if (ArmCondition.GT) goto B142;
        if (w8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #3
        if (ArmCondition.NE) goto B62;
        if (x9 == 0) goto B141;

    B139:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B139;

    B141:
        UnresolvedCall();
        goto B69;

    B142:
        // cmp w9, #2
        if (ArmCondition.LO) goto B26;
        // cmp w9, #2
        if (ArmCondition.HS) goto B144;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B106;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B107;

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B42;

    B21:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B81;

    B26:
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B94;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B95;

    B144:
        // cmp w8, #8
        if (ArmCondition.NE) goto B62;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B150;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B151;

    B41:

    B42:
        CallIndirect(x8);
        if (x0 == 0) goto B63;
        if (w9 == 0) goto B86;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B87;
        if (ArmCondition.NE) goto B45;
        goto B86;

    B63:
        if (w9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B120;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B121;

    B68:

    B69:
        CallIndirect(x8);
        if (x0 == 0) goto B75;
        if (w9 == 0) goto B156;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B157;
        if (ArmCondition.NE) goto B72;
        goto B156;

    B75:
        if (w9 == 0) goto B79;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B122;
        if (ArmCondition.NE) goto B77;

    B79:
        UnresolvedCall();
        goto B127;

    B80:

    B81:
        CallIndirect(x8);
        if (x0 == 0) goto B89;
        if (w9 == 0) goto B86;

    B84:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B87;
        if (ArmCondition.NE) goto B84;

    B86:
        UnresolvedCall();
        goto B88;

    B87:

    B88:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();

    B89:
        if (w9 == 0) goto B93;

    B91:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B128;
        if (ArmCondition.NE) goto B91;

    B93:
        UnresolvedCall();
        goto B129;

    B94:

    B95:
        CallIndirect(x8);
        if (x0 == 0) goto B101;
        if (w9 == 0) goto B112;

    B98:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B113;
        if (ArmCondition.NE) goto B98;
        goto B112;

    B101:
        if (w9 == 0) goto B105;

    B103:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B130;
        if (ArmCondition.NE) goto B103;

    B105:
        UnresolvedCall();
        goto B131;

    B106:

    B107:
        CallIndirect(x8);
        if (x0 == 0) goto B145;
        if (w9 == 0) goto B112;

    B110:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B113;
        if (ArmCondition.NE) goto B110;

    B112:
        UnresolvedCall();
        goto B61;

    B113:

    B61:
        CallIndirect(x8);
        // cmp w0, #0

    B62:
        return Result();

    B145:
        if (w9 == 0) goto B149;

    B147:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B158;
        if (ArmCondition.NE) goto B147;

    B149:
        UnresolvedCall();
        goto B159;

    B150:

    B151:
        CallIndirect(x8);
        if (x0 == 0) goto B115;
        if (w9 == 0) goto B156;

    B154:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B157;
        if (ArmCondition.NE) goto B154;

    B156:
        UnresolvedCall();
        goto B114;

    B157:

    B114:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();

    B115:
        if (w9 == 0) goto B119;

    B117:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B160;
        if (ArmCondition.NE) goto B117;

    B119:
        UnresolvedCall();
        goto B161;

    B120:

    B121:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();

    B122:

    B127:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();

    B128:

    B129:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();

    B130:

    B131:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();

    B158:

    B159:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();

    B160:

    B161:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();

    B132:
        UnresolvedCall();
    }

    public static float GetLaneOffset(NoteCategory category, LiveBundleBuildData bundleBuildData)
    {
        // cmp w0, #3
        if (ArmCondition.LE) goto B15;
        // cmp w0, #0xf
        if (ArmCondition.HI) goto B21;
        // tst w8, w9
        if (ArmCondition.NE) goto B2;
        // tst w8, #0xe00
        if (ArmCondition.EQ) goto B19;
        return Result();

    B15:
        // cmp w8, #2
        if (ArmCondition.LO) goto B2;
        if (w0 == 0) goto B4;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B20;
        goto B10;

    B2:
        if (x1 == 0) goto B9;
        TailCall(Sekai.Live.LiveBundleBuildData.get_LongNoteOffsetX);

    B19:
        // cmp w0, #8
        if (ArmCondition.NE) goto B21;

    B20:
        if (x1 == 0) goto B9;
        TailCall(Sekai.Live.LiveBundleBuildData.get_FlickNoteOffsetX);

    B21:
        // cmp w8, #2
        if (ArmCondition.HS) goto B10;

    B4:
        if (x1 == 0) goto B9;
        TailCall(Sekai.Live.LiveBundleBuildData.get_NormalNoteOffsetX);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MusicCategory GetMusicCategoryByLiveMode(LiveSettingData.LiveModeType liveMode)
    {
        // cmp w0, #4
        if (ArmCondition.HI) goto B2;
        return Result();

    B2:
        return Result();
    }

    public static Queue<CutinData> GetValidateCutinQueue(List<CutinData> data)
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

    B2:
        if (x19 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        goto B7;

    B5:

    B6:
        // cmp w8, #0
        if (ArmCondition.LE) goto B21;

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        if (x21 == 0) goto B22;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B23;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 != 0) goto B16;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B23;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmp w8, w22
        if (ArmCondition.GT) goto B10;
        goto B17;

    B16:
        // cmp w8, w22
        if (ArmCondition.GT) goto B10;

    B17:
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B5;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);
        goto B6;

    B21:
        return Result();

    B22:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
    }

    public static bool GreaterEqual(int bar, float barProgress, ref MusicScoreInfo b)
    {
        // cmp w8, w0
        if (ArmCondition.LE) goto B1;

    B6:
        return Result();

    B1:
        if (ArmCondition.NE) goto B3;
        // fcmp s1, s0
        if (ArmCondition.GE) goto B6;

    B3:
        return Result();
    }

    public static bool GreaterEqual(ref MusicScoreInfo a, ref MusicScoreInfo b)
    {
        // cmp w8, w9
        if (ArmCondition.GE) goto B1;

    B6:
        return Result();

    B1:
        if (ArmCondition.NE) goto B3;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B6;

    B3:
        return Result();
    }

    public static bool IsCustomMusicScoreUnavailableError(APIResult result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return Result();

    B8:
        return Result();

    B9:
        TailCall(System.String.op_Equality);

    B10:
        UnresolvedCall();
    }

    public static bool IsJudgmentTiming(JudgeFrameType frameType, float offsetJudgeTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B7:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp s1, s8
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B7;

    B6:
        UnresolvedCall();
    }

    public static bool IsNotPublishMusicError(APIResult result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w9, #0x194
        if (ArmCondition.NE) goto B7;
        TailCall(System.String.op_Equality);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private static bool IsOverlapping(ValueTuple<float, float> note1, ValueTuple<float, float> note2)
    {
        // fcmp s0, s2
        if (ArmCondition.LS) goto B2;
        // fcmp s2, s0
        // fcmp s1, s2
        // fcmp s1, s3
        // fcmp s0, s3
        // fcmp s3, s1
        // cmp w9, #0
        return Result();

    B2:
        return Result();
    }

    public static void OpenNotPublishMusicErrorDialog(Action onNotPublish)
    {
        // Generated implementations: 1, 28 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public static void OpenStartLiveAPIErrorCancelDialog(Action callback)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void OpenStartLiveAPIErrorRetryCancelDialog(Action onRetry, Action onCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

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
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static float SafeCalcDisplayTime(float useTime, float eventSpeedRatio, float noteSpeedRatio)
    {
        return Result();
    }

    public static float ScreenDpiToInch(float distance)
    {
        _ = UnityEngine.Screen.dpi;
        return Result();
    }

}
