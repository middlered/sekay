// Sekai.TutorialUnitQuestionCenter
namespace Sekai;

class TutorialUnitQuestionCenter
{
    public TutorialUnitQuestionCenter()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Vector3 CalcLerpPoint(Vector3 p0, Vector3 p1, Vector3 p2, float t)
    {
        // fcmp s16, s17
        // fcmp s16, #0.0
        return Result();
    }

    public void ChangeUnit(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.LoadAssetBundle(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnitUtility.GetImageRuleName(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B8:
        UnresolvedCall();
    }

    public UniTask FinalAnimation(Action onFinished)
    {
        // Async MoveNext: 2384 bytes, 139 blocks, 52 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.DOTween.To x1
        // Async call: Sekai.ScenarioStudioCamera.AttachBlur x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x3
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Transform.set_localScale x1
        // Async call: UnityEngine.Transform.set_position x1
        // Generated implementations: 4, 2464 bytes total.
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

    public void Initialize(TutorialFilterStudio studio)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B14;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B14;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x19 == 0) goto B14;
        TailJumpIndirect(x2);

    B14:
        UnresolvedCall();
    }

    private IEnumerator LerpThrow(GameObject target, Vector3 start, Vector3 half, Vector3 end, float duration)
    {
        // Generated implementations: 6, 468 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void OnAnimationFinished1()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void OnAnimationFinished2()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void StartAnimation(Action onFinished)
    {
        // Generated implementations: 3, 104 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = UnityEngine.UI.Graphic.rectTransform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(DG.Tweening.DOTween.To);

    B8:
        UnresolvedCall();
    }

}
