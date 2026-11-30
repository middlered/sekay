// Sekai.Core.Live.MeshFlareParaMixerBehaviour
namespace Sekai.Core.Live;

class MeshFlareParaMixerBehaviour
{
    public MeshFlareParaMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void Disable(int order)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        Core.MeshFlareParaController.ResetPositionAndScale(/* … */);
        if (x0 == 0) goto B9;
        Core.MeshFlareParaController.SetColorPropertyBlock(/* … */);
        if (x0 == 0) goto B9;
        Core.MeshFlareParaController.SetBlendModePropertyBlock(/* … */);
        if (x0 == 0) goto B9;
        Core.MeshFlareParaController.SetTheta(/* … */);
        if (x0 == 0) goto B9;
        Core.MeshFlareParaController.SetTiling(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.Core.MeshFlareParaController.SetZTest);

    B9:
        UnresolvedCall();
    }

    private void OnSetupClip(TimelineClip[] clips)
    {
        // Generated implementations: 6, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B36;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B43;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x22 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x23 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x24 != 0) goto B28;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x25 != 0) goto B34;
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B37;
        goto B38;

    B36:
        return;

    B37:
        UnresolvedCall();

    B38:
        if (x25 != 0) goto B42;
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup(/* … */);
        TailCall(Sekai.Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.Setup);

    B43:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B29;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B6:
        if (x8 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;
        goto B10;

    B9:
        // cmp x25, x22
        if (ArmCondition.EQ) goto B20;

    B10:
        if (x8 == 0) goto B31;
        // cmp x22, x9
        if (ArmCondition.HS) goto B30;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        goto B16;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B16:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B9;
        if (x8 == 0) goto B31;
        Core.Live.MeshFlareParaMixerBehaviour.UpdateClipParam(/* … */);
        // cmp x26, x22
        if (ArmCondition.NE) goto B10;
        goto B29;

    B20:
        if ((w28 & (1UL << 0)) != 0) goto B29;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        Core.MeshFlareParaController.GetIsActiveObj(/* … */);
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B31;
        Core.Live.MeshFlareParaMixerBehaviour.Disable(/* … */);

    B26:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        Core.MeshFlareParaController.SetActiveObj(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    public void Setup(PlayableDirector director, MeshFlareParaController meshFlareParaController, TimelineClip[] clips, MeshFlareParaTrack meshFlareParaTrack)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 == 0) goto B7;
        if (x22 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Live.MeshFlareParaMixerBehaviour.OnSetupClip);
    }

    private void UpdateClipParam(int order, MeshFlareParaClip meshFlareParaClip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B41;
        Core.MeshFlareParaController.GetIsActiveObj(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B41;
        Core.MeshFlareParaController.SetActiveObj(/* … */);

    B6:
        if (x21 == 0) goto B41;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x22 == 0) goto B41;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B13;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B13;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B13;
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B13:
        if (x0 == 0) goto B41;
        Core.MeshFlareParaController.SetColorPropertyBlock(/* … */);

    B15:
        if (x0 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x0 == 0) goto B41;
        Core.MeshFlareParaController.SetBlendModePropertyBlock(/* … */);
        if (x0 == 0) goto B41;
        // cmp w22, #4
        Core.MeshFlareParaController.SetMultiBlendShaderKeyword(/* … */);

    B20:
        if (x0 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w22
        if (ArmCondition.EQ) goto B24;
        if (x0 == 0) goto B41;
        // cmp w22, #0
        Core.MeshFlareParaController.SetZTest(/* … */);

    B24:
        if (x0 == 0) goto B41;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x22 == 0) goto B41;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x22 == 0) goto B41;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        if (x0 == 0) goto B41;
        Core.MeshFlareParaController.SetPositionAndScaleParams(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x22 == 0) goto B41;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x0 == 0) goto B41;
        Core.MeshFlareParaController.SetTheta(/* … */);

    B34:
        if (x0 == 0) goto B41;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x21 == 0) goto B41;
        Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>.CalcBlend(/* … */);
        // fcmp s0, s8
        if (ArmCondition.NE) goto B38;
        // fcmp s0, s9
        if (ArmCondition.EQ) goto B40;

    B38:
        if (x0 == 0) goto B41;
        Core.MeshFlareParaController.SetTiling(/* … */);

    B40:
        return;

    B41:
        UnresolvedCall();
    }

}
