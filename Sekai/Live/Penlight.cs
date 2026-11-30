// Sekai.Live.Penlight
namespace Sekai.Live;

class Penlight
{
    public Penlight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #3
        if (ArmCondition.HI) goto B10;
        TailJumpIndirect(x10);
        goto B9;
        goto B9;
        goto B9;

    B9:
        Live.Penlight.SetMotion(/* … */);

    B10:
        _ = UnityEngine.Time.deltaTime;
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x19 == 0) goto B15;
        TailCall(UnityEngine.Material.SetFloat);

    B15:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        _ = UnityEngine.Renderer.sharedMaterial;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnityEngine.Renderer.set_material(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;

    B15:
        return;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B17:
        Live.Penlight.SetMotion(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public void SetColor(float offsetX)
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
        if (x0 == 0) goto B9;
        UnityEngine.Material.set_mainTextureOffset(/* … */);
        if (x0 == 0) goto B9;
        Live.PenlightAnimation.CreateTexture(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public void SetMotion(PenlightAnimation motion)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B17;
        Live.PenlightAnimation.CreateTexture(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B17;
        UnityEngine.Material.SetTexture(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.Material.SetFloat);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

}
