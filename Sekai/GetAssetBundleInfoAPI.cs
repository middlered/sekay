// Sekai.GetAssetBundleInfoAPI
namespace Sekai;

class GetAssetBundleInfoAPI
{
    public GetAssetBundleInfoAPI(string version)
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
        return Result();
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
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
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = EnvironmentConfig.InformationServerUrlBase;
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B15;
        System.String.ToLower(/* … */);
        System.String.Format(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CallFullURL(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<EmptyRequest, AssetBundleInfo> apiCore)
    {
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

}
