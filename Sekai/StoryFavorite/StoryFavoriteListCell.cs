// Sekai.StoryFavorite.StoryFavoriteListCell
namespace Sekai.StoryFavorite;

class StoryFavoriteListCell
{
    public StoryFavoriteListCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void HideOptions()
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void OnLoadSuccess(AssetManager.BundleElement bundleElement)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        if (x1 == 0) goto B23;
        if (x20 == 0) goto B18;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B18;
        if (x0 == 0) goto B29;
        UI.UITextureLoader.ClearTexture(/* … */);
        if (x8 == 0) goto B19;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B19;
        if (x8 == 0) goto B29;
        // cmp w8, #8
        if (ArmCondition.NE) goto B19;
        if (x0 == 0) goto B29;
        _ = UI.UITextureLoader.RawImage;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B27;
        // cmp x10, x9
        goto B28;

    B18:
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B29;

    B20:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        TailCall(UnityEngine.GameObject.SetActive);

    B23:
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        TailCall(UnityEngine.GameObject.SetActive);

    B27:

    B28:
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 != 0) goto B20;

    B29:
        UnresolvedCall();
    }

    public void SetActiveEmptyText(bool flag)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetAddIcon(bool flag)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetBannerLoader(string bundleName, string fileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B7;
        TailCall(Sekai.StoryFavorite.StoryFavoriteListCell.OnLoadSuccess);

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UI.UITextureLoader.ClearTexture(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B10;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B10:
        UnresolvedCall();
    }

    private void SetComment(bool flag)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetOnClickAction(Action<StoryFavoriteListCell> action)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        // cmp x8, #0
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B5:
        UnresolvedCall();
    }

    public void SetSelect(bool flag)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetSetting(bool flag)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(StoryFavoriteSelectListView.ViewData viewData, bool isSelect = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B31;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B10;
        if (x8 != 0) goto B11;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetUnitStoryScreenImageName(/* … */);
        StoryFavorite.StoryFavoriteListCell.SetBannerLoader(/* … */);
        if (x0 != 0) goto B20;
        goto B31;

    B10:
        if (x8 == 0) goto B15;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetEventStoryScreenImageName(/* … */);
        StoryFavorite.StoryFavoriteListCell.SetBannerLoader(/* … */);
        if (x0 != 0) goto B20;
        goto B31;

    B15:
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        UI.UITextureLoader.ClearTexture(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B20:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;
        // cmp w8, #0
        if (x0 != 0) goto B24;
        goto B31;

    B23:
        if (x0 == 0) goto B31;

    B24:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B27;
        // cmp w8, #0
        if (x0 != 0) goto B28;
        goto B31;

    B27:
        if (x0 == 0) goto B31;

    B28:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        TailCall(UnityEngine.GameObject.SetActive);

    B31:
        UnresolvedCall();
    }

    public StoryFavoriteSelectListView.ViewData get_Data()
    {
        return Result();
    }

    public bool get_EnableButton()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private void set_Data(StoryFavoriteSelectListView.ViewData value)
    {
        TailCall(Unresolved);
    }

    public void set_EnableButton(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B2:
        UnresolvedCall();
    }

}
