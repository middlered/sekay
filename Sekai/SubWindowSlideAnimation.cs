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
        // Async MoveNext: 1080 bytes, 67 blocks, 27 conditional branches.
        // Async call: Sekai.SubWindowSlideAnimation.GetCloseTarget x1
        // Generated implementations: 2, 1092 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = SubWindowSlideAnimation.SlideSize;
        return Result();

    B13:
        _ = SubWindowSlideAnimation.SlideSize;
        return Result();

    B14:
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
        // Async MoveNext: 1188 bytes, 79 blocks, 31 conditional branches.
        // Async call: Sekai.SubWindowSlideAnimation.get_SlideSize x3
        // Generated implementations: 2, 1200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private Vector2 get_SlideSize()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B19;
        if (w8 != 0) goto B21;
        if (x8 == 0) goto B11;
        if (x0 != 0) goto B20;
        goto B11;

    B19:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;

    B20:
        _ = UnityEngine.RectTransform.sizeDelta;
        goto B23;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:

    B23:
        return Result();

    B11:
        UnresolvedCall();
    }

}
