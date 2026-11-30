// Sekai.GachaBonusDetailCell
namespace Sekai;

class GachaBonusDetailCell
{
    public GachaBonusDetailCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Initialize(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCard(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void SetBonusPanel(int cardId, List<MasterCardCostume3D> cardCostume3DList)
    {
        return;
    }

    public void Setup(int cardId, Action<int> anotherColorAction, Action<int> wearableMemberAction, Action<int, MasterCostume3D> hairPartsAction, Action<MasterAnother3dmvCutIn> onClickAnotherCutIn, ResourceBoxDetail[] cardExtraResources)
    {
        GachaBonusDetailCell.Initialize(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsGroupCardBonusDetail.Setup);

    B2:
        UnresolvedCall();
    }

}
