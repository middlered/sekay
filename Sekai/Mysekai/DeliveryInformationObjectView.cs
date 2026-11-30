// Sekai.Mysekai.DeliveryInformationObjectView
namespace Sekai.Mysekai;

class DeliveryInformationObjectView
{
    public DeliveryInformationObjectView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnEnter()
    {
        // Generated implementations: 1, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterBirthdayPartiesInMysekaiJoinTime(/* … */);
        BirthdayPartyReadInformationCacheData.LoadFromStorage(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetLayerComponent<object>(/* … */);
        _ = UnityEngine.Component.transform;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B12;
        if (x20 == 0) goto B12;
        Mysekai.ScreenLayerMysekaiHUD.CreateObjectHeadUpDisplayIcon(/* … */);
        TailCall(Unresolved);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.RemoveObjectHeadUpDisplayIcon);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void OnInteract()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterBirthdayPartiesInMysekaiJoinTime(/* … */);
        BirthdayPartyReadInformationCacheData.LoadFromStorage(/* … */);
        if (x21 == 0) goto B25;
        // cmp w8, #1
        if (x0 == 0) goto B14;
        if (ArmCondition.LT) goto B15;
        goto B9;

    B7:
        UnresolvedCall();

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B15;

    B9:
        if (x26 == 0) goto B25;
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 != 0) goto B7;
        goto B25;

    B14:
        if (ArmCondition.GE) goto B25;

    B15:
        BirthdayPartyReadInformationCacheData.SaveToStorage(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B24;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B25;
        Mysekai.ScreenLayerMysekaiHUD.RemoveObjectHeadUpDisplayIcon(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

}
