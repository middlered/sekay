// Sekai.Core.Streaming.CharacterEyeTintMixerBehaviour
namespace Sekai.Core.Streaming;

class CharacterEyeTintMixerBehaviour
{
    public CharacterEyeTintMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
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
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        if (w8 == 0) goto B9;
        Scripts.Live.Character.CharacterEyeMaterialController.GetController(/* … */);
        if (x0 == 0) goto B10;

    B8:
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.ResetEyeTintColor);

    B9:
        UnresolvedCall();
        Scripts.Live.Character.CharacterEyeMaterialController.GetController(/* … */);
        if (x0 != 0) goto B8;

    B10:
        return;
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
        if (x8 == 0) goto B57;
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B34;
        goto B7;

    B5:

    B6:
        // cmp x25, x22
        if (ArmCondition.EQ) goto B22;

    B7:
        if (x8 == 0) goto B58;
        // cmp x22, x8
        if (ArmCondition.GE) goto B22;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B6;
        if (x8 == 0) goto B58;
        // cmp x22, x9
        if (ArmCondition.HS) goto B59;
        if (x8 == 0) goto B58;
        if (x8 == 0) goto B15;
        // cmp w12, w11
        if (ArmCondition.HS) goto B20;

    B15:
        if (w8 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x23 != 0) goto B5;
        goto B58;

    B20:
        // cmp x10, x9
        if (w8 != 0) goto B17;
        goto B16;

    B22:
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B34;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B45;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x8 == 0) goto B45;
        CallIndirect(x9);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        goto B43;

    B34:
        if (w9 == 0) goto B37;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B38;
        goto B57;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B57;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        Scripts.Live.Character.CharacterEyeMaterialController.GetController(/* … */);
        if (x0 == 0) goto B57;
        Scripts.Live.Character.CharacterEyeMaterialController.ResetEyeTintColor(/* … */);
        goto B57;

    B42:

    B43:

    B44:
        UnresolvedCall();

    B45:
        if (w8 == 0) goto B48;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        goto B57;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        Scripts.Live.Character.CharacterEyeMaterialController.GetController(/* … */);
        if (w8 == 0) goto B54;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        goto B57;

    B54:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;

    B55:
        if (x19 == 0) goto B58;
        Scripts.Live.Character.CharacterEyeMaterialController.SetEyeTintColorBlended(/* … */);

    B57:
        return;

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
    }

    private void ResolveCharacterModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        CallIndirect(x9);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        goto B9;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B8:

    B9:

    B10:
        UnresolvedCall();

    B11:
        return;
    }

}
