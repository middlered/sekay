// Sekai.Core.Live.SkillLogic
namespace Sekai.Core.Live;

class SkillLogic
{
    public SkillLogic()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    protected virtual void ActivateSkill(BaseSkillEffect skillEffect, float time, int skillGroupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B10;
        CallIndirect(x9);
        CallIndirect(x9);
        if (w0 == 0) goto B13;
        CallIndirect(x9);
        if (w0 == 0) goto B7;

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        return;

    B7:
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    protected virtual void ActivateSkillData(EventBase eventInfo, LiveScore score)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B28;
        if (w8 == 0) goto B29;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x21 == 0) goto B29;
        if (x8 == 0) goto B28;
        if (w8 == 0) goto B30;

    B36:
        if (x20 != 0) goto B24;
        goto B28;

    B30:
        if (w8 == 0) goto B33;
        if (x1 == 0) goto B12;

    B32:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B22;

    B16:
        if (x9 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;

    B19:
        if (x10 == 0) goto B28;
        if (ArmCondition.NE) goto B19;
        goto B37;

    B33:
        UnresolvedCall();
        if (x1 != 0) goto B32;

    B12:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B16;

    B22:

    B37:
        if (x20 == 0) goto B28;

    B24:
        Core.Live.LiveViewExt.UpdateSkill(/* … */);
        if (x8 == 0) goto B28;

    B39:
        // cmp w24, w9
        if (ArmCondition.GE) goto B42;
        if (x22 == 0) goto B28;
        CallIndirect(x10);
        // cmp w23, w9
        if (x8 != 0) goto B39;

    B28:
        UnresolvedCall();

    B42:

    B29:
        return;
    }

    public virtual float AddScore(INote note, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w22, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return Result();
    }

    private bool ContainsScoreUpSkill()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w20, w24
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        // cmp w0, #8
        // ccmp w8, #0, #4, ls
        if (ArmCondition.NE) goto B9;
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        // cmp w20, w24
        return Result();
    }

    protected int ConvertUserLiveIdToSkillSeed(string liveId)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToByteArray(/* … */);
        if (w8 == 0) goto B5;
        if (x20 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);
    }

    public virtual void ExcuteEvent(EventBase eventInfo, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        CallIndirect(x9);
        return;
    }

    public virtual float ScoreFactor(INote note, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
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

    B14:
        Core.Live.SkillLogic.ContainsScoreUpSkill(/* … */);
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B7;

    B18:
        // cmp w22, w8
        if (ArmCondition.GE) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        if (x23 == 0) goto B7;
        CallIndirect(x9);
        if (x24 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 != 0) goto B18;
        goto B7;

    B26:
        if (x0 == 0) goto B7;

    B4:
        // cmp w22, w8
        if (ArmCondition.GE) goto B49;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B30:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s0, s9
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B50;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B30;

    B48:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:
        return Result();

    B50:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B49;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual void Setup(LiveBootDataBase bootData, LiveViewBase[] liveViews, EventBase[] eventArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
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

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B21;
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        goto B6;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if (w23 == 0) goto B29;
        if (w8 == 0) goto B27;
        // cmp w23, w8
        if (ArmCondition.LT) goto B12;
        goto B29;

    B27:
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.GE) goto B29;

    B12:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B21;
        if (w9 != 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B21;

    B28:
        UnresolvedCall();
        if (x23 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.InsertRange(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w19 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterEventSkillScoreUpLimit(/* … */);
        TailCall(Unresolved);

    B33:
        return;

    B21:
        UnresolvedCall();
    }

    protected void SetupEventSkillScoreUpLimit(int playEventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterEventSkillScoreUpLimit(/* … */);
        TailCall(Unresolved);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public virtual void Update(MusicScoreInfo currentFrameInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        goto B5;

    B4:
        if (x0 == 0) goto B10;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp s0, s1
        if (ArmCondition.HI) goto B4;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        goto B4;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public virtual ValueTuple<NoteResult, NoteResultDescription> UpdateResult(ValueTuple<NoteResult, NoteResultDescription> result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return Result();
    }

}
