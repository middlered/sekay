// Sekai.Mysekai.Data.LightSettingsData
namespace Sekai.Mysekai.Data;

class LightSettingsData
{
    public LightSettingsData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public Vector3 GetLightDirection(bool isHomeSite)
    {
        if (x8 == 0) goto B5;
        // cmp w9, #1
        if (ArmCondition.NE) goto B3;
        // cmp w1, #0
        goto B4;

    B3:

    B4:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public Color get_CharacterBodyShadeColor()
    {
        return Result();
    }

    public Color get_CharacterDirectionalLightColor()
    {
        return Result();
    }

    public Color get_CharacterSkinShadeColor()
    {
        return Result();
    }

    public Color get_DropShadowColor1()
    {
        return Result();
    }

    public Color get_DropShadowColor2()
    {
        return Result();
    }

    public float get_DropShadowEdgeSmoothness()
    {
        return Result();
    }

    public Color get_PhenomenaDirectionalLightColor()
    {
        return Result();
    }

    public Color get_PhenomenaShadeColor()
    {
        return Result();
    }

}
