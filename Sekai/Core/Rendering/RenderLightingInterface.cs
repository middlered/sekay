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
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        Core.Rendering.RenderCharacterRimLight.Reset(/* … */);
        if (x8 == 0) goto B18;

    B22:
        // cmp w21, w9
        if (ArmCondition.GE) goto B29;
        if (x20 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.set_position(/* … */);
        if (x8 != 0) goto B22;
        goto B18;

    B29:
        if (x8 == 0) goto B18;

    B30:
        // cmp w20, w9
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B18;
        Core.Rendering.RenderCharacterAmbientLight.Reset(/* … */);
        if (x8 != 0) goto B30;

    B18:
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B18;
        if (x19 == 0) goto B18;
        UnresolvedCall();
        return;
    }

    public void ResetRate(float rate)
    {
        if (x0 == 0) goto B18;
        Core.Rendering.RenderGlobalSettings.ResetRate(/* … */);
        if (x8 == 0) goto B18;
        // fcmp s8, s0
        // fcmp s8, #0.0
        if (x0 == 0) goto B18;
        Core.Rendering.RenderCharacterRimLight.ResetRate(/* … */);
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

    B30:
        // cmp w20, w9
        if (ArmCondition.GE) goto B16;
        if (x0 == 0) goto B18;
        Core.Rendering.RenderCharacterAmbientLight.ResetRate(/* … */);
        if (x8 != 0) goto B30;

    B18:
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B18;
        return;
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
        if (x9 == 0) goto B17;
        if (x9 == 0) goto B17;
        if (x0 == 0) goto B17;
        Core.Rendering.RenderCharacterRimLight.SetSwitchPreParameter(/* … */);
        if (x8 == 0) goto B17;

    B28:
        // cmp w21, w9
        if (ArmCondition.GE) goto B29;
        if (x20 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.position;
        if (x8 != 0) goto B28;
        goto B17;

    B29:
        if (x8 == 0) goto B17;

    B30:
        // cmp w20, w9
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B17;
        Core.Rendering.RenderCharacterAmbientLight.SetSwitchPreParameter(/* … */);
        if (x8 != 0) goto B30;

    B17:
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B17;
        return;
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
