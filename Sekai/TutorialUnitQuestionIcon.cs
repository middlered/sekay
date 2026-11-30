// Sekai.TutorialUnitQuestionIcon
namespace Sekai;

class TutorialUnitQuestionIcon
{
    public TutorialUnitQuestionIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B8;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private UniTask DesideCore(Vector3 targetPosition, Action<TutorialUnitQuestionIcon> onFinish)
    {
        // Async MoveNext: 2196 bytes, 139 blocks, 54 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: DG.Tweening.ShortcutExtensions.DOMove x1
        // Async call: DG.Tweening.ShortcutExtensions.DOScale x2
        // Async call: DG.Tweening.TweenSettingsExtensions.SetDelay<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x2
        // Async call: DG.Tweening.TweenSettingsExtensions.SetLoops<object> x1
        // Async call: Sekai.TutorialUnitQuestionIcon.EmitDecideEffect x1
        // Async call: Sekai.TutorialUnitQuestionIcon.FadeIcon x1
        // Async call: Sekai.TutorialUnitQuestionIcon.FadeQuestion x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_transform x4
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 3, 2240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void EmitDecideEffect(Vector3 posotion)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_position(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B10;
        TailCall(CP.DestroyAtTime.Setup);

    B10:
        UnresolvedCall();
    }

    public void FadeIcon(float target, float duration, float dellay = 0)
    {
        // Generated implementations: 3, 244 bytes total.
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
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);

    B7:
        UnresolvedCall();
    }

    public void FadeLine(float target, float duration, float dellay = 0)
    {
        // Generated implementations: 2, 204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.To(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetDelay<object>);
    }

    public void FadeQuestion(float target, float duration, float dellay = 0)
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.To(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetDelay<object>);
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B25;
        UnityEngine.LineRenderer.set_positionCount(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.LineRenderer.set_startWidth(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.LineRenderer.set_endWidth(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.LineRenderer.set_startColor(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.LineRenderer.set_endColor(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.LineRenderer.set_positionCount(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.LineRenderer.set_startColor(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.LineRenderer.set_endColor(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.LineRenderer.set_startWidth(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.LineRenderer.set_endWidth(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x20 == 0) goto B25;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x20 == 0) goto B25;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B25;
        TailJumpIndirect(x2);

    B25:
        UnresolvedCall();
    }

    private void OnClick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private void OnFinishShowQuestion()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    private void SetIconNote()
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
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B8:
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
        UnresolvedCall();

    B2:
        TutorialUnitQuestionIcon.SetIconNote(/* … */);
        // cmp w8, #4
        if (ArmCondition.HI) goto B5;
        TailJumpIndirect(x10);
        goto B10;

    B5:
        return;
        goto B10;
        goto B10;
        goto B10;

    B10:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(Unresolved);
    }

    private IEnumerator ShowCore(ScreenLayerTutorialUnitQuestion.QuestionData data)
    {
        // Generated implementations: 9, 2144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ShowQuestion(ScreenLayerTutorialUnitQuestion.QuestionData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void StartDecision(Vector3 targetPosition, Action<TutorialUnitQuestionIcon> onFinish)
    {
        TutorialUnitQuestionIcon.StopImageSwing(/* … */);
        TailCall(Sekai.TutorialUnitQuestionIcon.DesideCore);
    }

    public void StartImageSwing()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    public void StopImageSwing()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        UnityEngine.Transform.set_localPosition(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public Action<TutorialUnitQuestionIcon> get_OnClickIcon()
    {
        return Result();
    }

    public bool get_TapEnable()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B2:
        UnresolvedCall();
    }

    public UnitType get_Unit()
    {
        return Result();
    }

    public void set_OnClickIcon(Action<TutorialUnitQuestionIcon> value)
    {
        TailCall(Unresolved);
    }

    public void set_TapEnable(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

}
