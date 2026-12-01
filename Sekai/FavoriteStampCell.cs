// Sekai.FavoriteStampCell
namespace Sekai;

class FavoriteStampCell
{
    public FavoriteStampCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.UITextureLoader.ClearTexture);

    B4:
        UnresolvedCall();
    }

    public void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnLoadSuccess(AssetManager.BundleElement _)
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void RemoveSelectMark()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void RemoveStamp()
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public void SetSelected()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterStamp(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetStampBundleName(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B11:
        UnresolvedCall();
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public int get_ListNumber()
    {
        return Result();
    }

    public Action<int> get_OnClickCallback()
    {
        return Result();
    }

    public int get_StampId()
    {
        return Result();
    }

    public void set_IsSelected(bool value)
    {
        return;
    }

    public void set_ListNumber(int value)
    {
        return;
    }

    public void set_OnClickCallback(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_StampId(int value)
    {
        return;
    }

}
