// Sekai.Core.VirtualLive.VirtualLiveMessageBalloon
namespace Sekai.Core.VirtualLive;

class VirtualLiveMessageBalloon
{
    public VirtualLiveMessageBalloon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(bool isAutoDestroy = false)
    {
        if (x0 == 0) goto B2;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void OnClickReportButton()
    {
        // Generated implementations: 1, 1004 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B9;
        CP.TextUtility.StringToLong(/* … */);
        if (w9 == 0) goto B23;
        CommunityReportUtility.CanReportUserId(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CommunityReportUtility.ShowCommunityReportDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B19;
        TailCall(Unresolved);

    B9:
        TailCall(Sekai.Core.VirtualLive.VirtualLiveMessageBalloon.PauseTween);

    B23:
        UnresolvedCall();
        CommunityReportUtility.CanReportUserId(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B16;
        DG.Tweening.TweenExtensions.Play<object>(/* … */);

    B16:
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void PauseTween()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);

    B5:
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        CP.TextUtility.StringToLong(/* … */);
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        CommunityReportUtility.CanReportUserId(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        return;

    B7:
        UnresolvedCall();
    }

    private void PlayTween(Vector2 basePos, float displaySec, Action onFinished)
    {
        // Generated implementations: 1, 196 bytes total.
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
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public void ResumeTween()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Play<object>(/* … */);

    B5:
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void SetCurrencyImage(VirtualLiveCurrencyType currencyType, bool isEmpty, string overrideCostAssetbundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        // cmp w21, #0
        if (x21 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        // cmp w19, #3
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B16:
        if (w19 == 0) goto B22;

    B17:
        // cmp w19, #1
        if (ArmCondition.NE) goto B23;
        goto B5;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B20:
        if (x22 == 0) goto B9;
        // cmp w19, #3
        UIPartsVirtualLiveOverrideCostIcon.Setup(/* … */);
        if (w19 != 0) goto B17;

    B22:

    B5:
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B23:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(MasterVirtualLiveCheerMessage master, string userName, string userId, VirtualLiveCurrencyType currencyType, string overrideCostAssetbundleName, int quantity, string message, Vector2 position, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (x20 == 0) goto B41;
        System.String.Concat(/* … */);
        goto B7;

    B47:
        if (x20 == 0) goto B41;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetVirtualLiveCheerMessageBalloonBundleName(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x28 == 0) goto B41;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Sprite.rect;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Sprite.rect;
        if (x22 == 0) goto B41;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if ((w24 & (1UL << 0)) == 0) goto B51;
        if (x0 == 0) goto B41;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B41;
        goto B54;

    B51:
        if (x0 == 0) goto B41;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B41;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B41;

    B54:
        UI.CustomTextMesh.SetText(/* … */);
        Core.VirtualLive.VirtualLiveMessageBalloon.SetCurrencyImage(/* … */);
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        Core.VirtualLive.VirtualLiveMessageBalloon.PlayTween(/* … */);
        return;

    B41:
        UnresolvedCall();
    }

    public bool get_IsPlaying()
    {
        return Result();
    }

    public Vector2 get_Position()
    {
        return Result();
    }

    public int get_Quantity()
    {
        return Result();
    }

    private void set_IsPlaying(bool value)
    {
        return;
    }

    private void set_Position(Vector2 value)
    {
        return;
    }

    private void set_Quantity(int value)
    {
        return;
    }

}
