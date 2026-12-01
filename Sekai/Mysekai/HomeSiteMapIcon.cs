// Sekai.Mysekai.HomeSiteMapIcon
namespace Sekai.Mysekai;

class HomeSiteMapIcon
{
    public HomeSiteMapIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Animator.StringToHash(/* … */);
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
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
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
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B14:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (x8 == 0) goto B25;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B18:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x8 == 0) goto B25;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        AssetManager.DisposeImmediate(/* … */);
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);

    B25:
        UnresolvedCall();
    }

    private void OnClickButtonFeedback()
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    protected override void OnDestroy()
    {
        CallIndirect(x9);
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    public override UniTask OpenSiteAsync(CancellationToken ct)
    {
        // Async MoveNext: 3036 bytes, 200 blocks, 74 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.GameObjectUtility.IsNull<object> x3
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x2
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x2
        // Async call: Sekai.AssetBundleUtility.LoadAsset<object> x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Animator.SetTrigger x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x2
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x2
        // Async call: UnityEngine.GameObject.SetActive x4
        // Async call: UnityEngine.GameObject.get_gameObject x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Object.DestroyImmediate x1
        // Async call: UnityEngine.Object.op_Implicit x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.set_localPosition x1
        // Generated implementations: 2, 3048 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override UniTask PlayButtonAnimationAsync()
    {
        // Async MoveNext: 872 bytes, 46 blocks, 14 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOScale x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x2
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Component.get_transform x1
        // Generated implementations: 2, 884 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private Sequence PlayInAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_position(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B13;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B7:
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.SetAsLastSibling(/* … */);

    B13:
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B21:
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B9;
        UnityEngine.UI.Image.set_sprite(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B9;
        UnityEngine.UI.Image.set_sprite(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public override void Setup(Action<MysekaiSiteType> onMoveSiteMap)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Transform.localScale;
        Mysekai.HomeSiteMapIcon.SetImage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B39;
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (w9 == 0) goto B44;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;

    B15:
        return;

    B45:
        if (w9 == 0) goto B47;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B20;
        goto B28;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B28;

    B20:
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B24:
        if (w8 == 0) goto B40;
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TailCall(CP.LogUtility.LogError);

    B28:
        if (x0 == 0) goto B39;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Transform.localPosition;
        if (x21 == 0) goto B39;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B39;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        if (x8 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ShowSiteIcon(bool isSiteRelease)
    {
        if (w1 == 0) goto B5;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 != 0) goto B6;

    B4:
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B4;

    B6:
        TailCall(UnityEngine.GameObject.SetActive);
    }

    public override void SiteIconIn(MysekaiSiteType currentSiteType, MasterMysekaiRankRelease[] currentRankRelease, bool isSiteReleaseTopic, Vector3 movePosition)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMysekaiSiteLevels(/* … */);
        if (x0 == 0) goto B17;
        if (w8 == 0) goto B18;
        if (x8 == 0) goto B17;
        if (x23 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w21 == 0) goto B13;
        Mysekai.SiteMapUtility.IsReleasedMysekaiSiteOnNow(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B14;

    B13:
        Mysekai.HomeSiteMapIcon.ShowSiteIcon(/* … */);

    B14:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        UnityEngine.Transform.set_position(/* … */);
        Mysekai.HomeSiteMapIcon.PlayInAnimation(/* … */);
        if (x0 == 0) goto B17;
        // cmp w21, w19
        TailCall(UnityEngine.GameObject.SetActive);

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public CustomButton get_ButtonObject()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
