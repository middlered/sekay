// Sekai.TreeTalkBalloon
namespace Sekai;

class TreeTalkBalloon
{
    public TreeTalkBalloon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B11:
        if (x0 != 0) goto B15;
        goto B8;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B14:
        UnresolvedCall();
        if (x21 == 0) goto B8;

    B15:
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B8:
        UnresolvedCall();
    }

    public void FadeIn(float duration)
    {
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B4;
        if (x0 == 0) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B6:
        UnresolvedCall();
    }

    private void FadeInText(float duration)
    {
        if (x0 == 0) goto B4;
        TMPro.TMP_Text.set_alpha(/* … */);
        if (x0 == 0) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B3:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void FadeOut(float duration)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B6;
        if (x0 == 0) goto B11;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B11:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B8:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B11:
        return;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B13:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B22;
        if (x0 == 0) goto B22;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B22;
        _ = UnityEngine.RectTransform.sizeDelta;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B22:
        UnresolvedCall();
    }

    public void SetupHUD(Transform target, Vector2 mouseOffset, Camera mapCamera, Camera uiCamera)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public string get_TextBody()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.get_Text);

    B5:
        UnresolvedCall();
    }

    public float get_TimeScale()
    {
        return Result();
    }

    public void set_TextBody(string value)
    {
        if (x0 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        TailCall(Sekai.TreeTalkBalloon.FadeInText);

    B4:
        UnresolvedCall();
    }

    public void set_TimeScale(float value)
    {
        return;
    }

}
