// Sekai.Core.Streaming.CharacterVisibilityControlMixerBehaviour
namespace Sekai.Core.Streaming;

class CharacterVisibilityControlMixerBehaviour
{
    public CharacterVisibilityControlMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.CharacterMixerBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

    public override void DisableProcess()
    {
        TailCall(Sekai.Core.Streaming.CharacterVisibilityControlMixerBehaviour.RestoreVisibility);
    }

    public override void EnableProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        Core.Streaming.CharacterVisibilityControlMixerBehaviour.ResolveCharacterModel(/* … */);
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B28;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Core.Streaming.CharacterVisibilityControlMixerBehaviour.ResolveCharacterModel(/* … */);
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        if (w8 == 0) goto B11;

    B11:
        if (x0 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B15:
        return;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B17:
        if (w8 == 0) goto B19;

    B19:
        if (x0 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x20 == 0) goto B29;
        Core.CharacterModel.UpdateMeshView(/* … */);
        if (x0 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        TailCall(Sekai.Core.Streaming.CharacterVisibilityControlMixerBehaviour.SetLockOnColliderEnabled);

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:

    B28:
        TailCall(UnityEngine.Debug.LogWarning);

    B29:
        UnresolvedCall();
    }

    public void Initialize(CharacterTrackAsset<TClip>.State state, Func<CharacterModel> characterModelGetter, string trackName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B20;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B7;
        goto B20;

    B6:

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B20;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B12;
        goto B20;

    B11:

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B16;
        // cmp x9, x1
        if (ArmCondition.NE) goto B20;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B17;
        goto B20;

    B16:

    B17:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B21;
        // cmp x9, x1
        if (ArmCondition.NE) goto B20;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B22;

    B20:
        UnresolvedCall();

    B21:

    B22:
        TailCall(Unresolved);
    }

    public override void OnGraphStart(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        return;
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        Core.Streaming.CharacterVisibilityControlMixerBehaviour.RestoreVisibility(/* … */);
        TailCall(UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy);
    }

    private void ResolveCharacterModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        CallIndirect(x9);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B15;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B10:
        if (w8 != 0) goto B7;
        goto B15;

    B12:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Debug.LogWarning(/* … */);
        if (w8 != 0) goto B7;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B22;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B20:
        if (x20 == 0) goto B23;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);

    B22:
        UnresolvedCall();
        return;

    B23:
        UnresolvedCall();
    }

    private void RestoreVisibility()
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
        if (x0 == 0) goto B8;
        Core.CharacterModel.UpdateMeshView(/* … */);
        TailCall(Sekai.Core.Streaming.CharacterVisibilityControlMixerBehaviour.SetLockOnColliderEnabled);

    B8:
        UnresolvedCall();
    }

    private void SetLockOnColliderEnabled(bool isEnabled)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x8 == 0) goto B14;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Collider.set_enabled);

    B14:
        UnresolvedCall();
    }

}
