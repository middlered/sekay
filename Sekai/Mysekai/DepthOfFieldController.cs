// Sekai.Mysekai.DepthOfFieldController
namespace Sekai.Mysekai;

class DepthOfFieldController
{
    public DepthOfFieldController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private Vector3 GetCenterPosition(Transform[] transforms)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B31;
        if (x8 == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        goto B13;

    B12:
        // cmp x24, x8
        if (ArmCondition.GE) goto B19;

    B13:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        goto B17;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B17:
        if (x20 == 0) goto B26;
        _ = UnityEngine.Transform.position;
        goto B12;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B24;

    B19:
        if (w23 == 0) goto B33;
        goto B25;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:

    B24:

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    public void OnUpdate(float deltaTime, FieldCamera fieldCamera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        Mysekai.DepthOfFieldController.UpdateFocus(/* … */);
        Mysekai.DepthOfFieldController.UpdateDof(/* … */);
        TailCall(Sekai.Mysekai.DepthOfFieldController.UpdateFxaa);
    }

    public void SetFocus(Transform target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        if (x20 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B9;

    B5:
        if (w8 == 0) goto B8;
        UnresolvedCall();
        TailCall(Unresolved);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetFocus(Transform[] targets)
    {
        TailCall(Unresolved);
    }

    public void Setup(EnvironmentPostProcessingView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.Object.op_Equality);
    }

    private void UpdateDof()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        Mysekai.EnvironmentPostProcessingView.GetOrAddComponent<object>(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B12;
        if (x19 == 0) goto B12;
        if (x9 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.Rendering.VolumeParameter<__Il2CppFullySharedGenericType>.Override(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateFocus(ref float focusDepth, float deltaTime, FieldCamera fieldCamera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x21 == 0) goto B19;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        Mysekai.DepthOfFieldController.GetCenterPosition(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Camera.WorldToViewportPoint(/* … */);
        // fcmp s3, s4
        if (ArmCondition.MI) goto B18;
        // fcmp s1, s3
        if (ArmCondition.PL) goto B16;
        goto B18;

    B16:
        // fcmp s1, s2
        if (ArmCondition.LE) goto B6;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void UpdateFxaa()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        Mysekai.EnvironmentPostProcessingView.GetOrAddComponent<object>(/* … */);
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B7:
        if (w8 == 0) goto B12;

    B8:
        if (x19 != 0) goto B13;
        goto B21;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B12:
        UnresolvedCall();
        if (x19 == 0) goto B21;

    B13:
        UnityEngine.Rendering.VolumeParameter<__Il2CppFullySharedGenericType>.Override(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B16:
        if (x19 == 0) goto B21;

    B17:
        UnityEngine.Rendering.VolumeParameter<__Il2CppFullySharedGenericType>.Override(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B20:
        UnresolvedCall();
        if (x19 != 0) goto B17;

    B21:
        UnresolvedCall();
    }

}
