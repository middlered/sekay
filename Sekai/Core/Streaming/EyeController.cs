// Sekai.Core.Streaming.EyeController
namespace Sekai.Core.Streaming;

class EyeController
{
    static EyeController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B9;
        if (w8 == 0) goto B8;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B8;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B8;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B8;
        UnresolvedCall();
        TailCall(Unresolved);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public EyeController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CleareMoveEye()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        TailCall(Sekai.Core.Streaming.EyeController.UpdateMoveEye);
    }

    public void MoveEye(Vector2 rate)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    public void Setup(CharacterModel characterModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        TailCall(Sekai.Core.Streaming.EyeController.SetupEyeMove);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        TailCall(Sekai.Core.Streaming.EyeController.SetupEyeMove);

    B8:
        UnresolvedCall();
    }

    private void SetupEyeMove()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x22 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B11:
        if (x0 == 0) goto B18;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B18;
        UnityEngine.Mesh.GetBlendShapeIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B17;
        if (x8 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B11;

    B16:

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void SetupFaceSkinnedMeshRenderer(CharacterModel characterModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x20 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void UpdateMoveEye()
    {
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;
        if (x20 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B6:
        if (x20 != 0) goto B47;
        goto B42;

    B8:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        goto B12;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B12:
        UnresolvedCall();
        if (x20 == 0) goto B42;

    B47:
        if ((w8 & (1UL << 0)) == 0) goto B49;
        if (w8 == 0) goto B50;

    B48:
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B16:
        // fcmp s1, s0
        if (ArmCondition.MI) goto B21;
        goto B21;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B48;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B20:

    B21:
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B30;
        if (x0 == 0) goto B42;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B42;
        goto B33;

    B30:
        if (x0 == 0) goto B42;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B42;

    B33:
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        // fcmp s1, #0.0
        if (ArmCondition.LE) goto B37;
        if (x0 == 0) goto B42;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B42;
        goto B40;

    B37:
        if (x0 == 0) goto B42;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B42;

    B40:
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);

    B41:
        return;

    B42:
        UnresolvedCall();
    }

    public Dictionary<string, int> get_EyeBlendShapeIndex()
    {
        return Result();
    }

    public bool get_EyeMoveEnabled()
    {
        return Result();
    }

    private void set_EyeBlendShapeIndex(Dictionary<string, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_EyeMoveEnabled(bool value)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B2;
        if ((w1 & (1UL << 0)) == 0) goto B3;

    B2:
        return;

    B3:
        TailCall(Sekai.Core.Streaming.EyeController.CleareMoveEye);
    }

}
