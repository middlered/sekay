// Sekai.UI.DistanceFieldRawImage
namespace Sekai.UI;

class DistanceFieldRawImage
{
    public DistanceFieldRawImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        TailCall(Sekai.UI.CustomRawImage..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.EventSystems.UIBehaviour.Awake(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Destroy(/* … */);

    B8:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    protected override void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.UI.Graphic.OnDestroy(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Destroy(/* … */);

    B9:
        TailCall(Unresolved);
    }

    private void Update()
    {
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        UnityEngine.Material.SetColor(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        UnityEngine.Material.SetFloat(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        UnityEngine.Material.SetFloat(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        UnityEngine.Material.SetFloat(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Material.SetFloat);

    B6:
        UnresolvedCall();
    }

    public float get_FaceDilate()
    {
        return Result();
    }

    public Color get_OutlineColor()
    {
        return Result();
    }

    public float get_OutlineFillRatio()
    {
        return Result();
    }

    public float get_OutlineSoftness()
    {
        return Result();
    }

    public float get_Sharpness()
    {
        return Result();
    }

    public void set_FaceDilate(float value)
    {
        return;
    }

    public void set_OutlineColor(Color value)
    {
        return;
    }

    public void set_OutlineFillRatio(float value)
    {
        return;
    }

    public void set_OutlineSoftness(float value)
    {
        return;
    }

    public void set_Sharpness(float value)
    {
        return;
    }

}
