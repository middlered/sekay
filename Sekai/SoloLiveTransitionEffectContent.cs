// Sekai.SoloLiveTransitionEffectContent
namespace Sekai;

class SoloLiveTransitionEffectContent
{
    public SoloLiveTransitionEffectContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B0;
        return;

    B0:
        TailCall(Sekai.SoloLiveTransitionEffectContent.StopAllEffect);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetSoloTransitionEffectBundleName(/* … */);
        if (x19 == 0) goto B6;

    B3:
        TailCall(Sekai.AssetManager.Dispose);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetSoloTransitionEffectBundleName(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void PlayButtonEffect()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public UniTask PlayStartEffect(CancellationToken ct)
    {
        // Async MoveNext: 1148 bytes, 75 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Animator.Play x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 1160 bytes total.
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

    public void PlayTapEffect()
    {
        SoloLiveTransitionEffectContent.StopAllEffect(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Animator.Play);

    B4:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetSoloTransitionEffectBundleName(/* … */);
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B18;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B10:
        if (w8 == 0) goto B25;
        AssetBundleNames.GetSoloTransitionEffectBundleName(/* … */);
        if (w9 == 0) goto B26;

    B24:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 != 0) goto B27;
        goto B18;

    B25:
        UnresolvedCall();
        AssetBundleNames.GetSoloTransitionEffectBundleName(/* … */);
        if (w9 != 0) goto B24;

    B26:
        UnresolvedCall();
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B18;

    B27:
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B10;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void StopAllEffect()
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public bool get_SuppressAwakeStopEffect()
    {
        return Result();
    }

    public void set_SuppressAwakeStopEffect(bool value)
    {
        return;
    }

}
