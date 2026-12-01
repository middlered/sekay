// Sekai.Mysekai.BirthdayDeliverySiteMapIcon
namespace Sekai.Mysekai;

class BirthdayDeliverySiteMapIcon
{
    public BirthdayDeliverySiteMapIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Dispose()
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
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B6:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B10:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x8 == 0) goto B21;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B14:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (x8 == 0) goto B21;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        TailCall(Sekai.AssetManager.DisposeImmediate);

    B21:
        UnresolvedCall();
    }

    protected override void OnDestroy()
    {
        CallIndirect(x9);
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    public override UniTask OpenSiteAsync(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public override UniTask PlayButtonAnimationAsync()
    {
        // Async MoveNext: 780 bytes, 43 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOScale x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x2
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Component.get_transform x1
        // Generated implementations: 2, 792 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayFloatingAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return;

    B4:
        if (x21 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_localPosition(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B9:
        UnresolvedCall();
    }

    private Sequence PlayInAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DG.Tweening.DOTween.Sequence(/* … */);
        if (x21 == 0) goto B10;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public override void ResetIconState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B14;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B11:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);

    B14:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B18:
        UnresolvedCall();
    }

    private void SetHereIcon(bool isHere)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void SetImage()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B18;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (w9 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B13;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B18;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B13:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.set_localScale(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public override void Setup(Action<MysekaiSiteType> onMoveSiteMap)
    {
        // Generated implementations: 1, 72 bytes total.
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
        if (x20 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B34:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B30;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterBirthdayPartiesInSession(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B34;

    B13:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);

    B17:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.position;
        Mysekai.BirthdayDeliverySiteMapIcon.SetImage(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x8 == 0) goto B23;
        if (x0 != 0) goto B24;
        goto B30;

    B23:
        if (x0 == 0) goto B30;

    B24:
        CallIndirect(x9);
        if (x8 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w9 == 0) goto B38;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B29;

    B27:
        TailCall(Sekai.Mysekai.BirthdayDeliverySiteMapIcon.SetupSekaiEffect);

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B27;

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    private void SetupSekaiEffect()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B15;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x21 == 0) goto B18;
        _ = Coffee.UIExtensions.UIParticle.scale;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.localScale;
        Coffee.UIExtensions.UIParticle.set_scale(/* … */);

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        AssetManager.DisposeWaitOfFrame(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public override void SiteIconIn(MysekaiSiteType currentSiteType, MasterMysekaiRankRelease[] currentRankRelease, bool isSiteReleaseTopic, Vector3 movePosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B11;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);

    B11:
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        UnityEngine.Transform.set_position(/* … */);
        Mysekai.BirthdayDeliverySiteMapIcon.PlayInAnimation(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        // cmp w21, w19
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();
    }

    private void StopFloatingAnimation()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    private void StopSiteInSequence()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

}
