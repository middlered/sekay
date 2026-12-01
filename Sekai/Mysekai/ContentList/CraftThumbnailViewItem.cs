// Sekai.Mysekai.ContentList.CraftThumbnailViewItem
namespace Sekai.Mysekai.ContentList;

class CraftThumbnailViewItem
{
    public CraftThumbnailViewItem()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void RefreshLabel(bool isSetDisableCover, bool isMission)
    {
        if (x0 == 0) goto B3;
        UIPartsThumbnail.SetDisableCover(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void SetDisableCover(bool isSetDisableCover)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsThumbnail.SetDisableCover);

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

    public void Setup(UserResource userResource, Action<UserResource> onClick, bool isSetDisableCover, bool isMission, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UIPartsThumbnail.SetDisableCover(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UIPartsItemThumbnail.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void SwitchMissionLabel(bool isMission)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void UpdateView(int count, bool isSetDisableCover, bool isMission)
    {
        if (x0 == 0) goto B5;
        UIPartsItemThumbnail.SetupCountText(/* … */);
        if (x0 == 0) goto B5;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B5;
        UIPartsThumbnail.SetDisableCover(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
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
