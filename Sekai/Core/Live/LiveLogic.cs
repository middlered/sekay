// Sekai.Core.Live.LiveLogic
namespace Sekai.Core.Live;

class LiveLogic
{
    public LiveLogic(LiveBundleBuildData data)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = NativeInput.Fingers;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private void AddCheckLongInputedNormalNoteTouch(ref NoteBase judgmentNote, ref NoteBase note, ref LiveLogic.InputTmp activeInput, ref bool isConnection, ref bool isJudged, ref int touchId)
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
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B16;
        if (x27 == 0) goto B46;
        Core.Live.LiveLogic.ConvertLaneBy(/* … */);
        if (x26 == 0) goto B46;
        CallIndirect(x9);
        if (w0 == 0) goto B19;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.GT) goto B13;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp d0, d1
        if (ArmCondition.LE) goto B19;

    B13:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        UnresolvedCall();
        goto B45;

    B16:
        if (x27 == 0) goto B46;
        Core.Live.LiveLogic.ConvertLaneBy(/* … */);
        if (x26 == 0) goto B46;
        CallIndirect(x9);
        if (w0 != 0) goto B36;

    B19:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x25 == 0) goto B46;
        // cmp w11, w10
        if (ArmCondition.LO) goto B27;
        // cmp x9, x8
        if (ArmCondition.NE) goto B27;
        if (x8 == 0) goto B46;
        Core.Live.LiveLogic.ConvertLaneBy(/* … */);
        CallIndirect(x9);
        if (w0 != 0) goto B44;
        if (x25 == 0) goto B46;

    B27:
        // cmp w11, w10
        if (ArmCondition.LO) goto B32;
        // cmp x9, x8
        if (ArmCondition.NE) goto B32;
        if (x8 == 0) goto B46;
        Core.Live.LiveLogic.ConvertLaneBy(/* … */);
        CallIndirect(x9);
        if (w0 != 0) goto B44;
        if (x25 == 0) goto B46;

    B32:
        _ = Live.NoteBase.Result;
        if (w0 != 0) goto B39;
        if (x26 == 0) goto B46;
        Core.Live.LiveLogic.ConvertLaneBy(/* … */);
        if (x25 == 0) goto B46;
        CallIndirect(x9);
        if (w0 == 0) goto B39;

    B36:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        UnresolvedCall();
        goto B45;

    B39:
        if (x22 == 0) goto B45;
        // cmp w11, w10
        if (ArmCondition.LO) goto B45;
        // cmp x9, x8
        if (ArmCondition.NE) goto B45;
        if (x25 == 0) goto B46;
        Core.Live.LiveLogic.ConvertLaneBy(/* … */);
        CallIndirect(x9);
        if (w0 == 0) goto B45;

    B44:

    B45:
        return;

    B46:
        UnresolvedCall();
    }

    private void AddCheckSingleInputedNormalNoteTouch(ref NoteBase judgmentNote, ref NoteBase note, ref LiveLogic.InputTmp activeInput, ref bool isConnection, ref bool isJudged, ref int touchId)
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
        if (x26 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B30;
        Core.Live.LiveLogic.ConvertLaneBy(/* … */);
        CallIndirect(x9);
        if (w0 != 0) goto B17;

    B7:
        if (x26 == 0) goto B19;
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B15;

    B10:
        // cmp w11, w10
        if (ArmCondition.LO) goto B19;
        // cmp x9, x8
        if (ArmCondition.NE) goto B19;
        if (x8 == 0) goto B30;
        Core.Live.LiveLogic.ConvertLaneBy(/* … */);
        CallIndirect(x9);
        if (w0 != 0) goto B17;
        goto B19;

    B15:
        if (x8 == 0) goto B30;
        Core.Live.LiveLogic.ConvertLaneBy(/* … */);
        CallIndirect(x9);
        if (w0 == 0) goto B18;

    B17:
        goto B29;

    B18:
        if (x26 != 0) goto B10;

    B19:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B26;
        if (x10 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B29;

    B26:
        if (x10 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    private void AllocateInputJudgableEachNotes()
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
        if (x0 == 0) goto B61;
        goto B6;

    B4:
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B61;

    B6:
        // cmp w20, w8
        if (ArmCondition.GE) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B61;
        // cmp w22, #1
        if (ArmCondition.PL) goto B12;
        goto B5;

    B10:
        Core.Live.LiveLogic.AddCheckLongInputedNormalNoteTouch(/* … */);

    B11:
        // cmp w22, #0
        if (ArmCondition.LE) goto B59;

    B12:
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B25;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B16;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B25;

    B16:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B25;
        if (x27 == 0) goto B61;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LT) goto B27;

    B19:
        if (x21 == 0) goto B61;
        CallIndirect(x9);
        if (w0 == 0) goto B28;
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B61;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        Core.Live.LiveLogic.AddCheckSingleInputedNormalNoteTouch(/* … */);
        goto B11;

    B25:
        if (x27 == 0) goto B61;
        // fcmp s0, #0.0
        if (ArmCondition.GE) goto B19;

    B27:
        if (x21 == 0) goto B61;

    B28:
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B11;
        // cmp w9, w11
        if (ArmCondition.LO) goto B32;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B40;

    B32:
        // cmp w9, w11
        if (ArmCondition.LO) goto B34;

    B33:
        // cmp x11, x10
        if (ArmCondition.EQ) goto B44;

    B34:
        // cmp w9, w11
        if (ArmCondition.LO) goto B11;

    B35:
        // cmp x9, x10
        if (ArmCondition.NE) goto B11;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B38;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B56;

    B38:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B56;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        goto B57;

    B40:
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B42;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B48;

    B42:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B48;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        goto B49;

    B44:
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B46;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B52;

    B46:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B52;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        goto B53;

    B48:

    B49:
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B58;
        // cmp w9, w11
        if (ArmCondition.HS) goto B33;
        goto B34;

    B52:

    B53:
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B58;
        // cmp w9, w11
        if (ArmCondition.LO) goto B11;
        goto B35;

    B56:

    B57:
        CallIndirect(x9);
        if (w0 == 0) goto B11;

    B58:
        goto B11;

    B59:
        // tst w9, w8
        if (ArmCondition.EQ) goto B5;
        if (x0 != 0) goto B4;

    B61:
        UnresolvedCall();

    B62:
        return;
    }

    private float CalcNoteSpeedRatio(float currentProgress, float noteProgress)
    {
        // fcmp s1, s0
        if (ArmCondition.LS) goto B15;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (w9 == 0) goto B24;
        if ((w9 & (1UL << 31)) != 0) goto B21;
        // fcmp s4, s0
        goto B8;

    B6:

    B7:
        // cmp w10, w9
        if (ArmCondition.GT) goto B19;

    B8:
        // cmp w9, w10
        if (ArmCondition.EQ) goto B17;
        // fcmp s4, s0
        if (ArmCondition.MI) goto B7;
        // fcmp s4, s1
        if ((w12 & (1UL << 0)) == 0) goto B13;
        if (ArmCondition.GT) goto B18;
        goto B6;

    B13:
        if (ArmCondition.GT) goto B21;
        goto B6;

    B15:

    B16:
        return Result();

    B17:
        if ((w12 & (1UL << 0)) == 0) goto B16;

    B18:
        goto B20;

    B19:
        if ((w12 & (1UL << 0)) == 0) goto B21;

    B20:
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B22;

    B21:
        return Result();

    B22:
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    private float CalcTimeOffset(NoteBase noteInfo)
    {
        if (x1 == 0) goto B4;
        Core.Live.LiveLogic.CalcNoteSpeedRatio(/* … */);
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Continue(float time)
    {
        if (w8 == 0) goto B2;

    B2:
        Core.Live.LiveLogic.RefreshInput(/* … */);
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    private float ConvertLaneBy(ref NoteBase note, ref LiveLogic.InputTmp input)
    {
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B9;

    B4:
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        TailCall(Sekai.Core.Live.LiveLogic.GetJudgmentLane);

    B9:
        if (x8 == 0) goto B12;

    B10:
        return Result();

    B11:
        if (x8 != 0) goto B10;

    B12:
        UnresolvedCall();
    }

    private void CreateLiveTouch(int touchId, float musicTime, ref Touch processTouch, out LiveTouch liveTouch, TouchPhase phase)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.screenPosition;
        if (x0 != 0) goto B6;
        goto B46;

    B4:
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
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.screenPosition;
        if (x0 == 0) goto B46;

    B6:
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        if (x24 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B18;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.time;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        if (x24 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp d14, d0
        if (ArmCondition.PL) goto B18;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B46;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B40;

    B18:
        if (w8 == 0) goto B21;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.phase;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B22;
        goto B30;

    B21:
        UnresolvedCall();
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.phase;
        // cmp w0, #1
        if (ArmCondition.NE) goto B30;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        if (x24 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B41;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.time;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B30:
        if (w8 != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (x8 == 0) goto B46;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        if (x25 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B39;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        if (x23 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B39:

    B40:
        CallConstructor<Live.LiveTouch>(/* … */);
        return;

    B41:
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.time;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B32;
        goto B31;

    B46:
        UnresolvedCall();
    }

    private void EvaluateJudgment()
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

    B2:
        if (x20 == 0) goto B73;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x22 == 0) goto B73;
        goto B13;

    B9:

    B10:
        if (x0 == 0) goto B73;
        UnresolvedCall();

    B12:
        if (x22 == 0) goto B73;

    B13:
        // cmp w20, w8
        if (ArmCondition.GE) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B73;
        if (x23 == 0) goto B73;
        if (w8 == 0) goto B12;

    B18:
        // cmp w22, w8
        if (ArmCondition.GE) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B73;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B22;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B24;

    B22:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B24;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        goto B25;

    B24:

    B25:
        CallIndirect(x9);
        CallIndirect(x9);
        if (w0 == 0) goto B27;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.NE) goto B33;

    B27:
        if (x0 == 0) goto B73;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B31;
        if (x0 == 0) goto B73;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B33;

    B31:
        if (x0 == 0) goto B73;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B33:
        if (x0 == 0) goto B73;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x23 != 0) goto B18;
        goto B73;

    B36:
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Clear(/* … */);
        goto B10;

    B39:
        goto B41;

    B40:
        if (x22 == 0) goto B73;

    B41:
        // cmp w20, w8
        if (ArmCondition.GE) goto B68;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B73;
        if (ArmCondition.MI) goto B50;
        if (x26 == 0) goto B74;

    B46:
        if (x0 == 0) goto B73;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, w9
        // cmp w22, #0
        if (ArmCondition.GT) goto B46;
        if ((w23 & (1UL << 0)) != 0) goto B51;
        goto B65;

    B50:
        if (x26 == 0) goto B73;

    B51:
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B65;
        if (w8 == 0) goto B56;
        if (w8 == 0) goto B57;

    B54:
        UnresolvedCall();
        // fcmp d0, d9
        if (ArmCondition.NE) goto B58;

    B55:
        // tst x8, #1
        goto B59;

    B56:
        UnresolvedCall();
        if (w8 != 0) goto B54;

    B57:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp d0, d9
        if (ArmCondition.EQ) goto B55;

    B58:

    B59:
        // fcmp d0, d1
        if (x28 == 0) goto B65;
        // cmp w8, #1
        if (ArmCondition.LT) goto B65;

    B62:
        if (x0 == 0) goto B73;
        CallIndirect(x9);
        // cmp x27, x8
        if (ArmCondition.LT) goto B62;
        if (x26 == 0) goto B73;

    B65:
        UnityEngine.InputSystem.InputExtensions.IsEndedOrCanceled(/* … */);
        if (w0 == 0) goto B40;
        if (x0 == 0) goto B73;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B40;

    B68:
        UnresolvedCall();
        if (w0 == 0) goto B71;
        // cmp w2, #1
        if (ArmCondition.LT) goto B72;
        System.Array.Clear(/* … */);
        goto B72;

    B71:

    B72:
        return;

    B73:
        UnresolvedCall();

    B74:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    private void ExcuteEvent(EventBase eventInfo)
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        CallIndirect(x10);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        return;

    B4:
        UnresolvedCall();
    }

    private float GetJudgmentLane(Vector3 touchPosition, bool checkJudgmentY)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B38;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B38;
        if (w9 == 0) goto B39;
        if (w19 == 0) goto B9;
        // fcmp s11, s0
        if (ArmCondition.MI) goto B37;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B38;

    B11:
        if (w9 == 0) goto B39;
        // fcmp s10, s0
        if (ArmCondition.MI) goto B37;
        if (w9 != 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B38;

    B15:
        if (x9 == 0) goto B39;
        // fcmp s10, s0
        if (ArmCondition.MI) goto B37;
        if (w8 != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B38;
        // cmp x21, x10
        if (ArmCondition.GE) goto B27;
        if (w9 != 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B38;

    B23:
        // cmp x21, x9
        if (ArmCondition.HS) goto B39;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B30;
        if (w8 != 0) goto B19;
        goto B18;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();
        if (x8 == 0) goto B38;

    B29:
        goto B37;

    B30:
        if (w21 == 0) goto B36;
        if (w9 != 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B38;

    B33:
        // cmp w9, w10
        if (ArmCondition.HS) goto B39;
        // cmp w21, w10
        if (ArmCondition.HS) goto B39;
        goto B37;

    B36:

    B37:
        return Result();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    private void InitializeUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        return;

    B9:
        UnresolvedCall();
    }

    private bool IsJudgeTimingTimeOffsetHighSpeedNote(float timeOffset, ref NoteBase note)
    {
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B3;
        return Result();

    B3:
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (x8 == 0) goto B9;
        // fcmp s0, s2
        if (ArmCondition.LE) goto B8;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool IsJudgeTimingTimeOffsetNote(float timeOffset, ref NoteBase note)
    {
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        if (x8 == 0) goto B6;
        // fcmp s0, s2
        if (ArmCondition.LE) goto B5;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private void Judgment()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        Core.Live.LiveLogic.AllocateInputJudgableEachNotes(/* … */);
        Core.Live.LiveLogic.OverlapJudgmentSorting(/* … */);
        Core.Live.LiveLogic.LeaveNotesFastGeneration(/* … */);
        Core.Live.LiveLogic.PickUpNotBeginInputNotes(/* … */);
        TailCall(Sekai.Core.Live.LiveLogic.EvaluateJudgment);

    B8:
        UnresolvedCall();
    }

    private void LeaveNotesFastGeneration()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B80;
        if (ArmCondition.MI) goto B79;
        goto B6;

    B5:
        // cmp w20, #0
        if (ArmCondition.LE) goto B79;

    B6:
        if (x0 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        if (ArmCondition.PL) goto B14;
        goto B5;

    B11:
        if (x24 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B13:
        if (ArmCondition.MI) goto B5;

    B14:
        if (x0 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B80;
        if (x0 == 0) goto B80;
        // cmp w8, #2
        if (ArmCondition.LT) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B80;
        if (x8 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B35;
        _ = Live.NoteBase.Result;
        if (w0 != 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (x0 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.Live.LiveLogic.ConvertLaneBy(/* … */);
        if (x24 != 0) goto B32;
        goto B80;

    B26:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B80;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B29;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B31;

    B29:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B31;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        goto B32;

    B31:

    B32:
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        if (x0 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B35:
        if (x0 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B80;
        if (x8 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B53;
        _ = Live.NoteBase.Result;
        if (w0 != 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;
        if (x0 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.Live.LiveLogic.ConvertLaneBy(/* … */);
        if (x25 != 0) goto B50;
        goto B80;

    B44:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B80;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B47;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B49;

    B47:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B49;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        goto B50;

    B49:

    B50:
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B53;
        if (x0 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B53:
        if (x24 == 0) goto B80;
        if (x25 == 0) goto B80;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B60;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B58;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B64;

    B58:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B64;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        goto B65;

    B60:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.LT) goto B62;
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.LE) goto B74;

    B62:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B11;
        goto B71;

    B64:

    B65:
        CallIndirect(x9);
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B67;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B69;

    B67:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B69;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        goto B70;

    B69:

    B70:
        CallIndirect(x9);
        // fcmp s8, s0
        if (ArmCondition.MI) goto B11;

    B71:
        if (x24 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 != 0) goto B76;
        goto B80;

    B74:
        if (x23 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B80;

    B76:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        goto B13;

    B79:
        return;

    B80:
        UnresolvedCall();
    }

    public void OnAutoInput()
    {
        if (x8 == 0) goto B10;
        goto B3;

    B2:
        if (x8 == 0) goto B10;

    B3:
        // cmp w21, w9
        if (ArmCondition.GE) goto B9;
        if (ArmCondition.HS) goto B11;
        if (x20 == 0) goto B10;
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B2;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B9;
        CallIndirect(x9);
        goto B2;

    B9:
        return;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private void OnDamage(NoteBase noteInfo)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    public void OnInput()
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

    B2:
        if (x21 == 0) goto B61;
        UnresolvedCall();
        if (w0 == 0) goto B31;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        if (w8 == 0) goto B32;

    B7:
        _ = NativeInput.ActiveTouches;
        UnityEngine.InputSystem.Utilities.ReadOnlyArray<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x0 == 0) goto B61;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        goto B13;

    B10:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.time;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.phase;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B61;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B12:
        // cmp x24, w8, sxtw
        if (ArmCondition.GE) goto B34;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        if (x21 == 0) goto B61;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        if (x21 == 0) goto B61;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.time;
        // fcmp d0, d8
        if (ArmCondition.LT) goto B12;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        if (x21 == 0) goto B61;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #3
        if (ArmCondition.EQ) goto B33;
        Core.Live.LiveLogic.TouchExecution(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B27:
        Core.Live.LiveLogic.TouchExecution(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.time;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.phase;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B61;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B12;

    B31:
        if (w8 != 0) goto B7;

    B32:
        UnresolvedCall();
        goto B7;

    B33:

    B34:
        // cmp w8, #1
        if (ArmCondition.LT) goto B60;
        goto B39;

    B36:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.time;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.screenPosition;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B61;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B38:
        // cmp x24, x8
        if (ArmCondition.GE) goto B60;

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        if (x21 == 0) goto B61;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B50;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.phase;
        UnityEngine.InputSystem.InputExtensions.IsEndedOrCanceled(/* … */);
        if (w8 == 0) goto B54;
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        if (x21 == 0) goto B61;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B38;

    B50:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.time;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.screenPosition;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B61;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B38;

    B54:
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        if (x21 == 0) goto B61;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.time;
        // fcmp d0, d8
        if (ArmCondition.LE) goto B38;
        if (w8 != 0) goto B36;
        UnresolvedCall();
        goto B36;

    B60:
        Core.Live.LiveLogic.Judgment(/* … */);
        return;

    B61:
        UnresolvedCall();
    }

    private void OnJudgmentNote(NoteBase noteInfo)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    private void OnProcessTouch(ref LiveTouch processTouch, ref int activeInputCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        // cmp w8, #0x7f
        if (ArmCondition.GT) goto B8;
        if (x9 == 0) goto B11;
        // cmp w8, w10
        if (ArmCondition.HS) goto B12;
        if (x1 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnresolvedCall();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private void OnSpawnNote(NoteBase noteInfo)
    {
        if (x20 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnUnSpawnNote(NoteBase noteInfo)
    {
        if (x20 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnUpdate(float scoreInfoTime, double currentGameTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.GT) goto B24;
        if (x0 == 0) goto B26;
        Live.MusicScore.Update(/* … */);
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        SoundManager.SetVolumeSEPlayer(/* … */);

    B7:
        Core.Live.LiveLogic.InitializeUpdate(/* … */);
        if (x8 == 0) goto B26;

    B9:
        // cmp x21, x9
        if (ArmCondition.GE) goto B13;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x8 != 0) goto B9;
        goto B26;

    B13:
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        Core.Live.LiveLogic.UpdateNote(/* … */);
        if (x8 == 0) goto B26;
        if (w8 != 0) goto B19;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B19;
        CP.SystemUtility.SafeCallback(/* … */);
        // cmp w8, #3
        if (ArmCondition.LT) goto B19;
        CP.SystemUtility.SafeCallback(/* … */);

    B19:
        if (x8 == 0) goto B26;
        // cmp w9, w8
        if (ArmCondition.NE) goto B24;
        if (x8 == 0) goto B26;
        // cmp w9, w8
        if (ArmCondition.NE) goto B24;
        if (w8 == 0) goto B25;

    B24:
        return;

    B25:
        CP.SystemUtility.SafeCallback(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    private void OnUpdateCombo(NoteBase noteInfo)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    private ValueTuple<NoteResult, NoteResultDescription> OnUpdateResult(ValueTuple<NoteResult, NoteResultDescription> result)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    private void OnUpdateScore(NoteBase noteInfo)
    {
        if (x0 == 0) goto B2;
        // cmp w8, #0
        TailJumpIndirect(x4);

    B2:
        UnresolvedCall();
    }

    private void OverlapJudgmentSorting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B129;
        if (ArmCondition.MI) goto B130;
        goto B6;

    B5:
        // cmp w9, #0
        if (ArmCondition.LE) goto B130;

    B6:
        if (x8 == 0) goto B129;
        if (ArmCondition.PL) goto B12;
        goto B5;

    B9:

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B11:
        // cmp w9, #0
        if (ArmCondition.LE) goto B5;

    B12:
        // cmp w8, w9
        if (ArmCondition.EQ) goto B11;
        if (x0 == 0) goto B129;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B129;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B129;
        if (x0 == 0) goto B129;
        // cmp w8, #2
        if (ArmCondition.NE) goto B32;
        if (x22 == 0) goto B129;
        if (x8 == 0) goto B129;
        // cmp w8, #2
        if (ArmCondition.NE) goto B32;

    B22:
        // cmp w23, w8
        if (ArmCondition.GE) goto B121;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B129;

    B25:
        // cmp w24, w8
        if (ArmCondition.GE) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x25, x8
        if (ArmCondition.EQ) goto B29;
        if (x0 != 0) goto B25;
        goto B129;

    B29:
        if (x0 != 0) goto B22;
        goto B129;

    B31:
        if (x0 == 0) goto B129;

    B32:
        if (ArmCondition.PL) goto B35;
        goto B11;

    B34:
        // cmp w23, #0
        if (ArmCondition.LE) goto B11;

    B35:
        if (x8 == 0) goto B129;
        if (x0 == 0) goto B129;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B129;
        if (x8 == 0) goto B129;
        // cmp w24, #1
        if (ArmCondition.MI) goto B34;
        goto B43;

    B41:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B42:
        // cmp w24, #1
        if (ArmCondition.LT) goto B34;

    B43:
        if (x22 == 0) goto B129;
        if (x0 == 0) goto B129;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x25, x8
        if (ArmCondition.NE) goto B42;
        if (x21 == 0) goto B129;
        if (x0 == 0) goto B129;
        // cmp w9, #1
        if (ArmCondition.LE) goto B51;
        if (x8 != 0) goto B53;
        goto B129;

    B51:
        if (x8 == 0) goto B129;
        // cmp w10, #2
        if (ArmCondition.LT) goto B42;

    B53:
        // cmp w10, #1
        if (ArmCondition.NE) goto B56;
        // cmp w9, #2
        if (ArmCondition.GE) goto B41;
        goto B57;

    B56:
        // cmp w9, #1
        // ccmp w10, #2, #8, eq
        if (ArmCondition.GE) goto B65;

    B57:
        if (x25 == 0) goto B129;
        if (x0 == 0) goto B129;
        // cmp w8, #1
        if (ArmCondition.NE) goto B66;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B62;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B99;

    B62:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B79;
        if (x8 == 0) goto B129;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        goto B101;

    B65:
        goto B120;

    B66:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B129;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B69;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B71;

    B69:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B71;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        goto B72;

    B71:

    B72:
        CallIndirect(x9);
        if (w0 != 0) goto B83;
        if (x0 == 0) goto B129;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B129;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B77;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B81;

    B77:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B81;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        goto B82;

    B79:
        if (x8 != 0) goto B100;
        goto B129;

    B81:

    B82:
        CallIndirect(x9);
        if (w0 == 0) goto B108;

    B83:
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B85;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B87;

    B85:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B87;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        goto B88;

    B87:

    B88:
        CallIndirect(x9);
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B90;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B92;

    B90:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B92;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        goto B93;

    B92:

    B93:
        CallIndirect(x9);
        // fcmp s8, s0
        if (ArmCondition.PL) goto B97;
        if (x0 == 0) goto B129;
        // cmp w8, #2
        if (ArmCondition.GE) goto B41;
        goto B42;

    B97:
        if (x0 != 0) goto B118;
        goto B129;

    B99:
        if (x8 == 0) goto B129;

    B100:

    B101:
        CallIndirect(x9);
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B103;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B109;

    B103:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B106;
        if (x8 == 0) goto B129;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        goto B111;

    B106:
        if (x8 != 0) goto B110;
        goto B129;

    B108:
        goto B42;

    B109:
        if (x8 == 0) goto B129;

    B110:

    B111:
        CallIndirect(x9);
        // fcmp s8, s0
        if (ArmCondition.PL) goto B116;
        if (x8 == 0) goto B129;
        if (x0 == 0) goto B129;
        // cmp w8, #1
        if (ArmCondition.GT) goto B41;
        goto B42;

    B116:
        if (x8 == 0) goto B129;
        if (x0 == 0) goto B129;

    B118:
        // cmp w8, #2
        if (ArmCondition.LT) goto B42;

    B120:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B42;

    B121:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.Live.LiveLogic.ConvertLaneBy(/* … */);
        if (x23 == 0) goto B129;
        CallIndirect(x9);
        Core.Live.LiveLogic.ConvertLaneBy(/* … */);
        CallIndirect(x9);
        // fcmp s8, s0
        if (ArmCondition.PL) goto B126;
        if (x24 == 0) goto B129;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x23 == 0) goto B129;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B10;

    B126:
        if (x0 == 0) goto B129;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B129;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 != 0) goto B9;

    B129:
        UnresolvedCall();

    B130:
        return;
    }

    private void PickUpNotBeginInputNotes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B28;
        if (ArmCondition.MI) goto B29;
        goto B6;

    B5:
        // cmp w20, #0
        if (ArmCondition.LE) goto B29;

    B6:
        if (x8 == 0) goto B28;
        // cmp w21, #1
        if (ArmCondition.PL) goto B11;
        goto B5;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B10:
        // cmp w21, #0
        if (ArmCondition.LE) goto B5;

    B11:
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B20;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B16;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.NE) goto B20;

    B16:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B20;
        if (x27 == 0) goto B28;
        CallIndirect(x9);
        Core.Live.LiveLogic.GetJudgmentLane(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LT) goto B10;
        goto B22;

    B20:
        if (x27 == 0) goto B28;
        // fcmp s0, #0.0
        if (ArmCondition.LT) goto B10;

    B22:
        if (x22 == 0) goto B28;
        CallIndirect(x9);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x0 != 0) goto B9;

    B28:
        UnresolvedCall();

    B29:
        return;
    }

    public void RefreshInput()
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

    B2:
        UnityEngine.Input.ResetInputAxes(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.InputSystem.InputSystem.devices;
        UnityEngine.InputSystem.Utilities.ReadOnlyArray<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.InputSystem.InputSystem.ResetDevice(/* … */);

    B6:
        UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        _ = UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<__Il2CppFullySharedGenericType>.Current;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B9:
        UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B10:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        if (w0 == 0) goto B15;
        // cmp w2, #1
        if (ArmCondition.LT) goto B16;
        System.Array.Clear(/* … */);
        goto B16;

    B15:

    B16:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (w8 == 0) goto B21;
        _ = NativeInput.ActiveTouches;
        // cmp w8, #1
        if (ArmCondition.GE) goto B22;
        goto B27;

    B21:
        UnresolvedCall();
        _ = NativeInput.ActiveTouches;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B22:

    B23:
        UnityEngine.InputSystem.Utilities.ReadOnlyArray<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.time;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.phase;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B23;

    B27:
        return;

    B28:
        UnresolvedCall();
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.InputSystem.Utilities.ReadOnlyArray.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetScoreLogic(ScoreLogic scoreLogic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x19 == 0) goto B7;
        CallIndirect(x9);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetSkillLogic(SkillLogic skillLogic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B6;
        CallIndirect(x9);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Setup(LiveBootDataBase bootData, LiveViewBase[] liveViews)
    {
        // Generated implementations: 1, 60 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B92;
        if (x8 != 0) goto B5;
        ApplicationLocalSettings.SetupLiveVolume(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B92;

    B5:
        if (x21 == 0) goto B92;
        if (x8 == 0) goto B92;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Live.LiveConfig.GetNoteDisplayOffsetTime(/* … */);
        Live.MusicScoreFactory.Create(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B92;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        goto B15;

    B12:
        if (w8 == 0) goto B25;

    B13:
        LiveUtility.CalculateMaxSimultaneousNotes(/* … */);
        CallIndirect(x9);

    B14:
        // cmp x24, x8
        if (ArmCondition.GE) goto B26;

    B15:
        if (x22 == 0) goto B14;
        // cmp w9, w11
        if (ArmCondition.LO) goto B18;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B12;

    B18:
        // cmp w9, w11
        if (ArmCondition.LO) goto B20;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B12;

    B20:
        // cmp w9, w11
        if (ArmCondition.LO) goto B22;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B12;

    B22:
        // cmp w9, w11
        if (ArmCondition.LO) goto B14;
        // cmp x8, x10
        if (ArmCondition.NE) goto B14;
        goto B12;

    B25:
        UnresolvedCall();
        goto B13;

    B26:
        if (x0 == 0) goto B92;
        Live.MusicScore.Update(/* … */);
        if (x8 == 0) goto B92;
        UnresolvedCall();
        if (x8 == 0) goto B92;
        UnresolvedCall();
        if (x8 == 0) goto B92;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x22 != 0) goto B36;
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B92;
        goto B40;

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B39:
        if (x8 == 0) goto B92;

    B40:
        // cmp w23, w9
        if (ArmCondition.GE) goto B84;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B92;
        CallIndirect(x9);
        if (x8 == 0) goto B92;
        // cmp w23, w9
        if (ArmCondition.HS) goto B98;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B92;
        CallIndirect(x9);
        if (x8 == 0) goto B92;
        // cmp w23, w9
        if (ArmCondition.HS) goto B98;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B92;
        CallIndirect(x9);
        if (x8 == 0) goto B92;
        // cmp w23, w9
        if (ArmCondition.HS) goto B98;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B92;
        CallIndirect(x9);
        if (x8 == 0) goto B92;
        // cmp w23, w9
        if (ArmCondition.HS) goto B98;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B92;
        CallIndirect(x9);
        if (x8 == 0) goto B92;
        // cmp w23, w9
        if (ArmCondition.HS) goto B98;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B92;
        CallIndirect(x9);
        if (x8 == 0) goto B92;
        // cmp w23, w9
        if (ArmCondition.HS) goto B98;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B92;
        CallIndirect(x9);
        if (x8 == 0) goto B92;
        // cmp w23, w9
        if (ArmCondition.HS) goto B98;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B92;
        UnresolvedCall();
        if (x8 == 0) goto B92;
        // cmp w23, w9
        if (ArmCondition.HS) goto B98;
        if (x8 == 0) goto B92;
        if (x0 == 0) goto B92;
        if (w8 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B69:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B74;
        goto B75;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B75;

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B77;
        UnresolvedCall();
        goto B69;

    B77:
        UnresolvedCall();
        goto B100;
        goto B81;
        goto B81;
        goto B81;

    B81:
        // cmp w1, #1
        if (ArmCondition.NE) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B39;
        UnresolvedCall();

    B84:
        if (x26 == 0) goto B92;

    B86:
        // cmp x24, x8
        if (ArmCondition.GE) goto B93;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B89;
        UnresolvedCall();
        UnresolvedCall();

    B89:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B99;
        // cmp x24, x8
        if (ArmCondition.HS) goto B98;
        UnresolvedCall();
        if (x26 != 0) goto B86;

    B92:
        UnresolvedCall();

    B93:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        Core.CameraUtility.GetFrontCamera(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B97;

    B97:
        Core.Live.LiveLogic.RefreshInput(/* … */);
        return;

    B98:
        UnresolvedCall();

    B99:
        UnresolvedCall();
        UnresolvedCall();

    B100:

    B101:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void TouchExecution(ref Touch touch, ref int activeInputCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.touchId;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.phase;
        _ = UnityEngine.InputSystem.EnhancedTouch.Touch.time;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Double.Equals(/* … */);
        if (w0 == 0) goto B13;
        // cmp w23, #5
        if (ArmCondition.HI) goto B13;
        // tst w8, w9
        if (ArmCondition.EQ) goto B11;
        return;

    B11:
        // tst w8, w9
        if (ArmCondition.EQ) goto B13;

    B13:
        Core.Live.LiveLogic.CreateLiveTouch(/* … */);
        Core.Live.LiveLogic.OnProcessTouch(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void UpdateEvent()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    private void UpdateJudgmentNoteArray(ref NoteBase noteInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void UpdateNote()
    {
        if (x8 == 0) goto B46;
        goto B3;

    B2:
        if (x8 == 0) goto B46;

    B3:
        // cmp w24, w9
        if (ArmCondition.GE) goto B23;
        if (ArmCondition.HS) goto B47;
        if (x21 == 0) goto B46;
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.NE) goto B9;
        // cmp w24, w8
        if (ArmCondition.NE) goto B2;
        goto B2;

    B9:
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B2;
        Core.Live.LiveLogic.CalcNoteSpeedRatio(/* … */);
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B12;
        goto B14;

    B12:
        // fcmp s8, #0.0
        if (ArmCondition.PL) goto B14;
        // fcmp s0, s1
        goto B17;

    B14:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B17;
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        // fcmp s0, s2
        if (ArmCondition.LE) goto B23;

    B17:
        CallIndirect(x9);
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B2;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        CallIndirect(x9);
        if (w0 == 0) goto B2;
        if (x0 == 0) goto B46;
        UnresolvedCall();
        goto B2;

    B23:
        if (x8 == 0) goto B46;
        goto B26;

    B25:
        if (x8 == 0) goto B46;

    B26:
        // cmp w24, w9
        if (ArmCondition.GE) goto B45;
        if (ArmCondition.HS) goto B47;
        if (x21 == 0) goto B46;
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.NE) goto B32;
        // cmp w24, w8
        if (ArmCondition.NE) goto B25;
        goto B25;

    B32:
        // fcmp s0, s1
        if (ArmCondition.GE) goto B37;
        Core.Live.LiveLogic.CalcNoteSpeedRatio(/* … */);
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B35:
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B37:
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B38:
        // fcmp s0, s2
        if (ArmCondition.LE) goto B25;

    B39:
        CallIndirect(x9);
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        CallIndirect(x9);
        if (w0 == 0) goto B25;
        if (x0 == 0) goto B46;
        UnresolvedCall();
        goto B25;

    B45:
        return;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
    }

    private void UpdateSkill()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x10);
        return;

    B2:
        UnresolvedCall();
    }

    public void add_OnFailure(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void add_OnFinished(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public bool get_IsAllPerfectCombo()
    {
        if (x8 == 0) goto B2;
        // cmp w9, w8
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsNotesAllFinished()
    {
        if (x8 == 0) goto B5;
        // cmp w9, w8
        if (ArmCondition.GE) goto B3;
        return Result();

    B3:
        if (x8 == 0) goto B5;
        // cmp w9, w8
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsPerfectCombo()
    {
        if (x8 == 0) goto B2;
        // cmp w9, w8
        return Result();

    B2:
        UnresolvedCall();
    }

    public LiveResult get_Result()
    {
        return Result();
    }

    public LiveScore get_Score()
    {
        if (x9 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_TapCount()
    {
        return Result();
    }

    public void remove_OnFailure(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void remove_OnFinished(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void set_Result(LiveResult value)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B4;
        // cmp w1, #2
        if (ArmCondition.NE) goto B3;
        CP.SystemUtility.SafeCallback(/* … */);

    B3:
        // cmp w1, #3
        if (ArmCondition.GE) goto B5;

    B4:
        return;

    B5:
        TailCall(CP.SystemUtility.SafeCallback);
    }

    private void set_TapCount(int value)
    {
        return;
    }

}
