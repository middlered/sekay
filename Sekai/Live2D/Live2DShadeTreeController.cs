// Sekai.Live2D.Live2DShadeTreeController
namespace Sekai.Live2D;

class Live2DShadeTreeController
{
    public Live2DShadeTreeController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailJumpIndirect(x2);
    }

    public override void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.Destroy(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        return;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        goto B3;

    B8:
        UnresolvedCall();
    }

    public void SetMaskOffset(Vector2 offset)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Material.SetTextureOffset);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public override void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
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
        if (w0 == 0) goto B3;

    B6:
        UnityEngine.Resources.Load<object>(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x21 == 0) goto B20;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 == 0) goto B20;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Material.SetFloat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B16:
        if (x20 == 0) goto B20;

    B17:
        UnityEngine.Material.SetFloat(/* … */);
        return;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        if (x20 != 0) goto B17;

    B20:
        UnresolvedCall();
    }

    private void Update()
    {
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        // cmp w0, #0x4e2
        if (ArmCondition.LE) goto B2;
        return;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        if (x20 == 0) goto B8;

    B5:
        TailCall(UnityEngine.Material.SetFloat);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B8:
        UnresolvedCall();
    }

    private void UpdateParam()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Material.SetFloat);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public float get_BaseWeight()
    {
        return Result();
    }

    public void set_BaseWeight(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Material.SetFloat);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
