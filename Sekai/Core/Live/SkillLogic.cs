// Sekai.Core.Live.SkillLogic
namespace Sekai.Core.Live;

class SkillLogic
{
    public SkillLogic()
    {
        TailCall(System.Object..ctor);
    }

    protected virtual void ActivateSkill(BaseSkillEffect skillEffect, float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        CallIndirect(x9);
        CallIndirect(x9);
        if (w0 == 0) goto B5;
        CallIndirect(x9);
        if (w0 == 0) goto B7;

    B5:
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
        if (x22 == 0) goto B29;
        if (x8 == 0) goto B28;
        if (w8 == 0) goto B30;

    B7:
        if (x19 != 0) goto B24;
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
        if (ArmCondition.LT) goto B7;

    B19:
        if (x10 == 0) goto B28;
        if (ArmCondition.NE) goto B19;
        goto B23;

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

    B23:
        if (x19 == 0) goto B28;

    B24:
        Core.Live.LiveViewExt.UpdateSkill(/* … */);
        if (x8 == 0) goto B28;

    B26:
        // cmp x21, x9
        if (ArmCondition.GE) goto B29;
        CallIndirect(x9);
        if (x8 != 0) goto B26;

    B28:
        UnresolvedCall();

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

    private bool IsScoreUpSkill()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        goto B5;

    B4:
        if (x0 == 0) goto B27;

    B5:
        // cmp w20, w22
        if (ArmCondition.GE) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        // cmp w0, #7
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        // cmp w0, #8
        if (ArmCondition.EQ) goto B4;

    B26:
        // cmp w20, w22
        return Result();

    B27:
        UnresolvedCall();
    }

    public virtual float ScoreFactor(INote note, LiveScore score)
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
        Core.Live.SkillLogic.IsScoreUpSkill(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B11;
        // fcmp s8, s0
        // fcmp s8, s1

    B11:
        return Result();
    }

    public virtual void Setup(LiveBootDataBase bootData, LiveViewBase[] liveViews, EventBase[] eventArray)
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
        UnresolvedCall();
        if (x20 == 0) goto B21;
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
        if (w22 == 0) goto B17;
        if (w8 == 0) goto B11;
        // cmp w22, w8
        if (ArmCondition.LT) goto B12;
        goto B17;

    B11:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.GE) goto B17;

    B12:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B21;
        if (w9 != 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B21;

    B15:
        UnresolvedCall();
        if (x22 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.InsertRange(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterEventSkillScoreUpLimit(/* … */);
        TailCall(Unresolved);

    B20:
        return;

    B21:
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
        // fcmp s1, s0
        if (ArmCondition.LT) goto B4;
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
