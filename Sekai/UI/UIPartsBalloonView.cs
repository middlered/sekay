// Sekai.UI.UIPartsBalloonView
namespace Sekai.UI;

class UIPartsBalloonView
{
    public UIPartsBalloonView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool AdjustLayout(Vector2 source, Vector2 target, bool isRight)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B21;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;

    B6:
        ScreenManager.WorldToScreenPoint(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.WorldToScreenPoint(/* … */);
        if (w20 == 0) goto B13;
        // fcmp s9, #0.0
        if (ArmCondition.LE) goto B13;
        if (x19 == 0) goto B21;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B28;

    B13:
        if ((w20 & (1UL << 0)) != 0) goto B20;
        // fcmp s9, #0.0
        if (ArmCondition.PL) goto B20;
        if (x19 == 0) goto B21;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:

    B28:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    private void CheckClose(bool isHit)
    {
        if ((w1 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.UI.UIPartsBalloonView.Close);
    }

    private void Close()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B16;

    B14:
        UnityEngine.Object.Destroy(/* … */);
        if (x19 == 0) goto B10;

    B4:
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B15:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B14;

    B16:
        UnresolvedCall();
        UnityEngine.Object.Destroy(/* … */);
        if (x19 != 0) goto B4;

    B10:
        return;

    B11:
        TailJumpIndirect(x2);
    }

    private void SetCanvas()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Canvas.set_overrideSorting(/* … */);
        if (x21 == 0) goto B8;
        _ = UnityEngine.Canvas.sortingLayerName;
        UnityEngine.Canvas.set_sortingLayerName(/* … */);
        _ = UnityEngine.Canvas.sortingOrder;
        UnityEngine.Canvas.set_sortingOrder(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        _ = UnityEngine.Canvas.sortingLayerName;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        _ = UnityEngine.Component.gameObject;
        Extensions.GameObjectExtensions.SetLayer(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void SetContent<T>(BalloonViewContent<T> contentPrefab, T data)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        if (x8 == 0) goto B6;

    B2:
        if (w8 != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallIndirect(x9);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        goto B3;

    B8:
        UnresolvedCall();
    }

    private void SetLayout(RectTransform areaRect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B13;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        if (x20 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.LS) goto B14;
        if (x21 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.LS) goto B14;
        UI.UIPartsBalloonView.AdjustLayout(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return;

    B10:
        if (w8 == 0) goto B14;
        if (w8 == 0) goto B14;
        TailCall(Sekai.UI.UIPartsBalloonView.AdjustLayout);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public UniTask Setup<T>(BalloonViewContent<T> contentPrefab, T data, RectTransform areaRect, RectTransform parentRect)
    {
        if (x8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 2.
}
