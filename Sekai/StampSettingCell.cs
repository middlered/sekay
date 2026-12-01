// Sekai.StampSettingCell
namespace Sekai;

class StampSettingCell
{
    public StampSettingCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Initialize()
    {
        return;
    }

    private void OnClickButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
    }

    private void OnLoadSuccess(AssetManager.BundleElement _)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void Setup(StampSettingCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterStamp(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.GetStampBundleName(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B16;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
    }

    public void UpdateCell(StampSettingCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterStamp(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetStampBundleName(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B10:
        UnresolvedCall();
    }

    public StampSettingCell.ViewData get_Data()
    {
        return Result();
    }

    public Action<StampSettingCell> get_OnClick()
    {
        return Result();
    }

    public Action<StampSettingCell.ViewData> get_OnClickCallback()
    {
        return Result();
    }

    public void set_OnClick(Action<StampSettingCell> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickCallback(Action<StampSettingCell.ViewData> value)
    {
        TailCall(Unresolved);
    }

}
