// Sekai.UIPartsCardThumbnailXL
namespace Sekai;

class UIPartsCardThumbnailXL
{
    public UIPartsCardThumbnailXL()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UIPartsThumbnail..ctor);
    }

    private bool HasCharacterBonusAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Object.op_Inequality);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return Result();
    }

    public void HideCharacterBonus()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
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

    public void PlayAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B14;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B8:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B10:
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Animator.Play);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public override void Setup(CardThumbnailViewDataBase data, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B20;
        _ = CardViewDataBase.FileSuffixName;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        AssetBundleNames.GetMemberSmallName(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B20;
        AssetManager.LoadAssetBundleAsync(/* … */);
        UIPartsCardThumbnail.SetupParamaters(/* … */);
        _ = CardViewDataBase.ShouldShowAfterTrainingView;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UIPartsCardInfoView.RefreshRarity(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B41;
        if (x0 == 0) goto B20;
        _ = CardViewDataBase.IsMemorialized;
        if (w0 == 0) goto B41;
        if (x0 == 0) goto B20;
        _ = CardViewDataBase.ShouldPlayMemorialAnimation;
        goto B42;

    B41:

    B42:
        TailCall(Sekai.UIPartsCardThumbnail.SetMemorialEffect);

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
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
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

    public void SetupCharacterBonus(UserResource userResource, bool skipAnimation)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (w8 == 0) goto B12;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B5:
        if (w9 == 0) goto B27;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;
        goto B30;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x0 == 0) goto B55;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B25;

    B16:
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B18:
        if (w8 == 0) goto B48;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(CP.LogUtility.LogError);

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B25:
        if (x0 == 0) goto B55;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B6;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B28:
        if (w8 == 0) goto B33;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B34;

    B30:
        if (w9 == 0) goto B37;

    B31:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B38;
        goto B54;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B30;

    B34:
        if (x0 == 0) goto B55;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B55;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B31;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B54;

    B38:
        if (x0 == 0) goto B55;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 == 0) goto B55;
        UIPartsItemThumbnail.SetupInnerTextFontAsset(/* … */);
        if (w20 == 0) goto B42;
        UIPartsCardThumbnailXL.SkipToLoopAnimation(/* … */);
        goto B54;

    B42:
        if ((w8 & (1UL << 0)) == 0) goto B50;
        if (w9 == 0) goto B51;

    B44:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B52;
        goto B54;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B50:
        UnresolvedCall();
        if (w9 != 0) goto B44;

    B51:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B54;

    B52:
        if (x0 == 0) goto B55;
        UnityEngine.GameObject.SetActive(/* … */);

    B54:
        return;

    B55:
        UnresolvedCall();
    }

    public void SkipToLoopAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B13;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B8:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.Extensions.AnimatorExtensions.PlaySkip);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public override void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        AssetManager.DisposeImmediate(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B9:
        if (w8 == 0) goto B18;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B21;
        goto B22;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B14:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B19:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;

    B21:
        TailCall(Sekai.AssetManager.Dispose);

    B22:
        UnresolvedCall();
    }

    public GameObject get_GachaBonusContent()
    {
        return Result();
    }

    public bool get_VisibleGachaBonus()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public void set_VisibleGachaBonus(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

}
