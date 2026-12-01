// Sekai.LiveSpriteButton
namespace Sekai;

class LiveSpriteButton
{
    static LiveSpriteButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public LiveSpriteButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CalculateBounds(Camera camera)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Renderer.bounds;
        if (x20 == 0) goto B3;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    private void KillPressTween()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B3:
        return;
    }

    private void LateUpdate()
    {
        TailCall(Sekai.LiveSpriteButton.UpdateTouches);
    }

    public void OnClick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void ScaleDown()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        TailCall(Unresolved);
    }

    private void ScaleUp()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B3:
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        TailCall(Unresolved);
    }

    public void Setup(Action onClick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.localScale;
        return;

    B6:
        UnresolvedCall();
    }

    private void UpdateMouse()
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        UnityEngine.Input.GetMouseButtonDown(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp w20, w8
        if (ArmCondition.NE) goto B14;
        _ = UnityEngine.Input.mousePosition;
        // fcmp s2, s0
        if (ArmCondition.GT) goto B14;
        // fcmp s2, s0
        if (ArmCondition.MI) goto B14;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B14;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B14;
        LiveSpriteButton.ScaleDown(/* … */);
        return;

    B12:
        UnityEngine.Input.GetMouseButtonUp(/* … */);
        if (w0 == 0) goto B14;
        if (w8 == 0) goto B15;

    B14:
        return;

    B15:
        _ = UnityEngine.Input.mousePosition;
        // fcmp s2, s0
        if (ArmCondition.GT) goto B21;
        // fcmp s2, s0
        if (ArmCondition.MI) goto B21;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B21;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B21;
        if (x8 == 0) goto B24;
        CallIndirect(x9);
        LiveSpriteButton.ScaleUp(/* … */);

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    private void UpdateTouches()
    {
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = UnityEngine.Input.touches;
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        if (x0 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        goto B10;

    B7:
        if (w8 == 0) goto B27;

    B8:

    B9:
        // cmp x23, x8
        if (ArmCondition.GE) goto B34;

    B10:
        UnresolvedCall();
        _ = UnityEngine.Touch.position;
        _ = UnityEngine.Touch.phase;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B15;
        if (w0 != 0) goto B9;
        if (w8 == 0) goto B21;
        // cmp w24, w8
        if (ArmCondition.NE) goto B9;
        goto B22;

    B15:
        _ = UnityEngine.Touch.fingerId;
        // cmp w24, w0
        if (ArmCondition.NE) goto B9;
        // fcmp s0, s9
        if (ArmCondition.GT) goto B7;
        // fcmp s0, s9
        if (ArmCondition.MI) goto B7;
        // fcmp s0, s8
        if (ArmCondition.GT) goto B7;
        // fcmp s0, s8
        if (ArmCondition.MI) goto B7;
        goto B28;

    B21:
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.NE) goto B9;

    B22:
        // fcmp s0, s9
        if (ArmCondition.GT) goto B9;
        // fcmp s0, s9
        if (ArmCondition.MI) goto B9;
        // fcmp s0, s8
        if (ArmCondition.GT) goto B9;
        // fcmp s0, s8
        if (ArmCondition.MI) goto B9;
        goto B38;

    B27:
        UnresolvedCall();
        goto B8;

    B38:
        LiveSpriteButton.ScaleDown(/* … */);
        _ = UnityEngine.Touch.fingerId;
        goto B33;

    B28:
        if (x8 == 0) goto B35;
        CallIndirect(x9);
        LiveSpriteButton.ScaleUp(/* … */);
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:

    B33:

    B34:
        return;

    B35:
        UnresolvedCall();
    }

}
