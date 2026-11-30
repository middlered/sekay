// Sekai.UI.BalloonView.BalloonViewArea<object>
namespace Sekai.UI.BalloonView;

class BalloonViewArea<object>
{
    static BalloonViewArea()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B5:
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public BalloonViewArea()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private BalloonViewArea<T>.LayoutType GetLayoutType(RectTransform area, RectTransform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B13;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B13;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x21 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.LS) goto B14;
        if (x0 == 0) goto B13;
        ScreenManager.WorldToScreenPoint(/* … */);
        _ = ScreenManager.Instance;
        if (x20 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.LS) goto B14;
        if (x0 == 0) goto B13;
        ScreenManager.WorldToScreenPoint(/* … */);
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s0, #0.0
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public void ShowBalloon(T data, RectTransform parent)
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
        if (x22 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8
        goto B6;

    B5:

    B6:
        UI.BalloonView.BalloonViewArea<object>.GetLayoutType(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        // cmp w23, #0
        // cmp w23, #1
        if (x24 == 0) goto B22;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        UnityEngine.Resources.Load(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.Instantiate(/* … */);
        if (x0 == 0) goto B22;
        // cmp x8, x1
        if (ArmCondition.NE) goto B23;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Component.transform;
        if (x23 == 0) goto B22;
        if (x0 == 0) goto B20;
        // cmp x9, x8
        goto B21;

    B20:

    B21:
        UI.UIPartsBalloonView.Setup<object>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

}
