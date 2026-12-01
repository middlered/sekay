// Sekai.PutPreliminaryTournamentLiveClearAPI
namespace Sekai;

class PutPreliminaryTournamentLiveClearAPI
{
    public PutPreliminaryTournamentLiveClearAPI(string userLiveId, UserPreliminaryTournamentLiveClearRequest request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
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

    B28:
        if (x1 == 0) goto B9;
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 != 0) goto B8;

    B6:
        UnresolvedCall();

    B7:

    B8:
        UnresolvedCall();

    B9:
        if (x8 != 0) goto B18;
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B12:
        if (w8 == 0) goto B23;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<UserPreliminaryTournamentLiveClearRequest>(/* … */);
        UnresolvedCall();

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B25:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<UserPreliminaryTournamentLiveClearRequest, UserPreliminaryTournamentLiveClearResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x21 == 0) goto B12;
        UserDataManager.UpdateAll(/* … */);

    B9:
        if (x8 == 0) goto B11;
        TailJumpIndirect(x3);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

}
