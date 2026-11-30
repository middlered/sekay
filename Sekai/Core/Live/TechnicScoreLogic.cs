// Sekai.Core.Live.TechnicScoreLogic
namespace Sekai.Core.Live;

class TechnicScoreLogic
{
    public TechnicScoreLogic(LiveBundleBuildData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        UnresolvedCall();
        return Result();

    B14:
        UnresolvedCall();
    }

    public TechnicScoreLogic(LiveBundleBuildData data, Action<NoteResult, int> onCalculatedScore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    protected override float CalculateAddScore(INote note, bool dropOut = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B10;

    B8:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B9:
        CallIndirect(x8);
        if (x20 != 0) goto B8;

    B10:
        UnresolvedCall();
    }

    public override void CalculateScore(INote note, bool dropOut = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        Core.Live.ScoreLogic.CalculateScore(/* … */);
        Core.Live.ScoreLogic.CalculateAddScore(/* … */);
        if (x20 == 0) goto B20;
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
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x22 == 0) goto B20;
        // cmp w0, #0
        CallIndirect(x8);
        return;

    B20:
        UnresolvedCall();
    }

    public int GetScoreValueForm(NoteResult result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public override void Setup(LiveBootDataBase bootData, NoteBase[] noteBases, EventBase[] eventBases, SkillLogic skillLogic, LiveViewBase[] liveViews)
    {
        Core.Live.ScoreLogic.Setup(/* … */);
        return;
    }

    public void SetupScore(int totalScore)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        goto B9;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        // cmp w8, #0

    B9:
        // fcmp s0, s1
        if (w8 == 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 == 0) goto B13;
        goto B14;

    B13:
        UnresolvedCall();
        // cmp w8, #0

    B14:
        // fcmp s0, s1
        if (w8 == 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 == 0) goto B18;
        goto B19;

    B18:
        UnresolvedCall();
        // cmp w8, #0

    B19:
        // fcmp s0, s1
        if (w8 == 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        // fcmp s1, s0
        return;
    }

    protected override void UpdateScoreRank()
    {
        // cmp w8, w9
        if (ArmCondition.GE) goto B5;
        // cmp w8, w9
        if (ArmCondition.GE) goto B6;
        // cmp w8, w9
        if (ArmCondition.GE) goto B7;
        // cmp w8, w9
        if (ArmCondition.GE) goto B8;
        return;

    B5:
        return;

    B6:
        return;

    B7:
        return;

    B8:
        return;
    }

    public int get_DefaultScoreWithoutSkill()
    {
        if (w8 == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        // fcmp s0, s1
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        goto B2;
    }

    // Generated implementations without a unique parent method: 1.
}
