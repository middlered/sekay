// Sekai.MultiLiveResultData
namespace Sekai;

class MultiLiveResultData
{
    public MultiLiveResultData(int totalScore, int perfectCount, int greatCount, int goodCount, int badCount, int missCount, int maxCombo, int fastCount, int lateCount, int flickCount, int life, int tapCount, bool isSuperFever, LiveScore[] memberResults, List<string> disconnectedUserIds, IReadOnlyList<MasterInGameCutInCharactersModel> playedCutIns)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.LT) goto B14;

    B16:
        return Result();

    B12:
        UnresolvedCall();
    }

    public void LoadDisconnectUserIds()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = MultiLive.MultiLiveRoomMatchingController.Exist;
        if ((w0 & (1UL << 0)) == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x22 == 0) goto B29;
        // cmp w8, #1
        if (x20 == 0) goto B27;
        if (ArmCondition.LT) goto B28;
        goto B13;

    B12:
        // cmp x23, x8
        if (ArmCondition.GE) goto B28;

    B13:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        goto B12;

    B16:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B18:
        if (w8 == 0) goto B32;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        TailCall(CP.LogUtility.LogError);

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B27:
        if (ArmCondition.GE) goto B29;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public List<string> get_DisconnectedUserIds()
    {
        return Result();
    }

    public bool get_IsSuperFever()
    {
        return Result();
    }

    public List<LiveResultDataBase> get_MemberScores()
    {
        return Result();
    }

    public IReadOnlyList<MasterInGameCutInCharactersModel> get_PlayedCutIns()
    {
        return Result();
    }

    public void set_DisconnectedUserIds(List<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_IsSuperFever(bool value)
    {
        return;
    }

    public void set_MemberScores(List<LiveResultDataBase> value)
    {
        TailCall(Unresolved);
    }

}
