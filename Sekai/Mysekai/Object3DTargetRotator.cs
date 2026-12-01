// Sekai.Mysekai.Object3DTargetRotator
namespace Sekai.Mysekai;

class Object3DTargetRotator
{
    public Object3DTargetRotator(Transform targetTransform, Transform targetParentTransform, Transform cameraTransform, RectTransform targetRectTransform)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool IsMouseOverTargetImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Input.mousePosition;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetUICamera(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s5, s0
        if (ArmCondition.LT) goto B11;
        // fcmp s5, s0
        if (ArmCondition.LT) goto B11;
        // fcmp s4, s0

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private void MoveTarget(Vector3 direction)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.up;
        if (x20 == 0) goto B10;
        TailCall(UnityEngine.Transform.RotateAround);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void ResetTarget()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B13;
        UnityEngine.Transform.set_rotation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B13;
        TailCall(UnityEngine.Transform.set_localPosition);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void Update()
    {
        UnityEngine.Input.GetMouseButtonDown(/* … */);
        if (w0 == 0) goto B3;
        Mysekai.Object3DTargetRotator.IsMouseOverTargetImage(/* … */);
        if (w0 == 0) goto B11;
        _ = UnityEngine.Input.mousePosition;
        goto B11;

    B3:
        UnityEngine.Input.GetMouseButton(/* … */);
        if (w0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        _ = UnityEngine.Input.mousePosition;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B11;
        Mysekai.Object3DTargetRotator.MoveTarget(/* … */);

    B11:
        UnityEngine.Input.GetMouseButtonUp(/* … */);
        if (w0 == 0) goto B18;

    B18:
        return;
    }

}
