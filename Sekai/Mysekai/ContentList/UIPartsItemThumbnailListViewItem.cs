// Sekai.Mysekai.ContentList.UIPartsItemThumbnailListViewItem
namespace Sekai.Mysekai.ContentList;

class UIPartsItemThumbnailListViewItem
{
    public UIPartsItemThumbnailListViewItem()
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
        Mysekai.ContentList.UIPartsItemThumbnailListViewItem.RemoveAllEventDispatcher(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsThumbnail.Unload);

    B2:
        UnresolvedCall();
    }

    public void RemoveAllAndSetupEventDispatcher(MysekaiEventAction action)
    {
        Mysekai.ContentList.UIPartsItemThumbnailListViewItem.RemoveAllEventDispatcher(/* … */);
        TailCall(Sekai.Mysekai.ContentList.UIPartsItemThumbnailListViewItem.SetupEventDispatcher);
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
        TailCall(Sekai.UIPartsItemThumbnail.SetSeName);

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

    public void Setup(MysekaiMusicRecordModel recordModel, Action<UserResource> onClick, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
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
        if (x22 == 0) goto B11;
        UnresolvedCall();
        if (x23 == 0) goto B11;
        _ = Mysekai.MysekaiMusicRecordModel.IsMusicAssetVariant;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (w25 == 0) goto B7;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x24 == 0) goto B11;
        goto B9;

    B7:
        _ = MusicViewDataBase.MusicId;
        if (x24 == 0) goto B11;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UIPartsItemThumbnail.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        return;

    B11:
        UnresolvedCall();
    }

    public void Setup(int index, UserResource userResource, Action<UserResource> onClick, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UIPartsItemThumbnail.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void SetupCustomProfileCollectionResource(int index, UserResource userResource, Action<UserResource> onClick, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        Mysekai.ContentList.UIPartsItemThumbnailListViewItem.Setup(/* … */);
        if (x20 == 0) goto B4;
        if (x0 == 0) goto B4;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UIPartsThumbnail.set_VisibleInnerText);

    B4:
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

    public void Unload()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsThumbnail.Unload);

    B5:
        UnresolvedCall();
    }

    public int get_Index()
    {
        return Result();
    }

    public Action get_OnClick()
    {
        return Result();
    }

    private void set_Index(int value)
    {
        return;
    }

    private void set_OnClick(Action value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 2.
}
