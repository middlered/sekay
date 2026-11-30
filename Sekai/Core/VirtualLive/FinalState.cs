// Sekai.Core.VirtualLive.FinalState
namespace Sekai.Core.VirtualLive;

class FinalState
{
    public FinalState()
    {
        TailCall(System.Object..ctor);
    }

    public void Execute(long timeMs)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Min(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
    }

    public void FadeIn(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveGayaNormal(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveGayaCheer(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveGayaNormalBuzzAndClap(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveGayaCheerBuzzAndClap(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        TailJumpIndirect(x2);

    B29:
        UnresolvedCall();
    }

    public void FadeOut(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailJumpIndirect(x2);

    B13:
        UnresolvedCall();
    }

    public void Init(long timeMs, LivePerformanceManager livePerformanceManager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        ScreenLayerVirtualLiveFrontView.SetActiveItemSelector(/* … */);
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B22;
        TailCall(Sekai.Core.VirtualLive.AutoOtherRoomAction.SetPlay);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void Pause()
    {
        return;
    }

    public override void PreLoad(int index, LivePerformanceManager manager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Resume(long timeMs)
    {
        return;
    }

    public void Skip()
    {
        return;
    }

    public void Uninit(bool exit = false)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x4);

    B3:
        UnresolvedCall();
    }

    public BaseVirtualLiveData get_LiveDate()
    {
        return Result();
    }

    public Nullable<int> get_StageId()
    {
        return Result();
    }

    private void set_StageId(Nullable<int> value)
    {
        return;
    }

}
