// Sekai.Mysekai.Data.PassRenderingSettings
namespace Sekai.Mysekai.Data;

class PassRenderingSettings
{
    public PassRenderingSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public PassBlendSettings get_BlendSettings()
    {
        return Result();
    }

    public int get_ColorMask()
    {
        return Result();
    }

    public PassDepthSettings get_DepthSettings()
    {
        return Result();
    }

    public string get_Name()
    {
        return Result();
    }

    public PassStencilSettings get_StencilSettings()
    {
        return Result();
    }

    public void set_BlendSettings(PassBlendSettings value)
    {
        TailCall(Unresolved);
    }

    public void set_ColorMask(int value)
    {
        return;
    }

    public void set_DepthSettings(PassDepthSettings value)
    {
        TailCall(Unresolved);
    }

    public void set_StencilSettings(PassStencilSettings value)
    {
        TailCall(Unresolved);
    }

}
