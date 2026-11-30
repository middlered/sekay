// Sekai.Mysekai.Data.SiteEnvironmentConfig
namespace Sekai.Mysekai.Data;

class SiteEnvironmentConfig
{
    public SiteEnvironmentConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        CallConstructor<Mysekai.Data.LightSettingsData>(/* … */);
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public GlobalCloudSettings GetCloudSettings()
    {
        return Result();
    }

    public GlobalCharacterSettingsData GetGlobalCharacterSettings()
    {
        return Result();
    }

    public GlobalFixtureSettingsData GetGlobalFixtureSettings()
    {
        return Result();
    }

    public LightSettingsData GetLightSettings()
    {
        return Result();
    }

    public void ResetGridDirtyFlag()
    {
        return;
    }

    public void SetGridDirtyFlag()
    {
        return;
    }

    public string get_Description()
    {
        return Result();
    }

    public MysekaiPhenomenaEmissionType get_EmissionType()
    {
        return Result();
    }

    public string get_GridColorKey()
    {
        return Result();
    }

    public bool get_IsGridDirty()
    {
        return Result();
    }

    public MysekaiRendererType get_RendererType()
    {
        return Result();
    }

    public GlobalWindSettingsData get_WindSettingsData()
    {
        return Result();
    }

    public void set_GridColorKey(string value)
    {
        TailCall(Unresolved);
    }

    private void set_IsGridDirty(bool value)
    {
        return;
    }

}
