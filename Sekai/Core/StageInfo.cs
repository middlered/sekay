// Sekai.Core.StageInfo
namespace Sekai.Core;

class StageInfo
{
    public StageInfo(int id = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public StageInfo(int id, bool overrideTexture, PenlightInfo penlightInfo, StageDecorationInfo[] stageDecorationInfos, bool enableLensFlare, bool enableWaterCaustics, bool enableHeightFog, bool enablePlanarReflection, bool enablePlanarReflectionSorting, bool enableEffectDistortion, bool inheritStage, int[] additionalOverrideTextureMusicVideoIds, bool overrideAdditionalStageTexture, StageDecorationInfo[] additionalStageDecorationInfos, bool skipBaseStageLoad = false)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public int[] get_AdditionalOverrideTextureMusicVideoIds()
    {
        return Result();
    }

    public StageDecorationInfo[] get_AdditionalStageDecorationInfos()
    {
        return Result();
    }

    public bool get_EnableEffectDistortion()
    {
        return Result();
    }

    public bool get_EnableHeightFog()
    {
        return Result();
    }

    public bool get_EnableLensFlare()
    {
        return Result();
    }

    public bool get_EnablePlanarReflection()
    {
        return Result();
    }

    public bool get_EnablePlanarReflectionSorting()
    {
        return Result();
    }

    public bool get_EnableWaterCaustics()
    {
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public bool get_InheritStage()
    {
        return Result();
    }

    public bool get_OverrideAdditionalStageTexture()
    {
        return Result();
    }

    public bool get_OverrideTexture()
    {
        return Result();
    }

    public PenlightInfo get_PenlightInfo()
    {
        return Result();
    }

    public bool get_SkipBaseStageLoad()
    {
        return Result();
    }

    public StageDecorationInfo[] get_StageDecorationInfos()
    {
        return Result();
    }

    public void set_AdditionalOverrideTextureMusicVideoIds(int[] value)
    {
        TailCall(Unresolved);
    }

    public void set_AdditionalStageDecorationInfos(StageDecorationInfo[] value)
    {
        TailCall(Unresolved);
    }

    public void set_OverrideAdditionalStageTexture(bool value)
    {
        return;
    }

}
