// Sekai.Mysekai.SiteMapIcon
namespace Sekai.Mysekai;

class SiteMapIcon
{
    public SiteMapIcon()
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
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B11:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B15:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x8 == 0) goto B30;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B19:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x8 == 0) goto B30;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B23:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (x8 == 0) goto B30;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        AssetManager.DisposeImmediate(/* … */);
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);

    B30:
        UnresolvedCall();
    }

    private MasterBirthdayParty[] GetMasterBirthdayPartiesByPlant()
    {
        // Generated implementations: 3, 348 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterBirthdayParties(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B9;
        return Result();

    B9:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B11:
        if (w8 == 0) goto B17;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B19:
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
        // Async MoveNext: 3172 bytes, 213 blocks, 78 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.GameObjectUtility.IsNull<object> x3
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x2
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x2
        // Async call: Sekai.AssetBundleUtility.LoadAsset<object> x1
        // Async call: Sekai.Mysekai.SiteMapIcon.PlayFloatingAnimation x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Animator.SetTrigger x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x2
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x2
        // Async call: UnityEngine.GameObject.SetActive x5
        // Async call: UnityEngine.GameObject.get_gameObject x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Object.DestroyImmediate x1
        // Async call: UnityEngine.Object.op_Implicit x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.set_localPosition x1
        // Generated implementations: 2, 3184 bytes total.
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

    public void PlayFloatingAnimation()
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
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_position(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B14;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B7:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.SetAsLastSibling(/* … */);

    B14:
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B25;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B22:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);

    B25:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B29;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B29:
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
        if (x8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B14;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (w9 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B14;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B14;
        UnityEngine.UI.Image.set_sprite(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public override void Setup(Action<MysekaiSiteType> onMoveSiteMap)
    {
        // Generated implementations: 1, 60 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B44;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.localScale;
        Mysekai.SiteMapIcon.SetImage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        AssetManager.LoadAssetBundle(/* … */);
        if (w9 == 0) goto B52;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B53;

    B50:
        if (w9 == 0) goto B54;

    B51:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B25;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B26;
        goto B44;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B44;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B46;

    B18:
        if (w8 == 0) goto B45;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return;

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B50;

    B53:
        Mysekai.SiteMapIcon.SetupSekaiEffect(/* … */);
        if (w9 != 0) goto B51;

    B54:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B25:
        Mysekai.SiteMapIcon.SetupHideCloud(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;

    B26:
        AssetManager.DisposeWaitOfFrame(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.localPosition;
        if (x21 == 0) goto B44;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        if (x8 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        CallIndirect(x9);
        if (x8 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsReleaseSiteViewData>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B44;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B42;
        Mysekai.UIPartsReleaseSiteBalloon.SetupTransitionButton(/* … */);

    B42:
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B44;
        Mysekai.SiteMapHideCloud.SetupCloud(/* … */);
        TailCall(Sekai.Mysekai.SiteMapIcon.SetupBirthdayHarvestIcon);

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupBirthdayHarvestIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;

    B5:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B29:
        Mysekai.SiteMapIcon.GetMasterBirthdayPartiesByPlant(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B36;
        if (x23 == 0) goto B25;

    B9:
        if (x24 == 0) goto B25;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        System.Math.Min(/* … */);
        // cmp w22, w0
        if (ArmCondition.GE) goto B36;
        if (x8 == 0) goto B25;
        // cmp w22, w9
        if (ArmCondition.HS) goto B27;
        if (x9 == 0) goto B25;
        // cmp w22, w10
        if (ArmCondition.HS) goto B27;
        if (x0 == 0) goto B25;
        Mysekai.SiteMapBirthdayPlantIconCell.Setup(/* … */);
        if (x8 == 0) goto B25;
        // cmp w22, w9
        if (ArmCondition.HS) goto B27;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x23 != 0) goto B9;

    B25:
        UnresolvedCall();

    B36:
        return;

    B27:
        UnresolvedCall();
    }

    private void SetupHideCloud(AssetBundleLoader assetBundleLoader)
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

    B2:
        if (x20 == 0) goto B14;
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x20 == 0) goto B14;
        _ = UnityEngine.GameObject.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B9:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupSekaiEffect(AssetBundleLoader assetBundleLoader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B11:
        if (x20 == 0) goto B14;
        _ = Coffee.UIExtensions.UIParticle.scale;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.localScale;
        Coffee.UIExtensions.UIParticle.set_scale(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void ShowSiteIcon(bool isSiteRelease)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B8;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B19;

    B8:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B12:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B16:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);

    B19:
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.GameObject.SetActive);

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B22:
        return;

    B23:
        UnresolvedCall();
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
        if (x8 == 0) goto B17;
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
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B14;

    B13:
        Mysekai.SiteMapIcon.ShowSiteIcon(/* … */);

    B14:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        UnityEngine.Transform.set_position(/* … */);
        Mysekai.SiteMapIcon.PlayInAnimation(/* … */);
        if (x0 == 0) goto B17;
        // cmp w21, w19
        TailCall(UnityEngine.GameObject.SetActive);

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public void StopFloatingAnimation()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    public CustomButton get_ButtonObject()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
