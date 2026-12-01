// Sekai.StreamingLive.GetStreamingLiveScheduleStateAPI
namespace Sekai.StreamingLive;

class GetStreamingLiveScheduleStateAPI
{
    public GetStreamingLiveScheduleStateAPI(int virtualLiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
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
        _ = EnvironmentConfig.SStateAPIUrlBase;
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CallFullURL(/* … */);
        return Result();
    }

    private void OnCallBack(APICore<EmptyRequest, StreamingLiveScheduleStatusResponse> apiCore)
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
        if (x19 == 0) goto B27;
        if (x8 == 0) goto B27;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B28;
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B20;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x21 == 0) goto B31;
        UserDataManager.AddTemporaryCache(/* … */);

    B24:
        if (x8 == 0) goto B26;

    B25:
        CallIndirect(x9);

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        goto B55;

    B29:
        UnresolvedCall();
        goto B55;

    B30:
        UnresolvedCall();
        goto B55;

    B31:
        UnresolvedCall();
        goto B55;

    B32:
        UnresolvedCall();
        goto B55;

    B33:
        UnresolvedCall();
        goto B55;

    B34:
        UnresolvedCall();
        goto B55;

    B35:
        UnresolvedCall();
        goto B55;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        CP.LogUtility.LogException(/* … */);
        if (x8 != 0) goto B25;
        goto B26;

    B54:
        UnresolvedCall();
        UnresolvedCall();

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
    }

}
