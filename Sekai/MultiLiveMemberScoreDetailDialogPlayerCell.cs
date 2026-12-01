// Sekai.MultiLiveMemberScoreDetailDialogPlayerCell
namespace Sekai;

class MultiLiveMemberScoreDetailDialogPlayerCell
{
    public MultiLiveMemberScoreDetailDialogPlayerCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int memberIndex, MultiLivePartyMember member, UserMultiLiveClearScoreResponse scoreResponse, bool existData, bool dissconnected)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        ColorUtility.GetMultiLivePanelPlayerColor(/* … */);
        if (x25 != 0) goto B6;
        goto B57;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        ColorUtility.GetMultiLivePanelPlayerColor(/* … */);
        if (x25 == 0) goto B57;

    B6:
        CallIndirect(x9);
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w21 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Int64.Parse(/* … */);
        if (x20 == 0) goto B57;
        // cmp x0, x8
        if (ArmCondition.NE) goto B28;
        if (x0 == 0) goto B57;
        CallIndirect(x9);
        if (x0 == 0) goto B57;
        System.String.ToUpper(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (x24 == 0) goto B57;
        UIPartsMultiLiveDifficulty.SetViewDifficulty(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B61;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B64;
        goto B57;

    B22:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B57;
        CallIndirect(x9);
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B53;
        goto B57;

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B57;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B59;

    B31:
        if (w8 == 0) goto B58;
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogError(/* … */);
        goto B54;

    B61:
        // cmp w8, #1
        if (ArmCondition.NE) goto B63;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B57;
        goto B65;

    B63:
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B57;

    B64:

    B65:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B57;
        FillNumber.Setup(/* … */);
        if (x0 == 0) goto B57;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B57;
        FillNumber.Setup(/* … */);
        if (x0 == 0) goto B57;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B57;
        FillNumber.Setup(/* … */);
        if (x0 == 0) goto B57;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B57;
        FillNumber.Setup(/* … */);
        if (x0 == 0) goto B57;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B57;
        FillNumber.Setup(/* … */);
        if (x0 == 0) goto B57;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B57;
        FillNumber.Setup(/* … */);
        if (x0 == 0) goto B57;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B57;
        FillNumber.Setup(/* … */);
        if (x0 == 0) goto B57;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B57;

    B53:
        MultiLivePlayerDeckCardView.Setup(/* … */);

    B54:
        return;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
    }

}
