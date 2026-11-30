// Sekai.Core.Live.WaterEyeMixerBehaviour
namespace Sekai.Core.Live;

class WaterEyeMixerBehaviour
{
    public WaterEyeMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.CharacterMixerBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

    public override void DisableProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Core.Live.WaterEyeMixerBehaviour.TryGetMaterialController(/* … */);
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        Core.Live.WaterEyeMixerBehaviour.TryGetMaterialController(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x19 == 0) goto B8;
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.Disable);

    B8:
        UnresolvedCall();
    }

    public override void EnableProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Core.Live.WaterEyeMixerBehaviour.TryGetMaterialController(/* … */);
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        Core.Live.WaterEyeMixerBehaviour.TryGetMaterialController(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B13:
        if (x19 == 0) goto B22;
        Scripts.Live.Character.CharacterEyeMaterialController.Enable(/* … */);
        if (x20 == 0) goto B22;
        Scripts.Live.Character.CharacterEyeMaterialController.ApplyBaseEyePreset(/* … */);
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.ApplyHighlightEyePreset);

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B18:
        Core.Live.WaterEyeClip.LoadPreset(/* … */);
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B20:
        if (x19 == 0) goto B22;
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.Disable);

    B22:
        UnresolvedCall();
    }

    public void Initialize(CharacterTrackAsset<TClip>.State state, WaterEyeTrack track)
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

    private CharacterEyeMaterialController TryGetMaterialController()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B15;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B8:
        if (x0 == 0) goto B21;
        Core.Live.WaterEyeTrack.GetBindingCharacter(/* … */);
        if (x0 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B13:
        if (w8 == 0) goto B20;

    B14:
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.GetController);

    B15:
        return Result();

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B18:
        if (x0 == 0) goto B21;
        Core.Live.WaterEyeTrack.GetBindingCharacter(/* … */);
        if (w8 != 0) goto B14;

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
        TailCall(Sekai.Core.Live.WaterEyeTrack.GetBindingCharacter);

    B8:
        UnresolvedCall();
    }

}
