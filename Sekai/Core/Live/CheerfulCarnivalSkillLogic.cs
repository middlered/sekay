// Sekai.Core.Live.CheerfulCarnivalSkillLogic
namespace Sekai.Core.Live;

class CheerfulCarnivalSkillLogic
{
    public CheerfulCarnivalSkillLogic(string liveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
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
        if (w0 == 0) goto B55;
        if (x21 == 0) goto B42;
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        if (x23 != 0) goto B73;
        if (w9 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B73:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B59;
        if (x9 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.LT) goto B67;

    B54:
        if (x10 == 0) goto B42;
        if (ArmCondition.NE) goto B54;
        goto B60;

    B55:
        if (x23 != 0) goto B61;
        goto B65;

    B59:

    B60:
        if (x23 == 0) goto B65;

    B61:
        // cmp w8, #1
        if (ArmCondition.LT) goto B65;

    B63:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        // cmp x24, x8
        if (ArmCondition.LT) goto B63;

    B65:
        if (x21 == 0) goto B42;
        if (x8 == 0) goto B42;

    B75:
        // cmp w24, w9
        if (ArmCondition.GE) goto B78;
        if (x22 == 0) goto B42;
        CallIndirect(x10);
        // cmp w23, w9
        if (x8 != 0) goto B75;

    B42:
        UnresolvedCall();

    B78:
        if (x0 == 0) goto B42;
        UnresolvedCall();

    B39:
        return;

    B67:
        if (x23 != 0) goto B61;
        goto B65;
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
        // Generated implementations: 2, 336 bytes total.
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
        if (ArmCondition.LT) goto B52;
        System.Array.Clear(/* … */);
        goto B52;

    B6:

    B52:
        UnresolvedCall();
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
        // cmp w24, w9
        if (ArmCondition.GE) goto B50;
        if (x23 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 != 0) goto B22;

    B27:
        UnresolvedCall();

    B50:
        Core.Live.SkillLogic.ConvertUserLiveIdToSkillSeed(/* … */);
        if (w8 == 0) goto B55;
        if (x23 != 0) goto B56;
        goto B32;

    B55:
        UnresolvedCall();
        if (x23 != 0) goto B56;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B56:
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
        if (x21 == 0) goto B27;
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B60;

    B39:
        if (x8 == 0) goto B27;
        // cmp x23, x9
        if (ArmCondition.HS) goto B44;
        if (x0 == 0) goto B27;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        // cmp x23, w0, sxtw
        if (ArmCondition.LT) goto B39;

    B60:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Core.Live.SkillLogic.SetupEventSkillScoreUpLimit(/* … */);
        return;

    B44:
        UnresolvedCall();
    }

}
