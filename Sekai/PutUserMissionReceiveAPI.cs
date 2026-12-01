// Sekai.PutUserMissionReceiveAPI
namespace Sekai;

class PutUserMissionReceiveAPI
{
    public PutUserMissionReceiveAPI(UserMissionReceiveRequest request, MissionType missionType)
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

    private void OnCallBack(APICore<UserMissionReceiveRequest, UserMissionReceiveResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x8 == 0) goto B14;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x21 == 0) goto B16;
        UserDataManager.UpdateAll(/* … */);

    B9:
        PutUserMissionReceiveAPI.TrackEventSetting(/* … */);

    B10:
        if (x8 == 0) goto B12;
        CallIndirect(x9);

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B30;

    B14:
        UnresolvedCall();
        goto B30;

    B15:
        UnresolvedCall();
        goto B30;

    B16:
        UnresolvedCall();
        goto B30;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        TailCall(CP.LogUtility.LogException);

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupTrackEvent(string adjustManagerEventName, string adjustManagerKey, string firebaseEventName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x23 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B9;
        AdjustManager.TrackEvent(/* … */);
        System.Int32.ToString(/* … */);
        FirebaseAnalyticsUtility.TrackEvent(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void TrackEventSetting()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x20 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LE) goto B27;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B30;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #4
        if (ArmCondition.NE) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B14;

    B12:
        AdjustManager.TrackEvent(/* … */);

    B13:
        System.Int32.ToString(/* … */);
        FirebaseAnalyticsUtility.TrackEvent(/* … */);
        // cmp x21, x8
        if (ArmCondition.GE) goto B20;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B19;
        AdjustManager.TrackEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterBeginnerMission(/* … */);
        if (x0 == 0) goto B19;
        _ = MasterBeginnerMission.BeginnerMissionCategory;
        // cmp w0, #1
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B12;

    B19:
        UnresolvedCall();

    B27:
        if (w8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        goto B32;

    B20:
        return;

    B30:
        goto B32;

    B31:
        goto B32;

    B8:

    B32:
        TailCall(Sekai.PutUserMissionReceiveAPI.SetupTrackEvent);
    }

}
