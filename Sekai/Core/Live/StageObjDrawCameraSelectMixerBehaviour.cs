// Sekai.Core.Live.StageObjDrawCameraSelectMixerBehaviour
namespace Sekai.Core.Live;

class StageObjDrawCameraSelectMixerBehaviour
{
    public StageObjDrawCameraSelectMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void Initialize(StageObjDrawCameraSelectController stageObjDrawCameraSelectController, TimelineClip[] clips)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B11;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 != 0) goto B9;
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
        if (x20 == 0) goto B12;
        UnresolvedCall();

    B11:
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public override void PrepareFrame(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B3:
        if (x0 == 0) goto B19;
        System.Object.GetType(/* … */);
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B6:
        if (w8 == 0) goto B17;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B14:
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B19:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        Timeline.Common.PlayableUtil.GetCurrentClipIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B16;
        Core.Live.StageObjDrawCameraSelectMixerBehaviour.ProcessStageObjHidden(/* … */);
        return;

    B16:
        if (x2 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void ProcessStageObjHidden(int currentClipIndex, StageObjDrawCameraSelectController controller)
    {
        if (x8 == 0) goto B5;
        // cmp w9, w1
        if (ArmCondition.LS) goto B6;
        if (x8 == 0) goto B5;
        if (x2 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B18;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B15;
        if (w20 != 0) goto B20;
        if (w8 != 0) goto B17;
        goto B16;

    B15:
        if (w8 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        TailCall(CP.GameObjectUtility.ChangeLayer);

    B18:
        if (w8 != 0) goto B17;
        goto B16;

    B20:
        return;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

}
