// Sekai.Core.CharacterShadowController
namespace Sekai.Core;

class CharacterShadowController
{
    static CharacterShadowController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B6;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B6;
        UnresolvedCall();
        TailCall(Unresolved);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public CharacterShadowController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public static void ClearShadowMeshAndMaterial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        Core.CharacterCrossShadow.ClearMeshAndMaterial(/* … */);
        if (w8 == 0) goto B9;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B4:
        if (w8 == 0) goto B11;

    B5:
        if (w8 == 0) goto B12;

    B6:
        TailCall(UnityEngine.Object.DestroyImmediate);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        Core.CharacterCrossShadow.ClearMeshAndMaterial(/* … */);
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DestroyImmediate);
    }

    public static CharacterShadowController Create(CharacterModel characterModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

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
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x19 == 0) goto B15;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B15;
        UnityEngine.Transform.SetParent(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Transform.set_localPosition(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Transform.set_localRotation(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B15;
        Core.CharacterShadowController.Setup(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    private T CreateShadow<T>(Transform targetBoneTransform, Transform allowBoneRoot, CharacterModel characterModel)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B2:
        if (w8 != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x23 == 0) goto B11;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.SetParent(/* … */);
        Core.CharacterShadowBase.Setup(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        goto B3;

    B11:
        UnresolvedCall();
    }

    private void OnBeginRendering(ScriptableRenderContext context, Camera[] cameras)
    {
        // cmp w8, w9
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        // cmp w8, #0
        TailCall(Sekai.Core.CharacterShadowController.SetEnableDirectionalShadow);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Rendering.RenderPipelineManager.remove_beginFrameRendering);
    }

    public void ReSetup(CharacterModel characterModel)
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x28 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        // cmp w22, #1
        if (ArmCondition.LT) goto B33;
        goto B13;

    B12:
        // cmp x27, x21
        if (ArmCondition.EQ) goto B33;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B36;
        // cmp x27, x9
        if (ArmCondition.HS) goto B37;
        Core.CharacterShadowController.SearchBone(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        goto B21;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B21:
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B36;
        _ = UnityEngine.Object.name;
        if (x23 == 0) goto B36;
        UnityEngine.Transform.Find(/* … */);
        _ = UnityEngine.Component.transform;
        if (x23 == 0) goto B36;
        UnityEngine.Transform.SetParent(/* … */);
        Core.CharacterShadowController.SetupShadow<object>(/* … */);
        if (x25 == 0) goto B36;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B27:
        // cmp x27, x8
        if (ArmCondition.HS) goto B37;
        UnresolvedCall();
        Core.CharacterShadowController.SetupShadow<object>(/* … */);
        if (x24 == 0) goto B36;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B31:
        // cmp x27, x8
        if (ArmCondition.HS) goto B37;
        UnresolvedCall();
        goto B12;

    B33:
        Core.CharacterShadowController.SetEnableDirectionalShadow(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        TailCall(UnityEngine.Rendering.RenderPipelineManager.add_beginFrameRendering);

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RequestEnableDirectionalShadow(bool enable)
    {
        return;
    }

    private static Transform SearchBone(Transform parent, string targetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B45;
        UnityEngine.Transform.GetEnumerator(/* … */);

    B4:
        if (x20 == 0) goto B41;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x20 == 0) goto B42;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if (x0 == 0) goto B43;
        // cmp w10, w9
        if (ArmCondition.LO) goto B40;
        // cmp x8, x1
        if (ArmCondition.NE) goto B40;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        Core.CharacterShadowController.SearchBone(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B28:
        goto B30;

    B29:

    B30:
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);

    B38:
        if (x19 != 0) goto B46;
        return Result();

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B31;
        goto B38;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetDirectionalShadowData(float width, float height, bool isAdjustShadow, Color color, bool isAdjustShadowAlpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B7;

    B5:
        Core.CharacterDirectionalShadow.SetPropertyData(/* … */);

    B6:
        // cmp x23, x8
        if (ArmCondition.GE) goto B13;

    B7:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B11:
        if (x21 != 0) goto B5;

    B12:
        UnresolvedCall();

    B13:
        return;
    }

    public void SetDirectionalShadowMaterial(Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B7;

    B5:
        Core.CharacterDirectionalShadow.SetMaterial(/* … */);

    B6:
        // cmp x22, x8
        if (ArmCondition.GE) goto B13;

    B7:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B11:
        if (x20 != 0) goto B5;

    B12:
        UnresolvedCall();

    B13:
        return;
    }

    public void SetDrawEnable(bool enable)
    {
        if (w8 == 0) goto B8;
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B4:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.Renderer.set_enabled(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B4;
        goto B14;

    B8:
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B11:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.Renderer.set_enabled(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B11;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void SetEnableDirectionalShadow(bool enableDirectionalShadow)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B33;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B33;

    B6:
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;
        goto B9;

    B8:
        // cmp x26, x24
        if (ArmCondition.EQ) goto B32;

    B9:
        if (x8 == 0) goto B33;
        // cmp x24, x9
        if (ArmCondition.HS) goto B34;
        if (x9 == 0) goto B33;
        // cmp x24, x10
        if (ArmCondition.HS) goto B34;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B22;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B17:
        if (x23 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.NE) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);

    B22:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        goto B26;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B26:
        if (x23 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B8;
        if (x22 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B8;

    B32:
        return;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
    }

    public void SetTargetLight(Transform targetLight)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private void Setup(CharacterModel characterModel)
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
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B39;
        _ = UnityEngine.Component.transform;
        // cmp w23, #1
        if (ArmCondition.LT) goto B36;
        goto B13;

    B12:
        // cmp x28, x22
        if (ArmCondition.EQ) goto B36;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B39;
        // cmp x28, x9
        if (ArmCondition.HS) goto B40;
        Core.CharacterShadowController.SearchBone(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        goto B21;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B21:
        if (x23 == 0) goto B39;
        _ = UnityEngine.Object.name;
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x24 == 0) goto B39;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x24 == 0) goto B39;
        UnityEngine.Transform.SetParent(/* … */);
        Core.CharacterShadowController.CreateShadow<object>(/* … */);
        if (x27 == 0) goto B39;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B27:
        // cmp x28, x8
        if (ArmCondition.HS) goto B40;
        UnresolvedCall();
        Core.CharacterShadowController.CreateShadow<object>(/* … */);
        if (x25 == 0) goto B39;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B31:
        // cmp x28, x8
        if (ArmCondition.HS) goto B40;
        UnresolvedCall();
        if (x8 == 0) goto B39;
        // cmp x28, x9
        if (ArmCondition.HS) goto B40;
        _ = UnityEngine.Transform.position;
        if (x24 == 0) goto B39;
        goto B12;

    B36:
        Core.CharacterShadowController.SetEnableDirectionalShadow(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        TailCall(UnityEngine.Rendering.RenderPipelineManager.add_beginFrameRendering);

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    private T SetupShadow<T>(Transform targetBoneTransform, Transform allowBoneRoot, CharacterModel characterModel)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B5;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B5;
        Core.CharacterShadowBase.ReSetup(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public void UpdateShadowDitherAlpha(float ditherAlpha)
    {
        if (x8 != 0) goto B2;
        if (x8 == 0) goto B3;

    B2:

    B3:
        return;
    }

    public float get_FadeAlpha()
    {
        return Result();
    }

    public void set_FadeAlpha(float value)
    {
        return;
    }

}
