// Sekai.Core.Live.CharacterWindVolumeMixerBehaviour
namespace Sekai.Core.Live;

class CharacterWindVolumeMixerBehaviour
{
    public CharacterWindVolumeMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.CharacterMixerBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

    private void ApplyBlendedParams(Playable playable, float totalWeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        goto B5;

    B4:
        if (x8 == 0) goto B19;

    B5:
        // cmp x22, x8
        if (ArmCondition.GE) goto B20;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B4;
        if (x8 == 0) goto B19;
        // cmp x22, x9
        if (ArmCondition.HS) goto B32;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B12;
        // cmp w12, w11
        if (ArmCondition.HS) goto B15;

    B12:
        if (w8 == 0) goto B16;

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B17;

    B15:
        // cmp x10, x9
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B17:
        if (x23 == 0) goto B19;
        if (x8 != 0) goto B5;

    B19:
        UnresolvedCall();

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;
        if (x8 == 0) goto B19;

    B25:
        if (w9 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B31;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B29:
        if (x8 == 0) goto B19;

    B31:
        return;

    B32:
        UnresolvedCall();
    }

    private CharacterWindVolumeProvider CreateProvider(SpringManager springManager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B10;
        Core.Live.CharacterWindVolumeProvider.SetSpringManager(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private void DestroyProvider(ref CharacterWindVolumeProvider provider)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);
    }

    public void Initialize(CharacterTrackAsset<TClip>.State state, CharacterModel characterModel, SpringManager hipSpringManager, SpringManager neckSpringManager, TimelineClip[] clips)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B5;
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B6;

    B4:
        Core.Live.CharacterWindVolumeMixerBehaviour.CreateProvider(/* … */);
        UnresolvedCall();
        Core.Live.CharacterWindVolumeMixerBehaviour.CreateProvider(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B4;

    B6:
        return;
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        Core.Live.CharacterWindVolumeMixerBehaviour.DestroyProvider(/* … */);
        TailCall(Sekai.Core.Live.CharacterWindVolumeMixerBehaviour.DestroyProvider);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B6;
        goto B27;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B27;

    B6:
        if (w9 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B27;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B10:
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;
        goto B19;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B19:
        if (x8 == 0) goto B23;

    B21:
        // cmp w22, w8
        if (ArmCondition.GE) goto B24;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 != 0) goto B21;

    B23:
        UnresolvedCall();

    B24:
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B26;
        Core.Live.CharacterWindVolumeMixerBehaviour.ApplyBlendedParams(/* … */);

    B26:
        // fcmp s8, #0.0
        Core.Live.CharacterWindVolumeMixerBehaviour.SetActiveProviders(/* … */);

    B27:
        return;
    }

    private void RemoveProviders()
    {
        Core.Live.CharacterWindVolumeMixerBehaviour.DestroyProvider(/* … */);
        TailCall(Sekai.Core.Live.CharacterWindVolumeMixerBehaviour.DestroyProvider);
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
