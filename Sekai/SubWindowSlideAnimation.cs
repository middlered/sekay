// Sekai.SubWindowSlideAnimation
namespace Sekai;

class SubWindowSlideAnimation
{
    public SubWindowSlideAnimation()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override UniTask CloseAnimation(CancellationToken ct)
    {
        // Async MoveNext: 1124 bytes, 70 blocks, 30 conditional branches.
        // Async call: Sekai.SubWindowSlideAnimation.GetCloseTarget x1
        // Generated implementations: 2, 1136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void CloseImmediately()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B8;
        // cmp x9, x8
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        return;

    B8:
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        SubWindowSlideAnimation.GetCloseTarget(/* … */);
        if (x20 == 0) goto B12;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B12:
        UnresolvedCall();
    }

    public override void Complete()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenSlideInOut.Complete);

    B8:
        UnresolvedCall();
    }

    private Vector2 GetCloseTarget()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = SubWindowSlideAnimation.SlideSize;
        return Result();

    B7:
        _ = SubWindowSlideAnimation.SlideSize;
        return Result();

    B8:
        _ = SubWindowSlideAnimation.SlideSize;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public override void InitializeAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B7;
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
    }

    public override UniTask OpenAnimation(CancellationToken ct)
    {
        // Async MoveNext: 1224 bytes, 82 blocks, 34 conditional branches.
        // Async call: Sekai.SubWindowSlideAnimation.get_SlideSize x3
        // Generated implementations: 2, 1236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private Vector2 get_SlideSize()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B8;
        if (x8 == 0) goto B11;
        if (x0 != 0) goto B7;
        goto B11;

    B5:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;

    B7:
        _ = UnityEngine.RectTransform.sizeDelta;
        return Result();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

}
