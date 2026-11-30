// Sekai.Live.OverlayMask
namespace Sekai.Live;

class OverlayMask
{
    protected OverlayMask()
    {
        TailCall(UnityEngine.EventSystems.UIBehaviour..ctor);
    }

    public void MaskAllChildren()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B38;
        UnityEngine.Transform.GetEnumerator(/* … */);

    B4:
        if (x20 == 0) goto B34;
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
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (x20 == 0) goto B35;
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
        if (x0 == 0) goto B36;
        // cmp w10, w9
        if (ArmCondition.LO) goto B33;
        // cmp x8, x1
        if (ArmCondition.NE) goto B33;
        _ = UnityEngine.Component.gameObject;
        Live.OverlayMask.MaskOneGameObject(/* … */);
        goto B4;

    B23:
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);

    B31:
        if (x19 != 0) goto B39;
        return;

    B33:
        UnresolvedCall();
        goto B37;

    B34:
        UnresolvedCall();
        goto B37;

    B35:
        UnresolvedCall();
        goto B37;

    B36:
        UnresolvedCall();

    B37:

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B24;
        goto B31;

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void MaskAllManaged()
    {
        if (x20 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;

    B3:
        Live.OverlayMask.MaskOneGameObject(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B4:
        return;
    }

    public bool MaskEnabled()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        CallIndirect(x9);
        if (w0 == 0) goto B5;

    B2:
        if (w8 == 0) goto B6;
        TailCall(UnityEngine.Object.op_Inequality);

    B4:
        UnresolvedCall();
        CallIndirect(x9);
        if (w0 != 0) goto B2;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public void MaskOneGameObject(GameObject obj)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x20 == 0) goto B13;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        _ = Live.OverlayMask.maskedMaterial;
        if (x21 == 0) goto B13;
        CallIndirect(x9);
        // cmp w22, w8
        if (ArmCondition.LT) goto B10;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    protected override void OnDisable()
    {
        UnityEngine.EventSystems.UIBehaviour.OnDisable(/* … */);
        Live.OverlayMask.ResetAllChildren(/* … */);
        if (x19 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;

    B3:
        Live.OverlayMask.ResetOneGameObject(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B3;

    B4:
        return;
    }

    protected override void OnEnable()
    {
        UnityEngine.EventSystems.UIBehaviour.OnEnable(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w0 == 0) goto B11;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B7:
        Live.OverlayMask.MaskAllChildren(/* … */);
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B10:
        Live.OverlayMask.MaskOneGameObject(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B10;

    B11:
        return;
    }

    public void ResetAllChildren()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B38;
        UnityEngine.Transform.GetEnumerator(/* … */);

    B4:
        if (x19 == 0) goto B34;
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
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (x19 == 0) goto B35;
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
        if (x0 == 0) goto B36;
        // cmp w10, w9
        if (ArmCondition.LO) goto B33;
        // cmp x8, x1
        if (ArmCondition.NE) goto B33;
        _ = UnityEngine.Component.gameObject;
        Live.OverlayMask.ResetOneGameObject(/* … */);
        goto B4;

    B23:
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);

    B31:
        if (x19 != 0) goto B39;
        return;

    B33:
        UnresolvedCall();
        goto B37;

    B34:
        UnresolvedCall();
        goto B37;

    B35:
        UnresolvedCall();
        goto B37;

    B36:
        UnresolvedCall();

    B37:

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B24;
        goto B31;

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ResetAllManaged()
    {
        if (x19 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;

    B3:
        Live.OverlayMask.ResetOneGameObject(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B3;

    B4:
        return;
    }

    public void ResetOneGameObject(GameObject obj)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x19 == 0) goto B13;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B10;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void Update()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.hasChanged;
        if (w0 == 0) goto B4;
        Live.OverlayMask.UpdateTransformInfo(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_hasChanged);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void UpdateAlphaTexture()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = Live.OverlayMask.maskedMaterial;
        if (w8 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Material.SetTexture);

    B4:
        UnresolvedCall();
        _ = Live.OverlayMask.maskedMaterial;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void UpdateTransformInfo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = Live.OverlayMask.maskedMaterial;
        if (w8 == 0) goto B5;

    B2:
        _ = Live.OverlayMask.softMaskRect;
        if (x20 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        _ = Live.OverlayMask.maskedMaterial;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = Live.OverlayMask.softMaskRect;
        if (x20 == 0) goto B9;

    B6:
        UnityEngine.Material.SetVector(/* … */);
        _ = Live.OverlayMask.maskedMaterial;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.worldToLocalMatrix;
        if (x20 == 0) goto B9;
        UnityEngine.Material.SetMatrix(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private Material get_maskedMaterial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        _ = Live.OverlayMask.maskedMaterial;
        if (w8 == 0) goto B11;

    B8:
        if (x21 == 0) goto B12;

    B9:
        UnityEngine.Material.SetTexture(/* … */);
        return Result();

    B10:
        UnresolvedCall();
        _ = Live.OverlayMask.maskedMaterial;
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B12:
        UnresolvedCall();
    }

    private RectTransform get_rectTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x21 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x21 != 0) goto B2;

    B4:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private Vector4 get_softMaskRect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 != 0) goto B4;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B9;

    B4:
        _ = UnityEngine.RectTransform.rect;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B8;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B9;

    B8:
        _ = UnityEngine.RectTransform.pivot;
        return Result();

    B9:
        UnresolvedCall();
    }

}
