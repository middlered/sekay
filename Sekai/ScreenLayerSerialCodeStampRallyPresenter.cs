// Sekai.ScreenLayerSerialCodeStampRallyPresenter
namespace Sekai;

class ScreenLayerSerialCodeStampRallyPresenter
{
    public ScreenLayerSerialCodeStampRallyPresenter()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if (x21 == 0) goto B12;
        if (x0 == 0) goto B29;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x21 == 0) goto B22;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        // cmp w0, #2
        if (ArmCondition.NE) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        AssetManager.Dispose(/* … */);

    B35:
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B22;
        ScreenLayerSerialCodeStampRallyView.Dispose(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B20;
        // cmp x9, x1
        if (ArmCondition.NE) goto B19;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B21;

    B19:
        UnresolvedCall();

    B20:

    B21:
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
    }

    public UniTask ExecuteReceiveProcess()
    {
        // Async MoveNext: 4876 bytes, 331 blocks, 137 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.ScreenLayerSerialCodeStampRallyPresenter.ShowInitializeErrorDialog x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SerialCodeCampaignUtility.ShowActionSetReleaseDialog x1
        // Async call: Sekai.SerialCodeCampaignUtility.ShowAreaReleaseDialog x1
        // Async call: Sekai.SerialCodeCampaignUtility.ShowCostume3DRewardDialog x1
        // Async call: Sekai.SerialCodeCampaignUtility.ShowRewardDialog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Delegate.Combine x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x6
        // Generated implementations: 3, 4940 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnPressBackKey()
    {
        return;
    }

    public UniTask PrepareDisplay()
    {
        // Async MoveNext: 1916 bytes, 121 blocks, 44 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.ScreenLayerSerialCodeStampRallyView.SetTexture x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.ReleaseNetworkIndicatorScreen x2
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x5
        // Generated implementations: 2, 1928 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PrepareSerialCodeThumbnailsAsync()
    {
        // Async MoveNext: 1176 bytes, 79 blocks, 32 conditional branches.
        // Async call: Sekai.ScreenLayerSerialCodeStampRallyView.CreateSerialCodeThumbnails x1
        // Async call: Sekai.ScreenLayerSerialCodeStampRallyView.ShowReceivedEffect x1
        // Generated implementations: 2, 1188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PrepareTextureAsync()
    {
        // Async MoveNext: 1124 bytes, 71 blocks, 29 conditional branches.
        // Async call: Sekai.ScreenLayerSerialCodeStampRallyView.SetTexture x1
        // Generated implementations: 2, 1136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(ScreenLayerSerialCodeStampRallyView view, ScreenLayerSerialCodeStampRallyBootData bootArg)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<ScreenLayerSerialCodeStampRallyModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B24;
        ScreenLayerSerialCodeStampRallyView.Setup(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        return;

    B12:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();
    }

    public void ShowInitializeErrorDialog()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public bool get_IsFinish()
    {
        return Result();
    }

    public bool get_ShouldRefreshArea()
    {
        if (x8 == 0) goto B2;

    B2:
        return Result();
    }

    private void set_IsFinish(bool value)
    {
        return;
    }

}
