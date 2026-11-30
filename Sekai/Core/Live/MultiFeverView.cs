// Sekai.Core.Live.MultiFeverView
namespace Sekai.Core.Live;

class MultiFeverView
{
    static MultiFeverView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public MultiFeverView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.Multiplay.MultiLiveUtility.GetFeverModeParameter);
    }

    public void EndFeverMode()
    {
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    private void Fade(SpriteRenderer[] targetRenderers, float value)
    {
        if (x1 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B3:
        if (x0 == 0) goto B8;
        _ = UnityEngine.SpriteRenderer.color;
        // cmp w20, w8
        if (ArmCondition.HS) goto B9;
        if (x0 == 0) goto B8;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private void FadeIn(SpriteRenderer[] targetRenderers, float duration)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Core.Live.MultiFeverView.<>c__DisplayClass48_0>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        Core.Live.MultiFeverView.Fade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(DG.Tweening.DOVirtual.Float);

    B4:
        UnresolvedCall();
    }

    private void FadeInFeverChance()
    {
        // Generated implementations: 2, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Live.MultiFeverView.FadeIn(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B7;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B7:
        UnresolvedCall();
    }

    private void FadeInFeverLineText(SpriteRenderer target, float duration = 0.2)
    {
        if (x1 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x20 == 0) goto B5;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        DG.Tweening.ShortcutExtensions43.DOColor(/* … */);
        DG.Tweening.ShortcutExtensions43.DOColor(/* … */);
        _ = UnityEngine.Component.transform;
        TailCall(DG.Tweening.ShortcutExtensions.DOLocalMoveX);

    B5:
        UnresolvedCall();
    }

    private void FadeOut(SpriteRenderer[] targetRenderers, float duration)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Core.Live.MultiFeverView.<>c__DisplayClass49_0>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        Core.Live.MultiFeverView.Fade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(DG.Tweening.DOVirtual.Float);

    B4:
        UnresolvedCall();
    }

    private void FadeOutFeverLineText(SpriteRenderer target, float duration = 0.2)
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Core.Live.MultiFeverView.<>c__DisplayClass40_0>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions43.DOColor(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B4:
        UnresolvedCall();
    }

    public void Load()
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

    B2:
        Core.Live.MultiFeverView.LoadObject(/* … */);
        UnresolvedCall();
        Core.Live.MultiFeverView.LoadObject(/* … */);
        UnresolvedCall();
        Core.Live.MultiFeverView.LoadObject(/* … */);
        UnresolvedCall();
        Core.Live.MultiFeverView.LoadObject(/* … */);
        UnresolvedCall();
        Core.Live.MultiFeverView.LoadObject(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (x21 == 0) goto B17;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x20 == 0) goto B17;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        Core.Live.MultiFeverView.LoadObject(/* … */);
        UnresolvedCall();
        Core.Live.MultiFeverView.LoadObject(/* … */);
        UnresolvedCall();
        Core.Live.MultiFeverView.LoadObject(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B11:
        if (x10 == 0) goto B17;
        if (ArmCondition.NE) goto B11;

    B13:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private GameObject LoadObject(string name)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        AssetBundleUtility.LoadGameObject(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        goto B3;

    B8:
        UnresolvedCall();
    }

    private UniTask MoveObjectOffScreenAndBack(GameObject obj)
    {
        // Async MoveNext: 836 bytes, 56 blocks, 19 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.GameObject.get_transform x3
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.set_position x2
        // Generated implementations: 2, 848 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(DG.Tweening.DOTween.Kill);
    }

    public void OnUpdate()
    {
        Core.Live.MultiFeverView.UpdateFeverChanceFrame(/* … */);
        TailCall(Sekai.Core.Live.MultiFeverView.UpdateFeverGauge);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B21;
        // cmp w8, #0
        if (x8 == 0) goto B21;

    B17:
        // cmp w20, w9
        if (ArmCondition.GE) goto B22;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B17;

    B21:
        UnresolvedCall();

    B22:
        return;
    }

    private void SetupIsHideFrames()
    {
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        // cmp w8, #0
        return;

    B2:
        UnresolvedCall();
    }

    public void StartFeverMode(FeverMode mode)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Live.MultiFeverView.FadeOut(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B14;
        goto B16;

    B11:
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;

    B14:
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void StartProgress()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B4:
        UnresolvedCall();
    }

    private void UpdateFeverChanceFrame()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;

    B3:
        return;

    B4:
        // cmp w8, #1
        if (ArmCondition.HI) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:

    B8:
        if (x8 == 0) goto B16;

    B10:
        // cmp w22, w9
        if (ArmCondition.GE) goto B3;
        if (x0 == 0) goto B16;
        _ = UnityEngine.SpriteRenderer.color;
        if (x8 == 0) goto B16;
        // cmp w22, w9
        if (ArmCondition.HS) goto B17;
        if (x0 == 0) goto B16;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x8 != 0) goto B10;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private void UpdateFeverGauge(float requireFeverProgress, float requireSuperFeverProgress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.HI) goto B37;
        // fcmp s0, s1
        // fcmp s1, s2
        // fcmp s1, #0.0
        // fcmp s0, s2
        // fcmp s0, #0.0
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B38;

    B7:
        // cmp w22, w9
        if (ArmCondition.GE) goto B17;
        if (x0 == 0) goto B38;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B38;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B38;
        // cmp w22, w9
        if (ArmCondition.HS) goto B39;
        if (x0 == 0) goto B38;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        if (x8 != 0) goto B7;
        goto B38;

    B17:
        if (x8 == 0) goto B38;

    B19:
        // cmp w22, w9
        if (ArmCondition.GE) goto B29;
        if (x0 == 0) goto B38;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x20 == 0) goto B38;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B38;
        // cmp w22, w9
        if (ArmCondition.HS) goto B39;
        if (x0 == 0) goto B38;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        if (x8 != 0) goto B19;
        goto B38;

    B29:
        // fcmp s9, #0.0
        if (ArmCondition.LE) goto B37;
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x9 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;

    B35:
        if (x11 == 0) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        return;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    public void UpdateProgress(float progress, FeverMode mode)
    {
        // fcmp s1, s0
        return;
    }

    private UniTask Warmup()
    {
        // Async MoveNext: 1532 bytes, 94 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Core.Live.MultiFeverView.MoveObjectOffScreenAndBack x8
        // Generated implementations: 2, 1544 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public float get_FrontCameraSize()
    {
        return Result();
    }

    public void set_FrontCameraSize(float value)
    {
        return;
    }

}
