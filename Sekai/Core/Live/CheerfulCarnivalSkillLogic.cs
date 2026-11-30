// Sekai.Core.Live.CheerfulCarnivalSkillLogic
namespace Sekai.Core.Live;

class CheerfulCarnivalSkillLogic
{
    public CheerfulCarnivalSkillLogic(string liveId)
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

    public void ActivateSkillData(string userId, int userIndex)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B39;
        if (x0 == 0) goto B42;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B39;
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B23;
        if (x21 == 0) goto B42;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x23 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B25;
        if (x9 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;

    B20:
        if (x10 == 0) goto B42;
        if (ArmCondition.NE) goto B20;
        goto B26;

    B23:
        if (x23 != 0) goto B27;
        goto B31;

    B25:

    B26:
        if (x23 == 0) goto B31;

    B27:
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;

    B29:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        // cmp x24, x8
        if (ArmCondition.LT) goto B29;

    B31:
        if (x21 == 0) goto B42;
        if (x8 == 0) goto B42;

    B34:
        // cmp x22, x9
        if (ArmCondition.GE) goto B37;
        CallIndirect(x9);
        if (x8 != 0) goto B34;
        goto B42;

    B37:
        if (x0 == 0) goto B42;
        UnresolvedCall();

    B39:
        return;

    B40:
        if (x23 != 0) goto B27;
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
        TailCall(Sekai.Core.Live.CheerfulCarnivalSkillLogic.LotterySkillTarget);
    }

    private void LotterySkillTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, w9
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B15;
        if (x11 == 0) goto B15;
        // cmp w10, #1
        if (ArmCondition.LT) goto B9;

    B7:
        // cmp w9, w12
        // cmp x10, x8
        if (ArmCondition.NE) goto B7;
        // cmn w20, #1
        if (ArmCondition.NE) goto B13;

    B9:
        return;

    B10:
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        // cmn w20, #1
        if (ArmCondition.EQ) goto B9;

    B13:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void SetTeamBattleScoreLogic(CheerfulCarnivalScoreLogic scoreLogic)
    {
        TailCall(Unresolved);
    }

    public override void Setup(LiveBootDataBase bootData, LiveViewBase[] liveViews, EventBase[] eventArray)
    {
        // Generated implementations: 2, 340 bytes total.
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

    B2:
        if (x23 == 0) goto B27;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        if (w8 == 0) goto B11;
        if (x22 == 0) goto B12;

    B9:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B15;
        goto B27;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B9;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B27;

    B15:
        // cmp w11, w10
        if (ArmCondition.HS) goto B17;
        goto B18;

    B17:
        // cmp x9, x8

    B18:
        if (x8 == 0) goto B27;
        if (x21 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B27;

    B22:
        if (x8 == 0) goto B27;
        // cmp w27, w9
        if (ArmCondition.GE) goto B28;
        if (x24 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 != 0) goto B22;

    B27:
        UnresolvedCall();

    B28:
        Core.Live.SkillLogic.ConvertUserLiveIdToSkillSeed(/* … */);
        if (w8 == 0) goto B31;
        if (x22 != 0) goto B35;
        goto B32;

    B31:
        UnresolvedCall();
        if (x22 != 0) goto B35;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        CP.ArrayUtility.Shuffle<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B27;
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B43;

    B39:
        if (x8 == 0) goto B27;
        // cmp x22, x9
        if (ArmCondition.HS) goto B44;
        if (x0 == 0) goto B27;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        // cmp x22, w0, sxtw
        if (ArmCondition.LT) goto B39;

    B43:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B44:
        UnresolvedCall();
    }

}
