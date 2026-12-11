// Sekai.CustomProfile.ClipSizeCardContentView
namespace Sekai.CustomProfile;

class ClipSizeCardContentView
{
    public ClipSizeCardContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    protected override void OnRefresh(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail, bool useMemorial)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        CardDeckCutOutViewDataBase.CreateOtherUserCardDeckCutOutViewData(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B16;
        goto B19;

    B15:
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;

    B16:
        if (w21 == 0) goto B19;
        if (x22 == 0) goto B9;
        CardViewDataBase.ApplyOtherUserMemorializationFromMaster(/* … */);

    B19:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        DeckCardView.SetActiveLv(/* … */);
        if (x0 == 0) goto B9;
        DeckCardView.SetActiveFrame(/* … */);
        if (x0 == 0) goto B9;
        DeckCardView.SetActiveAttribute(/* … */);
        if (x0 == 0) goto B9;
        DeckCardView.SetActiveRarity(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.DeckCardView.SetActiveMasterLv);

    B9:
        UnresolvedCall();
    }

    public override UniTask PlayAnimation(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B13;
        _ = DeckCardView.NeedsMoviePlayback;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B13;
        DeckCardView.PlayMemorialAnimationAsync(/* … */);
        return Result();

    B10:
        if (w8 == 0) goto B12;
        return Result();

    B12:
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    public override UniTask StopAnimation()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.DeckCardView.StopMovieAsync);

    B2:
        UnresolvedCall();
    }

}
