// Sekai.Core.Streaming.EasyColorMixer
namespace Sekai.Core.Streaming;

class EasyColorMixer
{
    public EasyColorMixer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Core.Streaming.EasyColorData>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void AddColorData(EasyColorData easyColorData, EasyColorClip.EasyColorOffsetData offsetData, float weight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B56;
        if (x22 == 0) goto B56;
        if (x20 == 0) goto B56;
        if (x8 == 0) goto B56;
        Core.Streaming.EasyColorMixer.GetFogColor(/* … */);
        if (x8 == 0) goto B56;
        if (x22 == 0) goto B56;
        if (x8 == 0) goto B56;
        Core.Streaming.EasyColorMixer.GetHeightFogColor(/* … */);
        if (x8 == 0) goto B56;
        if (x9 == 0) goto B56;
        if (x10 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x9 == 0) goto B56;
        if (x19 == 0) goto B56;
        if (x8 == 0) goto B56;

    B17:
        // cmp w22, w9
        if (ArmCondition.GE) goto B48;
        if (x8 == 0) goto B56;
        if (x23 == 0) goto B56;
        // cmp w9, w22
        if (ArmCondition.GT) goto B22;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B56;

    B22:
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B56;
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if (x8 != 0) goto B17;
        goto B56;

    B48:
        if (x8 == 0) goto B56;
        if (x9 == 0) goto B56;
        if (x10 == 0) goto B56;
        if (x9 == 0) goto B56;
        if (x10 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x9 == 0) goto B56;
        return;

    B56:
        UnresolvedCall();
    }

