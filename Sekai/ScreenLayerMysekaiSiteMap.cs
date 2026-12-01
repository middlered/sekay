// Sekai.ScreenLayerMysekaiSiteMap
namespace Sekai;

class ScreenLayerMysekaiSiteMap
{
    public ScreenLayerMysekaiSiteMap()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ChangeSiteMapColor()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x20 == 0) goto B31;
        MasterDataManager.GetMysekaiPhenomena(/* … */);
        if (x0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMysekaiPhenomenaBackgroundColor(/* … */);
        if (x0 == 0) goto B18;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        ColorUtility.ColorCodeToColor(/* … */);
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        ColorUtility.ColorCodeToColor(/* … */);
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        ColorUtility.ColorCodeToColor(/* … */);
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        ColorUtility.ColorCodeToColor(/* … */);
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        ColorUtility.ColorCodeToColor(/* … */);
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        ColorUtility.ColorCodeToColor(/* … */);
        if (x19 == 0) goto B31;
        TailJumpIndirect(x2);

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();

    B19:
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B21:
        if (w8 == 0) goto B29;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogError(/* … */);
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B31:
        UnresolvedCall();
    }

    public void Dispose()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B32;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B32;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B32;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B7:
        if (x8 == 0) goto B32;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x8 == 0) goto B32;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B32;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B12:
        if (x8 == 0) goto B32;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x8 == 0) goto B32;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B32;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B17:
        if (x8 == 0) goto B32;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x8 == 0) goto B32;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B32;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B22:
        if (w8 == 0) goto B26;
        if (x21 == 0) goto B27;

    B24:
        if (x20 != 0) goto B30;
        goto B32;

    B26:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B32;

    B30:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        AssetManager.DisposeImmediate(/* … */);
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);

    B32:
        UnresolvedCall();
    }

    public SiteMapIconBase GetSiteObject(MysekaiSiteType siteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B16;
        // cmp w8, w19
        if (ArmCondition.NE) goto B4;
        goto B14;

    B13:

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B22;
        goto B15;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void LoadSprite()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B44;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B6:
        if (x0 != 0) goto B17;
        goto B44;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B9:
        if (x8 == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B11:
        if (w8 == 0) goto B47;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B44;

    B17:
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B44;
        UnityEngine.UI.Image.set_sprite(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B23;

    B20:
        if (x0 != 0) goto B31;
        goto B44;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B23:
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B25:
        if (w8 == 0) goto B51;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B44;

    B31:
        UnityEngine.UI.Image.set_sprite(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B35;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B36;

    B33:
        if (x0 == 0) goto B44;

    B34:
        TailCall(UnityEngine.UI.Image.set_sprite);

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B33;

    B36:
        if (x8 == 0) goto B53;
        if ((w8 & (1UL << 0)) == 0) goto B54;

    B38:
        if (w8 == 0) goto B55;

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        CP.LogUtility.LogError(/* … */);
        if (x0 != 0) goto B34;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B46:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B54:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B55:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B40;
        goto B41;
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnClickWeatherButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiWeatherDialog.Setup);

    B8:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        TailCall(Sekai.ScreenLayerMysekaiSiteMap.Dispose);
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        TailCall(Sekai.ScreenLayerMysekaiSiteMap.Dispose);
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerMysekaiSiteMap.SetEvent(/* … */);
        if (x0 == 0) goto B16;
        Mysekai.SiteMapPhenomenaView.Setup(/* … */);
        ScreenLayerMysekaiSiteMap.LoadSprite(/* … */);
        ScreenLayerMysekaiSiteMap.ResetSiteIcon(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        Mysekai.MysekaiTutorialManager.TryExecuteProcess(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        Mysekai.MysekaiTutorialManager.TryExecuteProcess(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        Mysekai.MysekaiTutorialManager.TryExecuteProcess(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        Mysekai.MysekaiTutorialManager.TryExecuteProcess(/* … */);

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void OnPushSiteMapIcon(MysekaiSiteType nextSiteType, Func<UniTask> onPlayAnimationAsync)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B16;
        // cmp w8, w21
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B8:
        // cmp w21, #8
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterBirthdayPartiesInSession(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        TailCall(Sekai.DialogUtility.ShowCommon1ButtonDialog);

    B12:
        if (x0 == 0) goto B16;
        _ = System.Threading.CancellationTokenSource.Token;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        Mysekai.MysekaiUtility.ChangeSiteProcessAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B16:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private UniTask PlaySiteOpenDirection(int currentSiteLv)
    {
        // Async MoveNext: 1168 bytes, 69 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSiteLevel x1
        // Async call: Sekai.Mysekai.SiteMapUtility.GetReleasedHarvestSite x1
        // Generated implementations: 2, 1180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlaySiteUnlockAnimation(int siteId)
    {
        // Async MoveNext: 2896 bytes, 198 blocks, 71 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.SiteMapIcon.PlayFloatingAnimation x2
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find x1
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x2
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Transform.SetAsLastSibling x2
        // Generated implementations: 3, 2944 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ResetSiteIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetEvent()
    {
        // Generated implementations: 1, 148 bytes total.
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
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B18;
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B16:
        UnresolvedCall();
        goto B19;

    B17:
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();

    B19:

    B20:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask SetupAsync()
    {
        // Async MoveNext: 1752 bytes, 120 blocks, 45 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MasterDataManager.GetMysekaiPhenomena x1
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.HasTopic x1
        // Async call: Sekai.Mysekai.SiteMapPhenomenaView.UpdatePhenomena x1
        // Async call: Sekai.ScreenLayerMysekaiSiteMap.ChangeSiteMapColor x1
        // Async call: Sekai.ScreenLayerMysekaiSiteMap.PlaySiteOpenDirection x1
        // Async call: Sekai.ScreenLayerMysekaiSiteMap.SiteMapInAnimation x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Behaviour.set_enabled x3
        // Generated implementations: 2, 1764 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SiteMapInAnimation(bool hasTopic, int currentSiteLv)
    {
        // Async MoveNext: 3772 bytes, 212 blocks, 76 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.MasterDataManager.get_MasterMysekaiRankReleases x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.ScreenLayerMysekaiSiteMap.<>c__DisplayClass22_0..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Transform.get_position x3
        // Generated implementations: 6, 3996 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void Update()
    {
        UnityEngine.Input.GetKeyDown(/* … */);
        if (w0 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        return;
    }

}
