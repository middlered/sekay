// Sekai.Core.Streaming.MaterialChangeMixerBehaviour
namespace Sekai.Core.Streaming;

class MaterialChangeMixerBehaviour
{
    public MaterialChangeMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void ChangeMaterial(int materialIndex)
    {
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if (w9 == 0) goto B24;

    B22:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B20;

    B23:
        UnresolvedCall();
        if (w9 != 0) goto B22;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w19 & (1UL << 31)) == 0) goto B10;
        goto B20;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w19 & (1UL << 31)) != 0) goto B20;

    B10:
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x8 == 0) goto B19;
        if (x9 == 0) goto B19;
        // cmp w8, w19
        if (ArmCondition.LE) goto B20;
        if (x20 == 0) goto B19;
        if (x8 == 0) goto B20;

    B17:
        // cmp w21, w8
        if (ArmCondition.GE) goto B20;
        Core.Streaming.MaterialChangeController.ChangeMaterialToRenderer(/* … */);
        if (x8 != 0) goto B17;

    B19:
        UnresolvedCall();

    B20:
        return;
    }

    private void ChangeMaterial(int rendererIndex, int materialIndex)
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
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w20 & (1UL << 31)) == 0) goto B10;
        goto B18;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w20 & (1UL << 31)) != 0) goto B18;

    B10:
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        // cmp w9, w20
        if (ArmCondition.LE) goto B18;
        if (x0 == 0) goto B19;
        if (x9 == 0) goto B19;
        // cmp w9, w19
        if (ArmCondition.LE) goto B18;
        TailCall(Sekai.Core.Streaming.MaterialChangeController.ChangeMaterialToRenderer);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public override void OnGraphStart(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        TailCall(Sekai.Core.Streaming.MaterialChangeMixerBehaviour.ResetMaterial);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        TailCall(Sekai.Core.Streaming.MaterialChangeMixerBehaviour.ResetMaterial);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B51;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B51;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;

    B7:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B45;
        goto B11;

    B9:

    B10:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp x23, w0, sxtw
        if (ArmCondition.GE) goto B44;

    B11:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B10;
        if (x8 == 0) goto B52;
        // cmp x23, x9
        if (ArmCondition.HS) goto B53;
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B17;
        // cmp w12, w11
        if (ArmCondition.HS) goto B42;

    B17:
        if (w8 != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B48;
        if (x24 == 0) goto B52;
        if (x26 == 0) goto B52;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B25;

    B24:
        // cmp x24, x8
        if (ArmCondition.GE) goto B9;

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if (w8 == 0) goto B30;

    B27:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        goto B31;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w21 & (1UL << 31)) != 0) goto B24;
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B52;
        // cmp w21, w9
        if (ArmCondition.GE) goto B24;
        if (x0 == 0) goto B52;
        if (x9 == 0) goto B52;
        // cmp x24, x9
        if (ArmCondition.GE) goto B24;
        Core.Streaming.MaterialChangeController.ChangeMaterialToRenderer(/* … */);
        goto B24;

    B42:
        // cmp x10, x9
        if (w8 != 0) goto B19;
        goto B18;

    B44:
        // fcmp s9, #0.0
        if (ArmCondition.GT) goto B51;

    B45:
        if (x8 == 0) goto B52;
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        Core.Streaming.MaterialChangeMixerBehaviour.ResetMaterial(/* … */);
        goto B51;

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnityEngine.Debug.LogError(/* … */);

    B51:
        return;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
    }

    private void ResetMaterial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w9 == 0) goto B21;

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B20:
        UnresolvedCall();
        if (w9 != 0) goto B19;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x19 == 0) goto B15;
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B3;
        if (x9 == 0) goto B3;

    B11:
        // cmp x20, x8
        if (ArmCondition.GE) goto B16;
        if (x8 == 0) goto B15;
        // cmp x20, x9
        if (ArmCondition.HS) goto B17;
        Core.Streaming.MaterialChangeController.SetMaterial(/* … */);
        if (x8 != 0) goto B11;

    B15:
        UnresolvedCall();

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void SetClips(TimelineClip[] clips)
    {
        TailCall(Unresolved);
    }

    public void SetMaterialChangeController(MaterialChangeController materialChangeController)
    {
        TailCall(Unresolved);
    }

    public void SetMaterialChangeData(MaterialChangeData materialChangeData)
    {
        TailCall(Unresolved);
    }

}
