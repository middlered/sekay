// Sekai.Core.VirtualLive.VirtualMessageState
namespace Sekai.Core.VirtualLive;

class VirtualMessageState
{
    public VirtualMessageState(VirtualMessageData timelineData)
    {
        TailCall(Sekai.Core.VirtualLive.MCTimelineStateBase..ctor);
    }

    public override void Init(long timeMs, LivePerformanceManager livePerformanceManager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B70;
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

    B70:
        Core.VirtualLive.MCTimelineStateBase.Init(/* … */);
        if (x20 == 0) goto B39;
        if (x9 == 0) goto B39;
        if (x9 == 0) goto B6;
        // cmp w13, w12
        if (ArmCondition.HS) goto B9;

    B6:
        if (w8 == 0) goto B10;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B14;

    B9:
        // cmp x11, x10
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B11:
        if (x20 == 0) goto B39;
        if (x0 == 0) goto B39;
        Core.VirtualLive.GestureManager.set_EnablePlayerMove(/* … */);

    B14:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        ScreenLayerVirtualLiveFrontView.SetActiveItemSelector(/* … */);
        if (x8 == 0) goto B39;
        if (x9 == 0) goto B39;
        if (x9 == 0) goto B39;
        if (x0 == 0) goto B21;
        Core.VirtualLive.AutoOtherRoomAction.SetPlay(/* … */);
        if (x8 == 0) goto B39;

    B21:
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (w8 == 0) goto B69;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B69;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B69;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B69;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B69;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B69;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.LS) goto B69;
        UnresolvedCall();
        if (x20 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;
        goto B36;

    B34:
        UnityEngine.GameObject.SetActive(/* … */);

    B35:
        // cmp w23, w8
        if (ArmCondition.GE) goto B40;

    B36:
        if (x22 == 0) goto B39;
        _ = UnityEngine.Object.name;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B34;

    B39:
        UnresolvedCall();

    B40:
        if (x0 == 0) goto B39;
        CallIndirect(x9);
        if (x0 == 0) goto B39;
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B49;
        goto B39;

    B48:
        CallIndirect(x8);
        if (x0 == 0) goto B39;

    B49:
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B56;
        goto B39;

    B55:
        CallIndirect(x8);
        if (x0 == 0) goto B39;

    B56:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        CallIndirect(x9);
        if (x0 == 0) goto B66;
        if (x9 == 0) goto B63;

    B61:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B64;
        if (ArmCondition.NE) goto B61;

    B63:
        UnresolvedCall();
        goto B65;

    B64:

    B65:
        CallIndirect(x8);

    B66:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B39;
        return;

    B69:
        UnresolvedCall();
    }

}
