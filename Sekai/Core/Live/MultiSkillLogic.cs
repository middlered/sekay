// Sekai.Core.Live.MultiSkillLogic
namespace Sekai.Core.Live;

class MultiSkillLogic
{
    public MultiSkillLogic(string liveId, bool isTournamentScoreCalculate)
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

    public void ActivateSkillData(int userIndex)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B51:
        if ((w8 & (1UL << 0)) != 0) goto B49;
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B49;
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B24;
        if (x2 == 0) goto B42;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x1 != 0) goto B54;
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B54:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B24;
        if (x2 == 0) goto B42;
        if (x9 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;

    B19:
        if (x10 == 0) goto B42;
        if (ArmCondition.NE) goto B19;
        goto B46;

    B24:

    B46:
        Core.Live.LiveViewExt.UpdateMultiLiveSkill(/* … */);
        if (x8 == 0) goto B42;

    B33:
        if (x8 == 0) goto B42;
        // cmp w23, w9
        if (ArmCondition.GE) goto B59;
        if (x21 == 0) goto B42;
        CallIndirect(x10);
        // cmp w22, w9
        if (x8 != 0) goto B33;

    B42:
        UnresolvedCall();

    B59:
        if (x0 == 0) goto B42;
        UnresolvedCall();

    B49:
        return;

    B50:
        goto B46;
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
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B3;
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

    B3:
        return;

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
        // Generated implementations: 3, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B40;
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

    B40:
        if (x21 == 0) goto B31;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B41;
        System.Array.Clear(/* … */);
        goto B41;

    B6:

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B43;
        if (x23 != 0) goto B45;
        goto B11;

    B43:
        UnresolvedCall();
        if (x23 != 0) goto B45;

    B11:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        Core.Live.SkillLogic.ConvertUserLiveIdToSkillSeed(/* … */);
        if (x19 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        if (x1 != 0) goto B36;
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        CP.ArrayUtility.Shuffle<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x1 != 0) goto B53;
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if (w19 == 0) goto B58;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterEventSkillScoreUpLimit(/* … */);
        TailCall(Unresolved);

    B58:
        return;

    B31:
        UnresolvedCall();
    }

}
