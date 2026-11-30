// Sekai.UI.Dialog.CollectionUseResourceConfirmDialog.ViewData
namespace Sekai.UI.Dialog;

class CollectionUseResourceConfirmDialog.ViewData
{
    public ViewData(string bodyMessage, string cancelButtonLabel, string okButtonLabel, string inSufficientOkButtonLabel, string insufficientWarningMessage, int needCostAmount, int costPossessionAmount, Nullable<int> paidCostPossessionAmount, ResourceType costResourceType, int costResourceId, long endAt, Action onConfirmUseAction, Action onInsufficientAction)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public bool get_IsSufficient()
    {
        // cmp w8, w9
        return Result();
    }

}
