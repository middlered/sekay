// Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase
namespace Sekai.MusicScoreMaker.Ingame.Models;

class MusicScoreNoteBase
{
    public MusicScoreNoteBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public MusicScoreNoteBase(int id, long ticks, int laneStart, int laneEnd, NoteCategory category, NoteType type = (NoteType)0, float speedRatio = 1, NoteLineType noteLineType = (NoteLineType)0, MusicScoreNoteBase.NoteBaseType noteBaseType = (MusicScoreNoteBase.NoteBaseType)1, bool isSkip = false, NoteDirection direction = (NoteDirection)0, int previousConnectionId = -1, int nextConnectionId = -1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public NoteOperation CalcMoveOperation(SelectedTargetOperation selectedTargetOperation, MusicScoreMakerData MusicScoreMakerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B22;
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ApplyNoteTicksDeltaWithConnectionConstraint(/* … */);

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B14;
        // cmp w8, #2
        if (ArmCondition.LO) goto B15;

    B9:
        if (ArmCondition.EQ) goto B18;
        // cmp w8, #3
        if (ArmCondition.NE) goto B23;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneEnd(/* … */);
        goto B21;

    B14:
        // cmp w8, #2
        if (ArmCondition.HS) goto B9;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneStart(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneEnd(/* … */);
        goto B21;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneStart(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public MusicScoreNoteBase Clone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void FindConnectedNotes(Dictionary<int, MusicScoreNoteBase> noteIdCache, List<MusicScoreNoteBase> result, bool isSkip = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x22 == 0) goto B22;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B14;

    B10:
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindPrevNote(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        // cmn w8, #1
        if (ArmCondition.NE) goto B10;

    B12:
        // cmp w24, #2
        if (ArmCondition.GE) goto B15;
        goto B17;

    B14:
        // cmp w24, #2
        if (ArmCondition.LT) goto B17;

    B15:

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w27, w23
        if (ArmCondition.NE) goto B16;

    B17:

    B18:
        UnresolvedCall();
        // cmn w8, #1
        if (ArmCondition.EQ) goto B21;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindNextNote(/* … */);
        if (x0 == 0) goto B21;
        goto B18;

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public MusicScoreNoteBase FindEndNote(Dictionary<int, MusicScoreNoteBase> noteIdCache)
    {
    B1:
        if (x0 == 0) goto B5;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B4;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindNextNote(/* … */);
        if (x0 != 0) goto B1;

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public MusicScoreNoteBase FindNextNote(Dictionary<int, MusicScoreNoteBase> noteIdCache, bool isSkip = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B10;
        if (x19 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B10;
        if (w20 == 0) goto B9;
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindNextNote(/* … */);

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public MusicScoreNoteBase FindPrevNote(Dictionary<int, MusicScoreNoteBase> noteIdCache, bool isSkip = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B10;
        if (x19 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B10;
        if (w20 == 0) goto B9;
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindPrevNote(/* … */);

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public MusicScoreNoteBase FindStartNote(Dictionary<int, MusicScoreNoteBase> noteIdCache)
    {
    B1:
        if (x0 == 0) goto B5;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B4;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindPrevNote(/* … */);
        if (x0 != 0) goto B1;

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private static MusicScoreNoteBase FromNoteBase(NoteBase noteBase, Func<int> newId, List<MusicScoreInfo> sortedMusicScoreInfos)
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
        if (x19 == 0) goto B52;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgressSorted(/* … */);
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B33;

    B7:
        // cmp w9, w11
        if (ArmCondition.LO) goto B9;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B34;

    B9:
        // cmp w9, w11
        if (ArmCondition.LO) goto B11;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B35;

    B11:
        // cmp w9, w11
        if (ArmCondition.LO) goto B13;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B36;

    B13:
        // cmp w9, w11
        if (ArmCondition.LO) goto B15;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B37;

    B15:
        // cmp w9, w11
        if (ArmCondition.LO) goto B17;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B38;

    B17:
        // cmp w9, w11
        if (ArmCondition.LO) goto B19;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B39;

    B19:
        // cmp w9, w11
        if (ArmCondition.LO) goto B21;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B40;

    B21:
        // cmp w9, w11
        if (ArmCondition.LO) goto B23;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B41;

    B23:
        // cmp w9, w11
        if (ArmCondition.LO) goto B25;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B43;

    B25:
        // cmp w9, w11
        if (ArmCondition.LO) goto B27;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B44;

    B27:
        // cmp w9, w11
        if (ArmCondition.LO) goto B29;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B45;

    B29:
        // cmp w9, w11
        if (ArmCondition.LO) goto B31;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B32;

    B31:
        // cmp w9, w11
        if (ArmCondition.HS) goto B42;

    B32:
        goto B48;

    B33:
        goto B46;

    B34:
        goto B48;

    B35:
        goto B47;

    B36:
        goto B46;

    B37:
        goto B46;

    B38:
        goto B46;

    B39:
        goto B46;

    B40:
        goto B46;

    B41:
        goto B46;

    B42:
        // cmp x9, x10
        goto B46;

    B43:
        goto B46;

    B44:
        goto B46;

    B45:

    B46:

    B47:

    B48:
        CallIndirect(x9);
        if (x20 == 0) goto B52;
        CallIndirect(x8);
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();

    B51:
        // cmp w22, #7
        // cmp w22, #6
        // cmp w11, #0
        // tst w10, w9
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B52:
        UnresolvedCall();
    }

    public static MusicScoreNoteBase[] FromNoteBaseArray(NoteBase noteBase, Func<int> getNewId, List<MusicScoreInfo> sortedMusicScoreInfos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FromNoteBase(/* … */);
        if (x21 == 0) goto B23;
        if (x9 == 0) goto B5;
        // cmp w1, #2
        if (ArmCondition.GE) goto B11;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (x23 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B8:
        if (w8 == 0) goto B24;
        UnresolvedCall();

    B10:
        return Result();

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (x23 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B14:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B17:
        // cmp x24, x8
        if (ArmCondition.GE) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FromNoteBase(/* … */);
        if (x0 == 0) goto B23;
        if (x23 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        // cmp x24, x8
        if (ArmCondition.HS) goto B24;
        UnresolvedCall();
        if (x0 != 0) goto B17;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MusicScoreNoteBase[] FromNoteBaseArray(NoteBase noteBase, Func<int> getNewId, MusicScoreInfo[] musicScoreInfoArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSortedMusicScoreInfoList(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FromNoteBaseArray);
    }

    private static NoteBase GenerateNote(MusicScoreNoteBase noteBase, LiveBundleBuildData bundleBuildData, MusicScoreInfo musicScoreInfo, LongNote longNote)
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
        if (x20 == 0) goto B57;
        // cmp w8, #0xd
        if (ArmCondition.HI) goto B58;
        TailJumpIndirect(x10);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        LiveUtility.GetLaneOffset(/* … */);
        UnresolvedCall();
        CallConstructor<Live.NormalNote>(/* … */);
        if (x21 != 0) goto B52;
        goto B57;
        UnresolvedCall();
        CallConstructor<Live.FrictionHideNote>(/* … */);
        if (x21 != 0) goto B52;
        goto B57;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        LiveUtility.GetLaneOffset(/* … */);
        UnresolvedCall();
        CallConstructor<Live.ConnectionNote>(/* … */);
        if (x21 != 0) goto B42;
        goto B57;
        UnresolvedCall();
        CallConstructor<Live.GuideEndNote>(/* … */);
        if (x21 != 0) goto B52;
        goto B57;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B19;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B55;

    B19:
        UnresolvedCall();
        CallConstructor<Live.GuideNote>(/* … */);
        if (x21 != 0) goto B52;
        goto B57;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        LiveUtility.GetLaneOffset(/* … */);
        if (x22 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<Live.FlickNote>(/* … */);
        if (x21 != 0) goto B52;
        goto B57;
        if (x22 == 0) goto B57;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        LiveUtility.ScreenDpiToInch(/* … */);
        LiveUtility.GetLaneOffset(/* … */);
        UnresolvedCall();
        CallConstructor<Live.FrictionFlickNote>(/* … */);
        if (x21 != 0) goto B52;
        goto B57;
        UnresolvedCall();
        CallConstructor<Live.FrictionLongNote>(/* … */);
        if (x21 != 0) goto B52;
        goto B57;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        LiveUtility.GetLaneOffset(/* … */);
        UnresolvedCall();
        CallConstructor<Live.LongNote>(/* … */);
        if (x21 != 0) goto B52;
        goto B57;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        LiveUtility.GetLaneOffset(/* … */);
        UnresolvedCall();
        CallConstructor<Live.HiddenConnectionNote>(/* … */);
        if (x21 != 0) goto B42;
        goto B57;
        UnresolvedCall();
        CallConstructor<Live.GuideHiddenConnectionNote>(/* … */);
        if (x21 == 0) goto B57;

    B42:
        CallIndirect(x9);
        if (x19 == 0) goto B54;
        Live.LongNote.AddConnectionNote(/* … */);
        goto B54;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        LiveUtility.GetLaneOffset(/* … */);
        UnresolvedCall();
        CallConstructor<Live.LongHoldCombo>(/* … */);
        if (x21 == 0) goto B57;
        CallIndirect(x9);
        if (x19 == 0) goto B54;
        Live.LongNote.AddHoldCombo(/* … */);
        goto B54;
        UnresolvedCall();
        CallConstructor<Live.FrictionNote>(/* … */);
        if (x21 != 0) goto B52;
        goto B57;
        UnresolvedCall();
        CallConstructor<Live.FrictionHideLongNote>(/* … */);
        if (x21 == 0) goto B57;

    B52:
        CallIndirect(x9);
        if (x19 == 0) goto B54;
        Live.LongNote.AddNoteListAndSetupChildNote(/* … */);
        CallIndirect(x9);

    B54:
        return Result();

    B55:
        UnresolvedCall();
        CallConstructor<Live.GuideEndNote>(/* … */);
        if (x21 == 0) goto B57;
        CallIndirect(x9);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.SetParent(/* … */);
        goto B54;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public NoteOperation GetCurrentNoteOperation()
    {
        return Result();
    }

    public void SetData(NoteOperation noteData)
    {
        return;
    }

    private static void SetParent(LongNote longNote, NoteBase note)
    {
        if (x0 == 0) goto B3;
        Live.LongNote.AddNoteListAndSetupChildNote(/* … */);
        if (x20 == 0) goto B4;
        TailJumpIndirect(x3);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public NoteBase ToNoteBase(LiveBundleBuildData bundleBuildData, List<MusicScoreNoteBase> noteArray, MusicScoreInfo[] musicScoreInfos, MusicScoreMakerData musicScoreMakerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B5;

    B4:
        return Result();

    B5:
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GenerateMusicScoreInfoFromTicks(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.GenerateNote(/* … */);
        // cmn w27, #1
        if (ArmCondition.EQ) goto B4;
        if (x23 == 0) goto B11;
        // cmp w10, w9
        if (ArmCondition.LO) goto B22;
        // cmp x8, x1
        if (ArmCondition.NE) goto B22;

    B11:
        if (x21 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;
        goto B15;

    B14:
        // cmp w25, w8
        if (ArmCondition.GE) goto B4;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B21;
        // cmp w8, w27
        if (ArmCondition.NE) goto B14;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GenerateMusicScoreInfoFromTicks(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.GenerateNote(/* … */);
        // cmn w27, #1
        if (ArmCondition.EQ) goto B4;
        goto B14;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public void UpdateConnectedNotes(Dictionary<int, MusicScoreNoteBase> noteIdCache)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes);
    }

    public List<MusicScoreNoteBase> get_ConnectedNotes()
    {
        return Result();
    }

    public bool get_IsConnectedFirst()
    {
        // cmn w8, #1
        if (ArmCondition.EQ) goto B2;
        return Result();

    B2:
        // cmn w8, #1
        return Result();
    }

    public bool get_IsConnectedLast()
    {
        // cmn w8, #1
        if (ArmCondition.EQ) goto B2;
        // cmn w8, #1
        return Result();

    B2:
        return Result();
    }

    public bool get_IsSingle()
    {
        // cmn w8, #1
        if (ArmCondition.EQ) goto B2;
        return Result();

    B2:
        // cmn w8, #1
        return Result();
    }

    private void set_ConnectedNotes(List<MusicScoreNoteBase> value)
    {
        TailCall(Unresolved);
    }

}
