// Sekai.Mysekai.MysekaiConvertFixtureSlotCellGaugeView
namespace Sekai.Mysekai;

class MysekaiConvertFixtureSlotCellGaugeView
{
    public MysekaiConvertFixtureSlotCellGaugeView()
    {
        UnityEngine.AnimationCurve.Linear(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        UnresolvedCall();
        if (x20 == 0) goto B6;
        Mysekai.MysekaiConvertFixtureSlotView.DisposeImage(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.UIPartsMysekaiConvertItem.Dispose(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.UIWaveGaugeAnimation.Dispose(/* … */);
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        TailCall(Sekai.Extensions.TransformExtensions.DestroyAllChildren);

    B6:
        UnresolvedCall();
    }

    private void OnSelected()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public UniTask PlayConvertStartAsync(MysekaiConvertFurnitureSlotModel slotModel)
    {
        // Async MoveNext: 2252 bytes, 156 blocks, 55 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.MysekaiConvertFixtureSlotView.SetupImage x1
        // Async call: Sekai.Mysekai.MysekaiConvertFixtureSlotView.SetupSlotNumber x1
        // Async call: Sekai.Mysekai.MysekaiConvertFurnitureSlotModel.SetupSlotState x2
        // Async call: Sekai.Mysekai.UIPartsMysekaiConvertItem.Setup x1
        // Async call: Sekai.Mysekai.UIWaveGaugeAnimation.FadeInAsync x1
        // Async call: Sekai.Mysekai.UIWaveGaugeAnimation.Hide x1
        // Async call: Sekai.Mysekai.UIWaveGaugeAnimation.SetProgress x1
        // Async call: Sekai.Mysekai.UIWaveGaugeAnimation.Show x1
        // Async call: Sekai.UI.CustomTextMesh.SetActive x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.String.Format x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x6
        // Generated implementations: 2, 2264 bytes total.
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

    public UniTask PlayReceiveAsync(float fromProgress, float toProgress)
    {
        // Async MoveNext: 744 bytes, 35 blocks, 11 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: DG.Tweening.DOVirtual.Float x1
        // Async call: DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 3, 784 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayShortenAsync(float currentProgress)
    {
        // Async MoveNext: 776 bytes, 35 blocks, 11 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: DG.Tweening.DOVirtual.Float x1
        // Async call: DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 3, 816 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Refresh(MysekaiConvertFurnitureSlotModel slotModel)
    {
        if (x1 == 0) goto B11;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.Mysekai.MysekaiConvertFixtureSlotCellGaugeView.RefreshInProcessing);

    B9:
        TailCall(Sekai.Mysekai.MysekaiConvertFixtureSlotCellGaugeView.RefreshInComplete);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void RefreshInComplete(MysekaiConvertFurnitureSlotModel slotModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x20 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B8;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void RefreshInProcessing(MysekaiConvertFurnitureSlotModel slotModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x19 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B10;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.UIWaveGaugeAnimation.Show(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.UIWaveGaugeAnimation.SetProgress(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(MysekaiConvertFurnitureSlotModel slotModel, Action onSelected)
    {
        if (x1 == 0) goto B9;
        if (x23 == 0) goto B9;
        Mysekai.MysekaiConvertFixtureSlotView.SetupImage(/* … */);
        Mysekai.MysekaiConvertFixtureSlotView.SetupSlotNumber(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.UIPartsMysekaiConvertItem.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.GT) goto B18;
        if (w8 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        Mysekai.MysekaiConvertFixtureSlotCellGaugeView.SetupInReady(/* … */);
        goto B14;

    B18:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #3
        if (ArmCondition.NE) goto B14;
        Mysekai.MysekaiConvertFixtureSlotCellGaugeView.SetupInComplete(/* … */);
        goto B14;

    B4:
        Mysekai.MysekaiConvertFixtureSlotCellGaugeView.SetupInLocked(/* … */);
        goto B14;

    B21:
        Mysekai.MysekaiConvertFixtureSlotCellGaugeView.SetupInProcessing(/* … */);

    B14:
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public void SetupEffect()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.Instantiate<object>(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.UIWaveGaugeAnimation.SetupEffect(/* … */);
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnityEngine.Object.Instantiate<object>(/* … */);
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnityEngine.Object.Instantiate<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
        goto B26;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(CP.LogUtility.LogException);

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupInComplete(MysekaiConvertFurnitureSlotModel slotModel)
    {
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.MysekaiConvertFixtureSlotCellGaugeView.RefreshInComplete(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.UIWaveGaugeAnimation.Show(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.UIWaveGaugeAnimation.SetProgress(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B14:
        UnresolvedCall();
    }

    private void SetupInLocked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.UIWaveGaugeAnimation.Hide(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B15:
        UnresolvedCall();
    }

    private void SetupInProcessing(MysekaiConvertFurnitureSlotModel slotModel)
    {
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.Mysekai.MysekaiConvertFixtureSlotCellGaugeView.RefreshInProcessing);

    B12:
        UnresolvedCall();
    }

    private void SetupInReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.UIWaveGaugeAnimation.Hide(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B15:
        UnresolvedCall();
    }

}
