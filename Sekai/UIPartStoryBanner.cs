// Sekai.UIPartStoryBanner
namespace Sekai;

class UIPartStoryBanner
{
    public UIPartStoryBanner()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnLoadSuccess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B10;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public void SetOnClickAction(Action<UIPartStoryBanner> action)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
    }

    public void Setup(StoryType storyType, int storyId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B6;
        // cmp w8, #4
        if (ArmCondition.NE) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterEventStory(/* … */);
        goto B14;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.UIPartStoryBanner.Setup);

    B15:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(UIPartStoryBanner.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B41:
        UnresolvedCall();
        if (x8 == 0) goto B38;
        if (x9 == 0) goto B18;
        if (x0 == 0) goto B38;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B34;
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        UnresolvedCall();
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        AssetBundleNames.GetEventStoryScreenImageName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B38;
        goto B33;

    B18:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B38;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B34;
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        UnresolvedCall();
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        AssetBundleNames.GetUnitStoryScreenImageName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B38;

    B33:
        TailCall(Sekai.UI.UITextureLoader.Load);

    B34:
        TailCall(Sekai.UIPartStoryBanner.OnLoadSuccess);

    B35:
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        TailCall(UnityEngine.GameObject.SetActive);

    B38:
        UnresolvedCall();
    }

    public UIPartStoryBanner.ViewData get_Data()
    {
        return Result();
    }

    private void set_Data(UIPartStoryBanner.ViewData value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 2.
}
