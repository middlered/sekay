// Sekai.Mysekai.GateInvitationActionButton
namespace Sekai.Mysekai;

class GateInvitationActionButton
{
    public GateInvitationActionButton()
    {
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonBase..ctor);
    }

    public override void ChangeEnableView(IReadOnlyList<PlayerActionButtonType> disableActionButtonTypes)
    {
        Mysekai.ActionButton.MysekaiActionButtonBase.ChangeEnableView(/* … */);
        CallIndirect(x9);
        if (w0 == 0) goto B2;
        Mysekai.MysekaiGateUtility.IsAllowedToReserve(/* … */);
        goto B3;

    B2:

    B3:
        if (x19 == 0) goto B5;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B5:
        UnresolvedCall();
    }

    public override void Setup(List<ValueTuple<PlayerActionButtonType, MysekaiUniqueID>> onShowButtonStack, Action onAction, CancellationToken cancellationToken)
    {
        Mysekai.ActionButton.MysekaiActionButtonBase.Setup(/* … */);
        CallIndirect(x9);
        if (w0 == 0) goto B2;
        Mysekai.MysekaiGateUtility.IsAllowedToReserve(/* … */);
        goto B3;

    B2:

    B3:
        if (x19 == 0) goto B5;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B5:
        UnresolvedCall();
    }

}
