// Sekai.CrystalShop.ShopBaseView
namespace Sekai.CrystalShop;

class ShopBaseView
{
    protected ShopBaseView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Service.UserDataService>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.ListView.Hide);

    B4:
        UnresolvedCall();
    }

    public virtual void CheckReadHistory()
    {
        return;
    }

    public virtual void Clear()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.Clear);

    B5:
        UnresolvedCall();
    }

    protected UniTask LoadAndDownLoad(string assetBundleName, string fileName)
    {
        // Async MoveNext: 1540 bytes, 89 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownloadWithDependencies x1
        // Async call: Sekai.AssetBundleNames.GetCrystalShopThumbnailAssetBundleName x3
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1768 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void LoadReadHistory()
    {
        ReadHistoryData.LoadFromStorage(/* … */);
        TailCall(Unresolved);
    }

    protected virtual void OnShow()
    {
        return;
    }

    protected void ResetListViewContentPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B4:
        UnresolvedCall();
    }

    public void SaveReadHistory()
    {
        ReadHistoryData.LoadFromStorage(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        TailCall(Sekai.ReadHistoryData.SaveToStorage);
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #0
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    protected void ShopBuyCallBack()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    protected void ShopBuyCancelCallBack()
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    protected void ShowWebPaymentPurchaseLockDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected void ShowWebPaymentReflectionAwaitingDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected virtual void UpdateReadHistory()
    {
        return;
    }

    public bool get_ExistsUnreadHistory()
    {
        return Result();
    }

    public virtual bool get_ShouldShowSortButton()
    {
        return Result();
    }

    protected void set_ExistsUnreadHistory(bool value)
    {
        return;
    }

}
