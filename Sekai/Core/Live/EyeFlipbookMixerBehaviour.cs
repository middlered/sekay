// Sekai.Core.Live.EyeFlipbookMixerBehaviour
namespace Sekai.Core.Live;

class EyeFlipbookMixerBehaviour
{
    public EyeFlipbookMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.CharacterMixerBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

    public override void DisableProcess()
    {
        Core.Live.EyeFlipbookMixerBehaviour.TryGetMaterialController(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.DisableEyeFlipbook);

    B2:
        return;
    }

    public override void EnableProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Core.Live.EyeFlipbookMixerBehaviour.TryGetMaterialController(/* … */);
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        Core.Live.EyeFlipbookMixerBehaviour.TryGetMaterialController(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B6:
        if (x0 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B14;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B11:
        if (x21 == 0) goto B22;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B14:
        return;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B16:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B18:
        if (x20 == 0) goto B22;

    B19:
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.ApplyEyeFlipbook);

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B21:
        UnresolvedCall();
        if (x20 != 0) goto B19;

    B22:
        UnresolvedCall();
    }

    public void Initialize(CharacterTrackAsset<TClip>.State state, EyeFlipbookTrack track)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B10;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B7;
        goto B10;

    B6:

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B10;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B12;

    B10:
        UnresolvedCall();

    B11:

    B12:
        TailCall(Unresolved);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B7;
        goto B5;

    B4:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w24, w0
        if (ArmCondition.GE) goto B7;

    B5:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, s9
        if (ArmCondition.LE) goto B4;
        UnityEngine.Playables.PlayableExtensions.GetInput<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        goto B4;

    B7:
        Core.Live.CharacterMixerBehaviour<__Il2CppFullySharedGenericType>.ProcessFrame(/* … */);
        return;
    }

    private CharacterEyeMaterialController TryGetMaterialController()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B19;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B8:
        if (x0 == 0) goto B21;
        Core.Live.EyeFlipbookTrack.GetBindingCharacter(/* … */);
        if (x0 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B21;
        Core.Live.EyeFlipbookTrack.GetBindingCharacter(/* … */);

    B17:
        if (w9 == 0) goto B20;
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.GetController);

    B19:
        return Result();

    B20:
        UnresolvedCall();
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.GetController);

    B21:
        UnresolvedCall();
    }

    private ITimelineCharacterModel get_characterModel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Core.Live.EyeFlipbookTrack.GetBindingCharacter);

    B8:
        UnresolvedCall();
    }

}
