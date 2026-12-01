// Sekai.Core.VirtualLive.WaitState
namespace Sekai.Core.VirtualLive;

class WaitState
{
    public WaitState()
    {
        TailCall(System.Object..ctor);
    }

    public void Execute(long timeMs)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        System.Math.Min(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        goto B3;

    B9:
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
        if (x9 == 0) goto B31;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B31:
        UnresolvedCall();
        goto B32;

    B9:

    B32:
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        if (x9 == 0) goto B34;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B34:
        UnresolvedCall();
        goto B35;

    B17:

    B35:
        CallIndirect(x9);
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
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        if (x9 == 0) goto B21;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B6;

    B21:
        UnresolvedCall();
        CallIndirect(x9);
        if (x8 != 0) goto B11;
        goto B19;

    B23:
        CallIndirect(x9);
        if (x8 == 0) goto B19;

    B11:
        if (x0 == 0) goto B19;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveGayaNormal(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveGayaCheer(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveGayaNormalBuzzAndClap(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        TailCall(Sekai.Core.VirtualLive.AvatarManager.UpdateVirtualLiveGayaCheerBuzzAndClap);

    B19:
        UnresolvedCall();
    }

    public void Init(long timeMs, LivePerformanceManager livePerformanceManager)
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        ScreenLayerVirtualLiveFrontView.SetActiveItemSelector(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Core.VirtualLive.AutoOtherRoomAction.SetPlay);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Pause()
    {
        return;
    }

    public override void PreLoad(int index, LivePerformanceManager manager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B6;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        return;

    B6:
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
