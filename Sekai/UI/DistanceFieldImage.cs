// Sekai.UI.DistanceFieldImage
namespace Sekai.UI;

class DistanceFieldImage
{
    public DistanceFieldImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.UI.Image..ctor);
    }

    protected override void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.EventSystems.UIBehaviour.Start(/* … */);
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        TailJumpIndirect(x2);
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
