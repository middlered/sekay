// Sekai.Mysekai.ScreenLayerMysekaiGateInvitation
namespace Sekai.Mysekai;

class ScreenLayerMysekaiGateInvitation
{
    public ScreenLayerMysekaiGateInvitation()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.HS) goto B5;

    B4:
        goto B6;

    B5:
        // cmp x10, x9

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B9;
        if (x0 == 0) goto B10;

    B8:
        Mysekai.ScreenLayerMysekaiGateInvitationPresenter.Setup(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B9:
        if (x0 != 0) goto B8;

    B10:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.ScreenLayerMysekaiGateInvitationView.Dispose(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMysekaiGateInvitationViewModel.Dispose);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B4:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        Mysekai.MysekaiGateInvitationPostView.RefreshAnimation(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.PlaySE);

    B7:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

}
