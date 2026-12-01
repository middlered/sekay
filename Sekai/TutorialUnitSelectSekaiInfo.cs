// Sekai.TutorialUnitSelectSekaiInfo
namespace Sekai;

class TutorialUnitSelectSekaiInfo
{
    static TutorialUnitSelectSekaiInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public TutorialUnitSelectSekaiInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Change(UnitType unitType, TutorialUnitSelectSekaiInfo.ChangeDirection direction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B5;
        MasterDataManager.GetMasterUnitProfile(/* … */);
        UnresolvedCall();
        TutorialUnitSelectSekaiInfo.SetSekaiImage(/* … */);
        TutorialUnitSelectSekaiInfo.ChangeUnitInfo(/* … */);
        if (x0 == 0) goto B5;
        TutorialUnitSelectVirtualSingers.Setup(/* … */);
        TutorialUnitSelectSekaiInfo.ChangeCharacter(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void ChangeCharacter(TutorialUnitSelectSekaiInfo.ChangeDirection direction)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        TutorialUnitSelectSekaiInfo.SetupInfo(/* … */);
        if (x21 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        TutorialUnitSelectCharacters.PlayChangeAnimation(/* … */);
        if (w20 == 0) goto B14;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B19;
        goto B24;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;

    B19:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        // cmp x9, x8

    B21:
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x20 == 0) goto B24;
        // cmp x9, x8
        if (ArmCondition.NE) goto B24;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private void ChangeUnitInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        UnitLogoLoader.Load(/* … */);
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        if (x20 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x20 == 0) goto B11;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CP.SystemUtility.StopCoroutine(/* … */);
        UITextTypingPlayer.PlayCore(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B11:
        UnresolvedCall();
    }

    private void ChangeVirtualSinger()
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.TutorialUnitSelectVirtualSingers.Setup);

    B5:
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TutorialUnitSelectCharacters.Destroy(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TutorialUnitSelectCharacters.Initialize(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        TutorialUnitSelectSekaiInfo.SetupLine(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B19:
        UnresolvedCall();
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void LoadImages()
    {
        TailCall(Sekai.TutorialUnitSelectSekaiInfo.SetSekaiImage);
    }

    private void OnFinishStartAnimationAll()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void SetSekaiImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        AssetManager.LoadAssetBundle(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnitUtility.GetImageRuleName(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 == 0) goto B9;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B9;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B9:
        UnresolvedCall();
    }

    public void Setup(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B4;
        MasterDataManager.GetMasterUnitProfile(/* … */);
        UnresolvedCall();
        TutorialUnitSelectSekaiInfo.SetSekaiImage(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void SetupInfo(TutorialUnitSelectCharacters characters)
    {
        if (x1 == 0) goto B4;
        TutorialUnitSelectCharacters.Setup(/* … */);
        if (x19 == 0) goto B4;
        TutorialUnitSelectSekaiBg.SetMaskImage(/* … */);
        TutorialUnitSelectSekaiBg.SetBgImage(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    private void SetupLine()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UnityEngine.LineRenderer.set_positionCount(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B12;
        UnityEngine.LineRenderer.set_startWidth(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.LineRenderer.set_endWidth(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B12;
        UnityEngine.LineRenderer.set_startColor(/* … */);
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.LineRenderer.set_endColor);

    B12:
        UnresolvedCall();
    }

    private IEnumerator ShowIntroduction()
    {
        // Generated implementations: 6, 220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public void StartExit()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void StartScreenCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        TutorialUnitSelectSekaiInfo.SetupInfo(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        TutorialUnitSelectCharacters.PlayStartAnimation(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void StartScreenSekaiInfo()
    {
        // Generated implementations: 4, 504 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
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

    B28:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnityEngine.LineRenderer.set_positionCount(/* … */);
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B27;
        UnityEngine.LineRenderer.SetPosition(/* … */);
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B27;
        UnityEngine.LineRenderer.SetPosition(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 == 0) goto B27;
        CallIndirect(x9);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B27;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        DG.Tweening.DOTween.To(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    public void StartScreenUnitInfo()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        UnitLogoLoader.Load(/* … */);
        if (x8 == 0) goto B24;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B25;
        CallIndirect(x9);
        if (x8 == 0) goto B26;
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        UIUtility.BlinkImage(/* … */);
        if (x20 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();

    B83:
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x20 == 0) goto B27;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B29;
        System.String.Replace(/* … */);
        UnresolvedCall();
        CP.SystemUtility.StopCoroutine(/* … */);
        UITextTypingPlayer.PlayCore(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B34;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B35;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.UI.Graphic.rectTransform;
        DG.Tweening.ShortcutExtensions46.DOSizeDelta(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        return;

    B22:
        UnresolvedCall();
        goto B67;

    B23:
        UnresolvedCall();
        goto B67;

    B24:
        UnresolvedCall();
        goto B67;

    B25:
        UnresolvedCall();
        goto B67;

    B26:
        UnresolvedCall();
        goto B67;

    B27:
        UnresolvedCall();
        goto B67;

    B28:
        UnresolvedCall();
        goto B67;

    B29:
        UnresolvedCall();
        goto B67;

    B30:
        UnresolvedCall();
        goto B67;

    B31:
        UnresolvedCall();
        goto B67;

    B32:
        UnresolvedCall();
        goto B67;

    B33:
        UnresolvedCall();
        goto B67;

    B34:
        UnresolvedCall();
        goto B67;

    B35:
        UnresolvedCall();
        goto B67;

    B36:
        UnresolvedCall();
        goto B67;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        TailCall(CP.LogUtility.LogException);

    B66:
        UnresolvedCall();
        UnresolvedCall();

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void StartScreenVirtualSinger()
    {
        if (x0 == 0) goto B3;
        TutorialUnitSelectVirtualSingers.Setup(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.TutorialUnitSelectVirtualSingers.PlayStartAnimation);

    B3:
        UnresolvedCall();
    }

    public TutorialUnitSelectSekaiInfo.Status get_CurrentStatus()
    {
        return Result();
    }

    public Action get_OnFinishStartAnimation()
    {
        return Result();
    }

    public void set_OnFinishStartAnimation(Action value)
    {
        TailCall(Unresolved);
    }

}
