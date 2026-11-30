// Sekai.ScreenCameraStack
namespace Sekai;

class ScreenCameraStack
{
    public ScreenCameraStack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public void AddToStack(Camera camera, int priority)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(/* … */);
        if (x0 == 0) goto B18;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B5;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (w8 == 0) goto B14;
        if (x21 == 0) goto B15;

    B12:
        if (x20 == 0) goto B18;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        TailCall(Sekai.ScreenCameraStack.StackToBaseCamera);

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B18:
        UnresolvedCall();
    }

    public Camera CreateEmptyBaseCamera(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B7;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B7;
        UnityEngine.Transform.set_parent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(/* … */);
        if (x19 == 0) goto B7;
        UnityEngine.Camera.set_backgroundColor(/* … */);
        UnityEngine.Camera.set_clearFlags(/* … */);
        UnityEngine.Camera.set_cullingMask(/* … */);
        UnityEngine.Camera.set_useOcclusionCulling(/* … */);
        if (x20 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    public void SetBaseCamera(Camera camera)
    {
        UnresolvedCall();
        UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;
        if (w9 == 0) goto B3;

    B3:
        TailCall(Sekai.ScreenCameraStack.StackToBaseCamera);

    B4:
        UnresolvedCall();
    }

    private void StackToBaseCamera()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Rendering.Universal.UniversalAdditionalCameraData.cameraStack;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (w0 == 0) goto B12;
        // cmp w2, #1
        if (ArmCondition.LT) goto B13;
        System.Array.Clear(/* … */);
        goto B13;

    B12:

    B13:
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = UnityEngine.Rendering.Universal.UniversalAdditionalCameraData.cameraStack;
        if (x20 == 0) goto B28;
        if (x0 == 0) goto B26;
        UnresolvedCall();
        goto B15;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return;

    B26:
        UnresolvedCall();
        goto B29;

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();

    B29:

    B30:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B3;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public Camera get_BaseCamera()
    {
        return Result();
    }

}
