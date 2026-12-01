// Sekai.SekaiBG
namespace Sekai;

class SekaiBG
{
    public SekaiBG()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Destroy()
    {
        return;
    }

    public void Hidden(Action onFinished)
    {
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B6;
        UnityEngine.Transform.set_localPosition(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B27;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B27;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B28;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectTransform.sizeDelta;

    B28:
        if (w9 == 0) goto B30;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B25;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B22:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        UnityEngine.Transform.set_localScale(/* … */);

    B25:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    public void OnFinishHidden()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void OnFinishShow()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnFinishedLoadBG(AssetBundleLoader loader)
    {
        return;
    }

    public void OnShowUI()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void Show(Action onFinished, Action onShowUI)
    {
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_localPosition(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        if (x8 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Transition()
    {
        return;
    }

    public SekaiBG.Status get_CurrentStatus()
    {
        return Result();
    }

    public bool get_IsActive()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_IsDuringTransition()
    {
        // cmp w8, #1
        return Result();
    }

}
