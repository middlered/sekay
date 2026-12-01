// Sekai.VirtualBoothShop.CollectionGachaPage
namespace Sekai.VirtualBoothShop;

class CollectionGachaPage
{
    public CollectionGachaPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static CollectionGachaPageView.ViewModel CreateViewModelFromData(CollectionGachaPageSet pageSet)
    {
        // Generated implementations: 2, 204 bytes total.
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

    B2:
        if (x19 == 0) goto B27;
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B25;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TimeUtility.TimestampToDateTime(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B27;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AssetBundleNames.GetCustomProfileCollectionGachaTopName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B27:
        UnresolvedCall();
    }

    protected override void OnDisablePage()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.VirtualBoothShop.CollectionGachaPageView.RemoveViewHandler);

    B5:
        UnresolvedCall();
    }

    protected override void OnEnablePage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x20 == 0) goto B8;
        VirtualBoothShop.CollectionGachaPageSet.Load(/* … */);
        VirtualBoothShop.CollectionGachaPage.CreateViewModelFromData(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.VirtualBoothShop.CollectionGachaPageView.Setup);

    B8:
        UnresolvedCall();
    }

    private void Sekai.VirtualBoothShop.CollectionGachaPageView.ICollectionGachaPageViewHandler.OnClickSeeDetail()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x9 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.Dialog.CollectionGachaDetailDialog.Setup);

    B11:
        UnresolvedCall();
    }

    private void Sekai.VirtualBoothShop.CollectionGachaPageView.ICollectionGachaPageViewHandler.OnClickSpin(int behaviourId)
    {
        // Generated implementations: 4, 492 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (w9 == 0) goto B36;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        goto B18;

    B9:
        VirtualShopUtility.CanExecuteBoothShopAction(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (w8 == 0) goto B24;
        if (x19 != 0) goto B28;
        goto B25;

    B36:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B14:
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Utility.UseResourceUtility.ShowDialog(/* … */);
        return;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B29;
        if (x21 == 0) goto B30;

    B22:
        if (x19 == 0) goto B33;

    B23:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B24:
        UnresolvedCall();
        if (x19 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B28:
        TailCall(Sekai.VirtualShopUtility.OpenTimeOverDialog);

    B29:
        UnresolvedCall();
        if (x21 != 0) goto B22;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B23;

    B33:
        UnresolvedCall();
    }

    private void Sekai.VirtualBoothShop.CollectionGachaService.ICollectionGachaServiceHandler.OnFailedApiExecute()
    {
        return;
    }

    private void Sekai.VirtualBoothShop.CollectionGachaService.ICollectionGachaServiceHandler.OnSuccessApiExecute(CustomProfileCollectionGachaExecuteResponse response)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x8 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B20;

    B6:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<ScreenLayerStreamingLiveGoodsShop.BootArgs>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, #0xca
        if (ArmCondition.EQ) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.PushUIScreen(/* … */);

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x1 == 0) goto B20;
        if (x0 == 0) goto B20;
        ScreenLayerCollectionGachaSpinAnimation.Setup(/* … */);
        TailCall(Sekai.ScreenLayerCollectionGachaSpinAnimation.StartAnimation);

    B20:
        UnresolvedCall();
    }

    public CustomProfileGachaCategory get_GachaCategory()
    {
        return Result();
    }

    public int get_GachaId()
    {
        return Result();
    }

    private int get_VirtualLiveId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public void set_GachaCategory(CustomProfileGachaCategory value)
    {
        return;
    }

    public void set_GachaId(int value)
    {
        return;
    }

}
