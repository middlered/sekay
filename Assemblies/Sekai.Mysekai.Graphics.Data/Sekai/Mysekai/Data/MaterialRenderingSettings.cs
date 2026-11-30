// Sekai.Mysekai.Data.MaterialRenderingSettings
namespace Sekai.Mysekai.Data;

class MaterialRenderingSettings
{
    public MaterialRenderingSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.Data.PassRenderingSettings>(/* … */);
        if (x20 == 0) goto B7;
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B9;

    B5:
        if (w8 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    public PassRenderingSettings[] get_PassRenderSettingArray()
    {
        return Result();
    }

    public MaterialRenderQueueSettings get_RenderQueueSettings()
    {
        return Result();
    }

    public ShaderAttribute get_ShaderAttribute()
    {
        return Result();
    }

    public void set_ShaderAttribute(ShaderAttribute value)
    {
        return;
    }

}
