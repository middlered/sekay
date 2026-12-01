// Sekai.AreaChangeIconHUD
namespace Sekai;

class AreaChangeIconHUD
{
    public AreaChangeIconHUD()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Close()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void FadeIn(float duration)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(DG.Tweening.DOTween.To);
    }

    public void FadeOut(float duration)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(DG.Tweening.DOTween.To);
    }

    public void OnClick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void Open()
    {
        // Generated implementations: 7, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B37;
        CallIndirect(x9);
        if (x8 == 0) goto B37;
        if (x21 == 0) goto B37;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        if (x0 == 0) goto B37;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        if (x0 == 0) goto B37;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Sprite.rect;
        // fcmp s2, s8
        if (ArmCondition.MI) goto B22;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Sprite.rect;

    B22:
        if (x0 == 0) goto B37;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x20 == 0) goto B37;
        CallIndirect(x9);
        if (w8 == 0) goto B35;
        DG.Tweening.DOTween.Sequence(/* … */);
        if (w8 == 0) goto B36;

    B28:
        if (x21 != 0) goto B39;
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        UnresolvedCall();

    B39:
        DG.Tweening.TweenSettingsExtensions.OnStart<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        return;

    B35:
        UnresolvedCall();
        DG.Tweening.DOTween.Sequence(/* … */);
        if (w8 != 0) goto B28;

    B36:
        UnresolvedCall();
        goto B28;

    B37:
        UnresolvedCall();
    }

    public void Setup(int areaId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x21 != 0) goto B6;
        goto B24;

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B24;

    B6:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetAreaName(/* … */);
        if (x21 == 0) goto B24;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B24;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B24;
        CallIndirect(x9);

    B14:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x8 == 0) goto B24;
        if (x19 == 0) goto B24;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        return;

    B24:
        UnresolvedCall();
    }

    public AreaChangeIconHUD.Status get_CurrentStatus()
    {
        return Result();
    }

    public bool get_IsShown()
    {
        // cmp w8, #3
        return Result();
    }

    public Action get_OnClickItem()
    {
        return Result();
    }

    public void set_OnClickItem(Action value)
    {
        TailCall(Unresolved);
    }

}
