// Sekai.UIPartsCardThumbnailXL
namespace Sekai;

class UIPartsCardThumbnailXL
{
    public UIPartsCardThumbnailXL()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UIPartsThumbnail..ctor);
    }

    private void OnFinishLoadAssetBundle(AssetBundleLoader loader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B6;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public override void Setup(CardThumbnailViewDataBase data, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B20;
        _ = CardViewDataBase.FileSuffixName;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetMemberSmallName(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        AssetManager.LoadAssetBundleAsync(/* … */);
        UIPartsCardThumbnail.SetupParamaters(/* … */);
        _ = CardViewDataBase.ShouldShowAfterTrainingView;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        TailCall(Sekai.UIPartsCardInfoView.RefreshRarity);

    B12:
        UnresolvedCall();
        if (x8 == 0) goto B20;
        UnresolvedCall();
        if (x19 == 0) goto B20;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B16:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetManager.DisposeImmediate);

    B4:
        UnresolvedCall();
    }

    public GameObject get_GachaBonusContent()
    {
        return Result();
    }

    public bool get_VisibleGachaBonus()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public void set_VisibleGachaBonus(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