    private void ApplyCharacterAmbientLightData(EasyColorData easyColorData)
    {
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x1 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    private void ApplyCharacterRimLightData(EasyColorData easyColorData)
    {
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x1 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    private void ApplyColorData(EasyColorData firstClipData)
    {
        if (w8 == 0) goto B7;
        Core.Streaming.EasyColorMixer.ApplyGlobalSettings(/* … */);
        if (w8 == 0) goto B8;

    B2:
        Core.Streaming.EasyColorMixer.ApplyStageAmbientLightData(/* … */);
        if (w8 == 0) goto B9;

    B3:
        Core.Streaming.EasyColorMixer.ApplyStagePointLightData(/* … */);
        if (w8 == 0) goto B10;

    B4:
        Core.Streaming.EasyColorMixer.ApplyFlareLightData(/* … */);
        if (w8 == 0) goto B11;

    B5:
        Core.Streaming.EasyColorMixer.ApplyCharacterAmbientLightData(/* … */);
        if (w8 == 0) goto B12;

    B6:
        TailCall(Sekai.Core.Streaming.EasyColorMixer.ApplyCharacterRimLightData);

    B7:
        Core.Streaming.EasyColorMixer.ApplyGlobalSettings(/* … */);
        if (w8 != 0) goto B2;

    B8:
        Core.Streaming.EasyColorMixer.ApplyStageAmbientLightData(/* … */);
        if (w8 != 0) goto B3;

    B9:
        Core.Streaming.EasyColorMixer.ApplyStagePointLightData(/* … */);
        if (w8 != 0) goto B4;

    B10:
        Core.Streaming.EasyColorMixer.ApplyFlareLightData(/* … */);
        if (w8 != 0) goto B5;

    B11:
        Core.Streaming.EasyColorMixer.ApplyCharacterAmbientLightData(/* … */);
        if (w8 != 0) goto B6;

    B12:
        TailCall(Sekai.Core.Streaming.EasyColorMixer.ApplyCharacterRimLightData);
    }

    private void ApplyFlareLightData(EasyColorData easyColorData)
    {
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x1 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    private void ApplyGlobalSettings(EasyColorData easyColorData)
    {
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x1 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        return;

    B22:
        UnresolvedCall();
    }

    private void ApplyStageAmbientLightData(EasyColorData easyColorData)
    {
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x1 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    private void ApplyStagePointLightData(EasyColorData easyColorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B43;
        if (x8 == 0) goto B43;
        goto B41;

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 == 0) goto B8;

    B6:
        UnityEngine.Debug.LogError(/* … */);
        if (x8 != 0) goto B41;
        goto B43;

    B8:
        UnresolvedCall();
        goto B6;

    B9:
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        // cmp w21, w8
        if (ArmCondition.GE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B43;
        if (x22 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B43;
        if (x22 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B43;
        if (x22 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B43;
        if (x22 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B43;
        if (x22 == 0) goto B43;
        if (x8 == 0) goto B43;

    B41:
        // cmp w21, w8
        if (ArmCondition.LT) goto B9;
        return;

    B43:
        UnresolvedCall();
    }

    private void ClearColorData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B11;

    B10:

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B28;
        if (w8 != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (x19 == 0) goto B29;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private Color GetFogColor(EasyColorData easyColorData, EasyColorClip.EasyColorOffsetData offsetData)
    {
        if (x1 == 0) goto B27;
        if (x8 == 0) goto B27;
        // fcmp s3, s4
        // fcmp s0, s2
        // fcmp s5, s2
        // fcmp s1, #0.0
        if (ArmCondition.NE) goto B4;
        goto B6;

    B4:
        // fcmp s1, s3
        // fcmp s1, s2
        // fcmp s10, #0.0
        if (ArmCondition.PL) goto B6;

    B6:
        if (x2 == 0) goto B27;
        // fcmp s1, #0.0
        if (ArmCondition.PL) goto B9;
        goto B12;

    B9:
        // fcmp s1, s9
        if (ArmCondition.LE) goto B11;
        goto B12;

    B11:

    B12:
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s11, #0.0
        if (ArmCondition.NE) goto B16;

    B14:

    B15:
        return Result();

    B16:
        if (w8 == 0) goto B21;
        if (w8 == 0) goto B22;

    B18:
        // fcmp s0, s1
        // cmp w8, #4
        if (ArmCondition.HI) goto B23;
        TailJumpIndirect(x10);
        goto B15;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B22:
        UnresolvedCall();
        goto B18;

    B23:
        goto B15;
        goto B15;
        goto B14;
        goto B14;

    B27:
        UnresolvedCall();
    }

    private Color GetHeightFogColor(EasyColorData easyColorData, EasyColorClip.EasyColorOffsetData offsetData)
    {
        if (x1 == 0) goto B27;
        if (x8 == 0) goto B27;
        // fcmp s3, s4
        // fcmp s0, s2
        // fcmp s5, s2
        // fcmp s1, #0.0
        if (ArmCondition.NE) goto B4;
        goto B6;

    B4:
        // fcmp s1, s3
        // fcmp s1, s2
        // fcmp s10, #0.0
        if (ArmCondition.PL) goto B6;

    B6:
        if (x2 == 0) goto B27;
        // fcmp s1, #0.0
        if (ArmCondition.PL) goto B9;
        goto B12;

    B9:
        // fcmp s1, s9
        if (ArmCondition.LE) goto B11;
        goto B12;

    B11:

    B12:
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s11, #0.0
        if (ArmCondition.NE) goto B16;

    B14:

    B15:
        return Result();

    B16:
        if (w8 == 0) goto B21;
        if (w8 == 0) goto B22;

    B18:
        // fcmp s0, s1
        // cmp w8, #4
        if (ArmCondition.HI) goto B23;
        TailJumpIndirect(x10);
        goto B15;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B22:
        UnresolvedCall();
        goto B18;

    B23:
        goto B15;
        goto B15;
        goto B14;
        goto B14;

    B27:
        UnresolvedCall();
    }

    private void HSVToRGB(float h, float s, float v, out float r, out float g, out float b)
    {
        // fcmp s1, #0.0
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        if (w8 == 0) goto B8;
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        // fcmp s0, s1
        // cmp w8, #4
        if (ArmCondition.HI) goto B10;
        TailJumpIndirect(x10);
        goto B12;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B5;
        goto B4;

    B10:
        return;

    B12:
        return;
        return;
        goto B16;

    B16:
        return;
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B27;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B6:
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (w9 == 0) goto B30;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B13;
        // cmp w12, w11
        if (ArmCondition.LO) goto B13;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B28;

    B13:
        Core.Streaming.EasyColorMixer.ClearColorData(/* … */);
        if (x8 == 0) goto B29;

    B14:
        goto B16;

    B15:
        if (x8 == 0) goto B29;

    B16:
        // cmp w23, w8
        if (ArmCondition.GE) goto B22;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B15;
        UnityEngine.Playables.PlayableExtensions.GetInput<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Playables.ScriptPlayable<object>.op_Explicit(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x24 == 0) goto B29;
        Core.Streaming.EasyColorMixer.AddColorData(/* … */);
        goto B15;

    B22:
        if (w26 == 0) goto B25;
        if (x8 == 0) goto B29;
        Core.Streaming.EasyColorMixer.ApplyColorData(/* … */);
        goto B27;

    B25:
        if (x8 == 0) goto B29;

    B27:
        return;

    B28:
        Core.Streaming.EasyColorMixer.ClearColorData(/* … */);
        if (x8 != 0) goto B14;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    private void RGBToHSV(float r, float g, float b, out float h, out float s, out float v)
    {
        // fcmp s1, s2
        // fcmp s3, s0
        // fcmp s4, s0
        // fcmp s3, #0.0
        if (ArmCondition.NE) goto B2;
        goto B4;

    B2:
        // fcmp s3, s1
        // fcmp s3, s0
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B5;

    B4:

    B5:
        return;
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public EasyColorController get_EasyColorController()
    {
        return Result();
    }

    public bool get_IsUseFirstClipCharacterAmbientLight()
    {
        return Result();
    }

    public bool get_IsUseFirstClipCharacterRimLight()
    {
        return Result();
    }

    public bool get_IsUseFirstClipFlareLight()
    {
        return Result();
    }

    public bool get_IsUseFirstClipGlobalSettings()
    {
        return Result();
    }

    public bool get_IsUseFirstClipStageAmbientLight()
    {
        return Result();
    }

    public bool get_IsUseFirstClipStagePointLight()
    {
        return Result();
    }

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

    public void set_EasyColorController(EasyColorController value)
    {
        TailCall(Unresolved);
    }

    public void set_IsUseFirstClipCharacterAmbientLight(bool value)
    {
        return;
    }

    public void set_IsUseFirstClipCharacterRimLight(bool value)
    {
        return;
    }

    public void set_IsUseFirstClipFlareLight(bool value)
    {
        return;
    }

    public void set_IsUseFirstClipGlobalSettings(bool value)
    {
        return;
    }

    public void set_IsUseFirstClipStageAmbientLight(bool value)
    {
        return;
    }

    public void set_IsUseFirstClipStagePointLight(bool value)
    {
        return;
    }

}
