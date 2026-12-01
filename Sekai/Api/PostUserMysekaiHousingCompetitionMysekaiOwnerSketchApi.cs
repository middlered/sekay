// Sekai.Api.PostUserMysekaiHousingCompetitionMysekaiOwnerSketchApi
namespace Sekai.Api;

class PostUserMysekaiHousingCompetitionMysekaiOwnerSketchApi
{
    public PostUserMysekaiHousingCompetitionMysekaiOwnerSketchApi(long userId, int mysekaiHousingCompetitionId, long mysekaiOwnerUserId, UserMysekaiHousingCompetitionSketchRequest userMysekaiHousingCompetitionSketchRequest)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();
    }

    private void OnCallBack(APICore<UserMysekaiHousingCompetitionSketchRequest, SuiteUser> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B10;
        UserDataManager.UpdateAll(/* … */);

    B7:
        if (x8 == 0) goto B9;
        TailJumpIndirect(x3);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
