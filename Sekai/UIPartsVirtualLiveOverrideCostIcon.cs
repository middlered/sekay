// Sekai.UIPartsVirtualLiveOverrideCostIcon
namespace Sekai;

class UIPartsVirtualLiveOverrideCostIcon
{
    public UIPartsVirtualLiveOverrideCostIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void FadeIn()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        CallIndirect(x9);
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B9:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void KillFade()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B10;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B5:
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B11:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x19 == 0) goto B13;
        CallIndirect(x9);
        TailJumpIndirect(x2);

    B13:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B6;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B10;

    B6:
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(string overrideCostAssetbundleName)
    {
        // Generated implementations: 2, 620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B17;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B7:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleNames.GetVirtualLiveOverrideCostIconBundleName(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B24;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B24;
        // cmp w9, #9
        if (ArmCondition.EQ) goto B19;

    B17:
        return;

    B18:
        if (x8 == 0) goto B24;

    B19:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x0 == 0) goto B24;
        UI.UITextureLoader.Unload(/* … */);

    B22:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B24;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B24:
        UnresolvedCall();
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        UIPartsVirtualLiveOverrideCostIcon.KillFade(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

}
