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
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        if (x9 == 0) goto B15;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B6;

    B15:
        UnresolvedCall();
        CallIndirect(x9);
        if (x8 != 0) goto B11;
        goto B13;

    B17:
        CallIndirect(x9);
        if (x8 == 0) goto B13;

    B11:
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
        if (x9 == 0) goto B25;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B25:
        UnresolvedCall();
        goto B26;

    B11:

    B26:
        CallIndirect(x9);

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
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        return;

    B19:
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
