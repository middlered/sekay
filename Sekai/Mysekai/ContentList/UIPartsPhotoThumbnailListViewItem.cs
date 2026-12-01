// Sekai.Mysekai.ContentList.UIPartsPhotoThumbnailListViewItem
namespace Sekai.Mysekai.ContentList;

class UIPartsPhotoThumbnailListViewItem
{
    public UIPartsPhotoThumbnailListViewItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnDestroy()
    {
        Mysekai.ContentList.UIPartsPhotoThumbnailListViewItem.RemoveAllEventDispatcher(/* … */);
        TailCall(Unresolved);
    }

    private void OnDisable()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsPhotoThumbnail.ReleasePhotoTextureIfNeeded);

    B5:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if (x0 == 0) goto B2;
        UIPartsPhotoThumbnail.ReloadPhotoAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B2:
        UnresolvedCall();
    }

    public void RemoveAllAndSetupEventDispatcher(MysekaiEventAction action)
    {
        Mysekai.ContentList.UIPartsPhotoThumbnailListViewItem.RemoveAllEventDispatcher(/* … */);
        TailCall(Sekai.Mysekai.ContentList.UIPartsPhotoThumbnailListViewItem.SetupEventDispatcher);
    }

    private void RemoveAllEventDispatcher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        Mysekai.EventDispatcher.Remove(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B17:

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetClickSe(string seName)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsPhotoThumbnail.SetSeName);

    B5:
        UnresolvedCall();
    }

    public void SetSelected(bool isSelected)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void Setup(UIPartsPhotoThumbnail.ViewData viewData, Action<UIPartsPhotoThumbnail.ViewData> onClick, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.UIPartsPhotoThumbnailListViewItem.<>c__DisplayClass7_0>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UIPartsPhotoThumbnail.SetupAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void SetupEventDispatcher(MysekaiEventAction action)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        Mysekai.EventDispatcher.Register(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        return;

    B5:
        UnresolvedCall();
    }

    public void SetupPhoto(UserMysekaiPhoto userMysekaiPhoto, Action<UIPartsPhotoThumbnail.ViewData> onClick, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        if (x1 == 0) goto B2;
        Mysekai.MysekaiPhotoUtility.CreatePhotoThumbnailViewData(/* … */);
        TailCall(Sekai.Mysekai.ContentList.UIPartsPhotoThumbnailListViewItem.Setup);

    B2:
        UnresolvedCall();
    }

    public Action get_OnClick()
    {
        return Result();
    }

    private void set_OnClick(Action value)
    {
        TailCall(Unresolved);
    }

}
