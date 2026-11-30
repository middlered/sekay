// Sekai.Mysekai.Data.MysekaiGraphicsConfig
namespace Sekai.Mysekai.Data;

class MysekaiGraphicsConfig
{
    public MysekaiGraphicsConfig()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public MysekaiGraphicsConfig.MaterialRenderingSettingsItem[] GetAllMaterialRenderingSettingsItem()
    {
        return Result();
    }

    public MaterialRenderingSettings GetMaterialRenderingSettings(ShaderAttribute shaderAttribute)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B18;
        if (x9 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B6:
        if (x10 == 0) goto B24;
        if (x0 == 0) goto B24;
        // cmp w10, w19
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B6;

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B12:
        if (w8 == 0) goto B22;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);

    B18:

    B19:
        return Result();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B24:
        UnresolvedCall();
    }

    public MysekaiGraphicsConfigCharacterData get_CharacterSettings()
    {
        return Result();
    }

    public MysekaiDropItemShadeSettings get_DropItemShadeSettings()
    {
        return Result();
    }

    public MysekaiGraphicsConfig.FixtureSettingsData get_FixtureSettings()
    {
        return Result();
    }

    public float get_HouseDitherEndDistance()
    {
        return Result();
    }

    public float get_HouseDitherStartDistance()
    {
        return Result();
    }

    public bool get_IsShowRenderSettingsButton()
    {
        return Result();
    }

    public MysekaiObjectShadeSettings get_MysekaiObjectShadeSettings()
    {
        return Result();
    }

    public float get_NpcDitherDistanceFallOff()
    {
        return Result();
    }

    public float get_NpcDitherDistanceFallOffInPhotoMode()
    {
        return Result();
    }

    public float get_NpcDitherStartDistanceOffset()
    {
        return Result();
    }

    public float get_NpcDitherStartDistanceOffsetInPhotoMode()
    {
        return Result();
    }

    public MysekaiGraphicsConfig.Object3DPreviewLightSettingsData get_Object3DPreviewLightSettings()
    {
        return Result();
    }

    public MysekaiGraphicsConfig.RoadSettingsData get_Road()
    {
        return Result();
    }

    public Vector3 get_SiteObjectCircleDitherPositionOffset()
    {
        return Result();
    }

    public float get_SiteObjectCircleDitherSize()
    {
        return Result();
    }

    public float get_SiteObjectDitherDistanceLength()
    {
        return Result();
    }

    public float get_SiteObjectDitherMinDistance()
    {
        return Result();
    }

    public float get_SiteObjectFarDitherAlpha()
    {
        return Result();
    }

    public float get_SiteObjectHideDistanceInPhenomenaEdit()
    {
        return Result();
    }

    public MysekaiGraphicsConfig.SiteTransitionData get_SiteTransition()
    {
        return Result();
    }

    public Color get_StencilShadowColor()
    {
        return Result();
    }

    public TreasureShadowSettingsData get_TreasureShadowSettingsData()
    {
        return Result();
    }

    public float get_TreeFixtureViewDitherDistanceLength()
    {
        return Result();
    }

    public float get_TreeFixtureViewDitherMinDistance()
    {
        return Result();
    }

    public float get_TreeFixtureViewFarDitherAlpha()
    {
        return Result();
    }

    public MysekaiGraphicsConfigTreeData get_TreeSettings()
    {
        return Result();
    }

    private void set_Road(MysekaiGraphicsConfig.RoadSettingsData value)
    {
        TailCall(Unresolved);
    }

}
