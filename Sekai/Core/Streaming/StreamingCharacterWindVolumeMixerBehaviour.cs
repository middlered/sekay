// Sekai.Core.Streaming.StreamingCharacterWindVolumeMixerBehaviour
namespace Sekai.Core.Streaming;

class StreamingCharacterWindVolumeMixerBehaviour
{
    public StreamingCharacterWindVolumeMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void ApplyBlendedParams(Playable playable, float totalWeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B21;
        goto B5;

    B4:
        // cmp x28, x22
        if (ArmCondition.EQ) goto B22;

    B5:
        if (x8 == 0) goto B34;
        // cmp x22, x8
        if (ArmCondition.GE) goto B22;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B4;
        if (x8 == 0) goto B34;
        // cmp x22, x9
        if (ArmCondition.HS) goto B35;
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B13;
        // cmp w12, w11
        if (ArmCondition.HS) goto B19;

    B13:
        if (w8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x23 == 0) goto B34;
        // fcmp s6, s15
        if (ArmCondition.LE) goto B4;
        goto B4;

    B19:
        // cmp x10, x9
        if (w8 != 0) goto B15;
        goto B14;

    B21:

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;
        if (x8 == 0) goto B34;

    B27:
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;
        goto B33;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B31:
        if (x8 == 0) goto B34;

    B33:
        return;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    private StreamingCharacterWindVolumeProvider CreateProvider(SpringManager springManager)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B6:
        if (x0 == 0) goto B27;
        UnityEngine.Component.GetComponents<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B12;

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B24;

    B11:
        // cmp x24, x8
        if (ArmCondition.GE) goto B20;

    B12:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        goto B16;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B16:
        // cmp x24, x8
        if (ArmCondition.HS) goto B28;
        if (x8 == 0) goto B27;
        if (w8 != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B20:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B27;
        Core.Streaming.StreamingCharacterWindVolumeProvider.SetSpringManager(/* … */);
        return Result();

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B25:
        return Result();

    B26:
        return Result();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    private void DestroyProvider(ref StreamingCharacterWindVolumeProvider provider)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B6:
        if (x20 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B15;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B13:
        if (x8 == 0) goto B19;

    B15:
        Core.Streaming.StreamingCharacterWindVolumeProvider.SetSpringManager(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.Destroy(/* … */);

    B18:
        TailCall(Unresolved);

    B19:
        UnresolvedCall();
    }

    public void Initialize(Func<CharacterModel> characterModelGetter, TimelineClip[] clips, string trackName)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void OnGraphStart(Playable playable)
    {
        return;
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        Core.Streaming.StreamingCharacterWindVolumeMixerBehaviour.DestroyProvider(/* … */);
        Core.Streaming.StreamingCharacterWindVolumeMixerBehaviour.DestroyProvider(/* … */);
        TailCall(Unresolved);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B6;
        goto B21;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B21;

    B6:
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B19;

    B10:
        if (x8 == 0) goto B32;
        // cmp w23, w8
        if (ArmCondition.GE) goto B13;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w22, w23
        if (ArmCondition.NE) goto B10;

    B13:
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B19;
        if (w9 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B16:
        Core.Streaming.StreamingCharacterWindVolumeMixerBehaviour.ResolveCharacterModel(/* … */);
        if (w9 != 0) goto B24;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        goto B25;

    B19:

    B20:
        Core.Streaming.StreamingCharacterWindVolumeMixerBehaviour.SetActiveProviders(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B23:
        if (w9 == 0) goto B17;

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B31;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B31:
        Core.Streaming.StreamingCharacterWindVolumeMixerBehaviour.ApplyBlendedParams(/* … */);
        goto B20;

    B32:
        UnresolvedCall();
    }

    private void RemoveProviders()
    {
        Core.Streaming.StreamingCharacterWindVolumeMixerBehaviour.DestroyProvider(/* … */);
        TailCall(Sekai.Core.Streaming.StreamingCharacterWindVolumeMixerBehaviour.DestroyProvider);
    }

    private void ResolveCharacterModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        CallIndirect(x9);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        Core.Streaming.StreamingCharacterWindVolumeMixerBehaviour.DestroyProvider(/* … */);
        Core.Streaming.StreamingCharacterWindVolumeMixerBehaviour.DestroyProvider(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B17;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B14:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);

    B17:
        if (x8 == 0) goto B26;
        if (w9 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B25;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B22:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);

    B25:
        Core.Streaming.StreamingCharacterWindVolumeMixerBehaviour.CreateProvider(/* … */);
        UnresolvedCall();
        Core.Streaming.StreamingCharacterWindVolumeMixerBehaviour.CreateProvider(/* … */);
        UnresolvedCall();
        return;

    B26:
        UnresolvedCall();
    }

    private void SetActiveProviders(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B10;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B5:
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B11:
        if (x8 == 0) goto B13;
        return;

    B13:
        UnresolvedCall();
    }

}
