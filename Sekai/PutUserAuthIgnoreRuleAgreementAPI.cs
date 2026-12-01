// Sekai.PutUserAuthIgnoreRuleAgreementAPI
namespace Sekai;

class PutUserAuthIgnoreRuleAgreementAPI
{
    public PutUserAuthIgnoreRuleAgreementAPI(string credential, string deviceId, bool receiveUserData = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UserAuthRequest>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B9;
        UnresolvedCall();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<UserAuthRequest, UserAuthResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B29;
        if (x8 == 0) goto B29;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        UserDataManager.UpdateAll(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = EnvironmentConfig.VersionData;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        UnresolvedCall();
        _ = EnvironmentConfig.VersionData;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        UnresolvedCall();
        _ = EnvironmentConfig.VersionData;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        UnresolvedCall();
        _ = EnvironmentConfig.VersionData;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        UnresolvedCall();
        _ = EnvironmentConfig.VersionData;
        UnresolvedCall();
        CallConstructor<AppVersionResponse>(/* … */);
        if (x22 == 0) goto B29;
        UnresolvedCall();
        _ = EnvironmentConfig.VersionData;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        UnresolvedCall();
        _ = EnvironmentConfig.VersionData;
        ApplicationLocalVersionData.SaveToStorage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        UserAccountManager.UpdateDeviceId(/* … */);

    B26:
        if (x8 == 0) goto B28;
        TailJumpIndirect(x3);

    B28:
        return;

    B29:
        UnresolvedCall();
    }

}
