// Sekai.ScreenLayerCollectionGachaResalePresenter
namespace Sekai;

class ScreenLayerCollectionGachaResalePresenter
{
    public ScreenLayerCollectionGachaResalePresenter()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        return;
    }

    public int GetCollectionGachaShopId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int GetCurrentTabIndex()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerCollectionGachaResaleModel.GetCurrentTabIndex);

    B2:
        UnresolvedCall();
    }

    private void OnSelectTab(UIPartsLeftTabListCellBase.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.VirtualBoothShop.VirtualBoothShopPageBase.ShowPage);

    B10:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerCollectionGachaResaleView view, ScreenLayerCollectionGachaResale.BootArgs bootArgs)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<ScreenLayerCollectionGachaResaleModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.ScreenLayerCollectionGachaResaleView.Setup);

    B5:
        UnresolvedCall();
    }

    public UniTask Warmup(Action onFinish)
    {
        // Async MoveNext: 2556 bytes, 151 blocks, 59 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.AssetBundleNames.GetCollectionGachaLogoName x1
        // Async call: Sekai.AssetBundleNames.GetCustomProfileCollectionGachaTopName x1
        // Async call: Sekai.AssetManager.LoadAssetBundleAndDownload x2
        // Async call: Sekai.Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaById x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 6, 2608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
