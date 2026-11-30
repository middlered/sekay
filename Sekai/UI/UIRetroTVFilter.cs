// Sekai.UI.UIRetroTVFilter
namespace Sekai.UI;

class UIRetroTVFilter
{
    public UIRetroTVFilter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        TailCall(UnityEngine.UI.MaskableGraphic..ctor);
    }

    private void LateUpdate()
    {
        TailCall(Sekai.UI.UIRetroTVFilter.SendParameterToMaterial);
    }

    private void LoadMaterial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B5:
        goto B8;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B7:

    B8:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnityEngine.Object.set_hideFlags(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnEnable()
    {
        UnityEngine.UI.MaskableGraphic.OnEnable(/* … */);
        UI.UIRetroTVFilter.LoadMaterial(/* … */);
        TailCall(Sekai.UI.UIRetroTVFilter.SendParameterToMaterial);
    }

    protected override void OnTransformParentChanged()
    {
        UnityEngine.UI.MaskableGraphic.OnTransformParentChanged(/* … */);
        TailCall(Sekai.UI.UIRetroTVFilter.LoadMaterial);
    }

    private void SendParameterToMaterial()
    {
        if (x0 == 0) goto B16;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #0
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #0
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #0
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #0
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #0
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Material.SetFloat);

    B16:
        UnresolvedCall();
    }

    public float get_BarrelPintch()
    {
        return Result();
    }

    public float get_BarrelStrength()
    {
        return Result();
    }

    public bool get_EnableBarrel()
    {
        return Result();
    }

    public bool get_EnableScanLine()
    {
        return Result();
    }

    public bool get_EnableScanLineTail()
    {
        return Result();
    }

    public bool get_EnableVerticalLine()
    {
        return Result();
    }

    public bool get_EnableVignet()
    {
        return Result();
    }

    public float get_ScanLineScale()
    {
        return Result();
    }

    public float get_ScanLineTail()
    {
        return Result();
    }

    public float get_ScanLineTailSpeed()
    {
        return Result();
    }

    public float get_SimulateFrameRate()
    {
        return Result();
    }

    public float get_SinNoiseOffset()
    {
        return Result();
    }

    public float get_SinNoiseScale()
    {
        return Result();
    }

    public float get_SinNoiseWidth()
    {
        return Result();
    }

    public float get_VignetFactor()
    {
        return Result();
    }

    public void set_BarrelPintch(float value)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void set_BarrelStrength(float value)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void set_EnableBarrel(bool value)
    {
        return;
    }

    public void set_EnableScanLine(bool value)
    {
        return;
    }

    public void set_EnableScanLineTail(bool value)
    {
        return;
    }

    public void set_EnableVerticalLine(bool value)
    {
        return;
    }

    public void set_EnableVignet(bool value)
    {
        return;
    }

    public void set_ScanLineScale(float value)
    {
        return;
    }

    public void set_ScanLineTail(float value)
    {
        return;
    }

    public void set_ScanLineTailSpeed(float value)
    {
        return;
    }

    public void set_SimulateFrameRate(float value)
    {
        // fcmp s0, s1
        // fcmp s0, s2
        return;
    }

    public void set_SinNoiseOffset(float value)
    {
        return;
    }

    public void set_SinNoiseScale(float value)
    {
        return;
    }

    public void set_SinNoiseWidth(float value)
    {
        return;
    }

    public void set_VignetFactor(float value)
    {
        return;
    }

}
