// Sekai.CustomProfile.FullSizeCardContentView
namespace Sekai.CustomProfile;

class FullSizeCardContentView
{
    public FullSizeCardContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    protected override void OnRefresh(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail, bool useMemorial)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x24 == 0) goto B12;
        UIPartsCardSmallStill.Setup(/* … */);
        if (x0 == 0) goto B12;
        UIPartsCardSmallStill.SetActiveFrame(/* … */);
        if (x0 == 0) goto B12;
        UIPartsCardSmallStill.SetActiveAttribute(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CardUtility.GetMasterCard(/* … */);
        if (x0 == 0) goto B12;
        if (x22 == 0) goto B12;
        _ = UserCard.DoneSpecialTraining;
        if (x25 == 0) goto B12;
        UIPartsCardSmallStill.SetActiveRarity(/* … */);
        if (x0 == 0) goto B12;
        UIPartsCardSmallStill.SetActiveMasterLv(/* … */);
        if (w20 == 0) goto B19;
        CustomProfile.FullSizeCardContentView.PrepareMovieData(/* … */);

    B19:
        TailCall(Sekai.CustomProfile.FullSizeCardContentView.SetupCardMemorialImageCoverMoviePlayer);

    B12:
        UnresolvedCall();
    }

    public override UniTask PlayAnimation(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B15:
        UnresolvedCall();
    }

    private UniTask PlayMovieAsync(CancellationToken ct)
    {
        // Async MoveNext: 1216 bytes, 75 blocks, 31 conditional branches.
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.PlayAsync x1
        // Async call: Sekai.UIPartsCardIllustMemorialAnimation.Activate x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PrepareMovieData(MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UnresolvedCall();
        CallConstructor<CardMemorialMovieDataCreator>(/* … */);
        if (x21 == 0) goto B8;
        CardMemorialMovieDataCreator.Create(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void SetupCardMemorialImageCoverMoviePlayer()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B5:
        if (w8 == 0) goto B17;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        if (x8 == 0) goto B18;
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B17:
        UnresolvedCall();
        goto B6;

    B18:
        if (x0 == 0) goto B24;
        UIPartsCardIllustMemorialAnimation.Setup(/* … */);
        if (x0 == 0) goto B24;
        _ = UIPartsCardSmallStill.ThumbnailImage;
        UnresolvedCall();
        CallConstructor<CardMemorialImageCoverMoviePlayer>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        CardMemorialImageCoverMoviePlayer.SetMoviePlayer(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B24;
        TailCall(Unresolved);

    B24:
        UnresolvedCall();
    }

    public override UniTask StopAnimation()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CardMemorialImageCoverMoviePlayer.StopAsync(/* … */);
        return Result();

    B4:
        if (w8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
        return Result();
    }

    private UniTask StopMovieAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CardMemorialImageCoverMoviePlayer.StopAsync(/* … */);
        return Result();

    B4:
        if (w8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
        return Result();
    }

}
