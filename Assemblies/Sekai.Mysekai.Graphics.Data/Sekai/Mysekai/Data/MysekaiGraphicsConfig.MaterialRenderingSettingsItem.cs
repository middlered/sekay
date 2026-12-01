// Sekai.Mysekai.Data.MysekaiGraphicsConfig.MaterialRenderingSettingsItem
namespace Sekai.Mysekai.Data;

class MysekaiGraphicsConfig.MaterialRenderingSettingsItem
{
    public MaterialRenderingSettingsItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Data.MaterialRenderingSettings>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public ShaderAttribute get_Attribute()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_Name()
    {
        return Result();
    }

    public MaterialRenderingSettings get_Settings()
    {
        return Result();
    }

}
