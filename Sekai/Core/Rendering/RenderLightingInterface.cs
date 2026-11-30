// Sekai.Core.Rendering.RenderLightingInterface
namespace Sekai.Core.Rendering;

class RenderLightingInterface
{
    public RenderLightingInterface()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public static RenderLightingInterface Create(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.position;
        return Result();

    B6:
        UnresolvedCall();
    }

    public void Reset()
    {
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        Core.Rendering.RenderStageAmbientLight.Reset(/* … */);
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;

    B5:
        // cmp w20, w9
        if (ArmCondition.GE) goto B9;
        if (x0 == 0) goto B18;
        Core.Rendering.RenderStagePointLight.Reset(/* … */);
        if (x8 != 0) goto B5;
        goto B18;

    B9:
        if (x9 == 0) goto B18;

    B11:
        // cmp w8, w10
        if (ArmCondition.GE) goto B15;
        if (x9 == 0) goto B18;
        if (x9 != 0) goto B11;
        goto B18;

    B15:
        if (x8 == 0) goto B18;
        if (x19 == 0) goto B18;
        UnresolvedCall();
        return;

    B18:
        UnresolvedCall();
    }

    public void ResetRate(float rate)
    {
        if (x0 == 0) goto B18;
        Core.Rendering.RenderGlobalSettings.ResetRate(/* … */);
        if (x0 == 0) goto B18;
        Core.Rendering.RenderStageAmbientLight.ResetRate(/* … */);
        if (x8 == 0) goto B18;
        // fcmp s8, s0
        // fcmp s8, #0.0
        if (x8 == 0) goto B18;

    B5:
        // cmp w20, w9
        if (ArmCondition.GE) goto B9;
        if (x0 == 0) goto B18;
        Core.Rendering.RenderStagePointLight.ResetRate(/* … */);
        if (x8 != 0) goto B5;
        goto B18;

    B9:
        if (x8 == 0) goto B18;
        // cmp w10, #1
        if (ArmCondition.LT) goto B16;
        goto B13;

    B12:
        // cmp w10, w9
        if (ArmCondition.EQ) goto B16;

    B13:
        if (x11 == 0) goto B18;
        // fcmp s8, #0.0
        if (ArmCondition.HI) goto B12;
        goto B12;

    B16:
        if (x8 == 0) goto B18;
        return;

    B18:
        UnresolvedCall();
    }

    public void SetFlareLightPosition(Vector3 position)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_position);

    B3:
        UnresolvedCall();
    }

    public void SetSwitchPreParameter()
    {
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        Core.Rendering.RenderStageAmbientLight.SetSwitchPreParameter(/* … */);
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;

    B5:
        // cmp w20, w9
        if (ArmCondition.GE) goto B9;
        if (x0 == 0) goto B17;
        Core.Rendering.RenderStagePointLight.SetSwitchPreParameter(/* … */);
        if (x8 != 0) goto B5;
        goto B17;

    B9:
        if (x10 == 0) goto B17;

    B11:
        // cmp w8, w11
        if (ArmCondition.GE) goto B15;
        if (x10 == 0) goto B17;
        if (x10 != 0) goto B11;
        goto B17;

    B15:
        if (x8 == 0) goto B17;
        return;

    B17:
        UnresolvedCall();
    }

    public void SetSwitchRate(float rate)
    {
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x10 == 0) goto B15;
        if (ArmCondition.NE) goto B6;

    B8:
        if (x9 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B11:
        if (x10 == 0) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        if (x8 == 0) goto B15;
        return;

    B15:
        UnresolvedCall();
    }

    public RenderCharacterAmbientLight[] get_CharacterAmbientLights()
    {
        return Result();
    }

    public RenderCharacterRimLight get_CharacterRimLight()
    {
        return Result();
    }

    public RenderColorLUT get_ColorLUT()
    {
        return Result();
    }

    public RenderFlareLight get_FlareLight()
    {
        return Result();
    }

    public RenderGlobalSettings get_GlobalSettings()
    {
        return Result();
    }

    public RenderStageAmbientLight get_StageAmbientLight()
    {
        return Result();
    }

    public RenderStagePointLight[] get_StagePointLights()
    {
        return Result();
    }

    public void set_CharacterAmbientLights(RenderCharacterAmbientLight[] value)
    {
        TailCall(Unresolved);
    }

    public void set_CharacterRimLight(RenderCharacterRimLight value)
    {
        TailCall(Unresolved);
    }

    public void set_ColorLUT(RenderColorLUT value)
    {
        TailCall(Unresolved);
    }

    public void set_FlareLight(RenderFlareLight value)
    {
        TailCall(Unresolved);
    }

    public void set_GlobalSettings(RenderGlobalSettings value)
    {
        TailCall(Unresolved);
    }

    public void set_StageAmbientLight(RenderStageAmbientLight value)
    {
        TailCall(Unresolved);
    }

    public void set_StagePointLights(RenderStagePointLight[] value)
    {
        TailCall(Unresolved);
    }

}
