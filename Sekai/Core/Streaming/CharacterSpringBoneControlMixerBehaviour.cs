// Sekai.Core.Streaming.CharacterSpringBoneControlMixerBehaviour
namespace Sekai.Core.Streaming;

class CharacterSpringBoneControlMixerBehaviour
{
    public CharacterSpringBoneControlMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.CharacterMixerBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

    public override void DisableProcess()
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
        TailCall(Sekai.Core.CharacterModel.PauseSpringBone);

    B8:
        UnresolvedCall();
    }

    public override void EnableProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        Core.Streaming.CharacterSpringBoneControlMixerBehaviour.ResolveCharacterModel(/* … */);
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B26;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Core.Streaming.CharacterSpringBoneControlMixerBehaviour.ResolveCharacterModel(/* … */);
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        if (w8 == 0) goto B11;

    B11:
        if (x0 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B15:
        return;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B17:
        if (w8 == 0) goto B19;

    B19:
        if (x0 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x19 == 0) goto B27;
        // cmp w8, #0
        TailCall(Sekai.Core.CharacterModel.PauseSpringBone);

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        TailCall(UnityEngine.Debug.LogWarning);

    B27:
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
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (x0 == 0) goto B9;
        Core.CharacterModel.PauseSpringBone(/* … */);

    B8:
        TailCall(UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy);

    B9:
        UnresolvedCall();
    }

    private void ResolveCharacterModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        CallIndirect(x9);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B16;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B11:
        if (w8 != 0) goto B7;
        goto B16;

    B13:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Debug.LogWarning(/* … */);
        if (w8 != 0) goto B7;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    private void RestoreSpringBone()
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
        TailCall(Sekai.Core.CharacterModel.PauseSpringBone);

    B8:
        UnresolvedCall();
    }

}
