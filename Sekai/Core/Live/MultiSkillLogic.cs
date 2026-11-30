// Sekai.Core.Live.MultiSkillLogic
namespace Sekai.Core.Live;

class MultiSkillLogic
{
    public MultiSkillLogic(string liveId, bool isTournamentScoreCalculate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.SkillLogic>(/* … */);
        TailCall(Unresolved);
    }

    public void ActivateSkillData(int userIndex)
    {
        // Generated implementations: 1, 52 bytes total.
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
        if (w8 != 0) goto B39;
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B39;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B22;
        if (x21 == 0) goto B42;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x22 != 0) goto B14;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B24;
        if (x21 == 0) goto B42;
        if (x9 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;

    B19:
        if (x10 == 0) goto B42;
        if (ArmCondition.NE) goto B19;
        goto B25;

    B22:
        if (x23 != 0) goto B26;
        goto B31;

    B24:

    B25:
        if (x23 == 0) goto B31;

    B26:
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;

    B28:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        // cmp x24, x8
        if (ArmCondition.LT) goto B28;

    B31:
        if (x21 == 0) goto B42;

    B33:
        if (x8 == 0) goto B42;
        // cmp x22, x9
        if (ArmCondition.GE) goto B37;
        CallIndirect(x9);
        if (x21 != 0) goto B33;
        goto B42;

    B37:
        if (x0 == 0) goto B42;
        UnresolvedCall();

    B39:
        return;

    B40:
        if (x23 != 0) goto B26;
        goto B31;

    B42:
        UnresolvedCall();
    }

    public override void ExcuteEvent(EventBase eventInfo, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        TailCall(Sekai.Core.Live.MultiSkillLogic.LotterySkillTarget);
    }

    private void LotterySkillTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;

    B3:
        return;

    B4:
        // cmp w8, w9
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w11, #1
        if (ArmCondition.LT) goto B3;

    B9:
        // cmp w10, w13
        // cmp x11, x9
        if (ArmCondition.NE) goto B9;
        // cmn w8, #1
        if (ArmCondition.NE) goto B15;
        goto B3;

    B12:
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B3;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        // cmn w8, #1
        if (ArmCondition.EQ) goto B3;

    B15:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void SetMultiScoreLogic(MultiScoreLogic multiScoreLogic)
    {
        TailCall(Unresolved);
    }

    public override void Setup(LiveBootDataBase bootData, LiveViewBase[] liveViews, EventBase[] eventArray)
    {
        // Generated implementations: 3, 188 bytes total.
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
        if (x23 == 0) goto B31;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        if (w8 == 0) goto B10;
        if (x22 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x22 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        Core.Live.SkillLogic.ConvertUserLiveIdToSkillSeed(/* … */);
        if (x27 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (w8 == 0) goto B18;
        goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (x23 != 0) goto B23;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        CP.ArrayUtility.Shuffle<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x21 != 0) goto B30;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B31:
        UnresolvedCall();
    }

}
