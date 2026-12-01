// Sekai.Mysekai.MysekaiGateInvitationDetailInfoView
namespace Sekai.Mysekai;

class MysekaiGateInvitationDetailInfoView
{
    public MysekaiGateInvitationDetailInfoView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.MysekaiGateDetailInfoViewBase<__Il2CppFullySharedGenericType>..ctor);
    }

    public override void Release()
    {
        return;
    }

    private void Setup()
    {
        Mysekai.MysekaiGateInvitationDetailInfoView.SetupContent(/* … */);
        Mysekai.MysekaiGateInvitationDetailInfoView.SetupDecideButton(/* … */);
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B3:
        UnresolvedCall();
    }

    public override void Setup(MysekaiGateInvitationDetailInfoViewDataModel viewDataModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        Mysekai.MysekaiGateInvitationDetailInfoView.SetupContent(/* … */);
        Mysekai.MysekaiGateInvitationDetailInfoView.SetupDecideButton(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B5:
        UnresolvedCall();
    }

    private void SetupContent()
    {
        if (x8 == 0) goto B10;
        if ((w9 & (1UL << 0)) == 0) goto B4;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B4:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B10:
        UnresolvedCall();
    }

    private void SetupDecideButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    private void SetupInInvitationBalloon()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B3:
        UnresolvedCall();
    }

}
