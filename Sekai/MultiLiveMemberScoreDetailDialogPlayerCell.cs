// Sekai.MultiLiveMemberScoreDetailDialogPlayerCell
namespace Sekai;

class MultiLiveMemberScoreDetailDialogPlayerCell
{
    public MultiLiveMemberScoreDetailDialogPlayerCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void PlayMemorialAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B31;
        _ = MultiLivePlayerDeckCardView.ShouldPlayMemorialAnimation;
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B31;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B16;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B9:
        if (x8 == 0) goto B16;
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B31;
        CriMoviePlayer.Deactivate(/* … */);
        if (x0 == 0) goto B31;
        CardMemorialImageCoverMoviePlayer.SetMoviePlayer(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B31;
        CardMemorialImageCoverMoviePlayer.PlayAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        // cmp x8, #0
        UnresolvedCall();
        System.String.Format(/* … */);
        // cmp x20, #0
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B20:
        if (w8 == 0) goto B29;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B31:
        UnresolvedCall();
    }

    public void Setup(int memberIndex, MultiLivePartyMember member, UserMultiLiveClearScoreResponse scoreResponse, bool existData, bool dissconnected)
    {
        if ((w8 & (1UL << 0)) == 0) goto B71;
        if (w8 == 0) goto B5;

    B2:
        ColorUtility.GetMultiLivePanelPlayerColor(/* … */);
        if (x25 != 0) goto B6;
        goto B57;

    B71:
        UnresolvedCall();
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
        if (x0 != 0) goto B73;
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
        goto B76;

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

    B73:
        MultiLivePlayerDeckCardView.Setup(/* … */);
        if (x8 != 0) goto B76;
        if (x8 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<CardMemorialImageCoverMoviePlayer>(/* … */);
        UnresolvedCall();

    B76:
        return;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask StopMemorialAnimationAsync()
    {
        // Async MoveNext: 1072 bytes, 69 blocks, 29 conditional branches.
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.Detach x1
        // Async call: Sekai.CriMoviePlayer.DisposeAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1084 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
