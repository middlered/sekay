// Sekai.CustomProfile.DeckContentView
namespace Sekai.CustomProfile;

class DeckContentView
{
    public DeckContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    public override UniTask PlayAnimation(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        if (w9 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    private UniTask PlayMemorialAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 1388 bytes, 91 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.DeckCardView.PlayMemorialAnimationAsync x1
        // Async call: Sekai.DeckCardView.get_NeedsMoviePlayback x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1400 bytes total.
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

    public override void Release()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    public override void Setup(GetAnotherProfileResponse source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x22 == 0) goto B25;
        if (x21 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<DeckView.DeckData>(/* … */);
        CardMemorialUtility.CanShowOtherUserMemorialEffect(/* … */);
        if (w0 == 0) goto B3;

    B3:
        if (x8 == 0) goto B25;
        if (x20 == 0) goto B21;

    B31:
        // cmp w22, w9
        if (ArmCondition.GE) goto B44;
        if (x9 == 0) goto B25;
        // cmp w22, w10
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B35;
        CardViewDataBase.ApplyOtherUserMemorialization(/* … */);
        if (x8 == 0) goto B25;

    B35:
        // cmp w22, w9
        if (ArmCondition.HS) goto B23;
        if (x9 == 0) goto B25;
        // cmp w22, w10
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        if (x8 == 0) goto B25;
        // cmp w22, w9
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B25;
        DeckCardViewBase.UpdateLeaderDisplay(/* … */);
        if (x8 == 0) goto B25;
        // cmp w22, w9
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B25;
        DeckCardViewBase.set_EnableToutch(/* … */);
        if (x8 != 0) goto B31;

    B25:
        UnresolvedCall();

    B21:
        // cmp w8, #0
        if (ArmCondition.GT) goto B25;

    B44:
        return;

    B23:
        UnresolvedCall();
    }

    public override void Setup(GetUserProfileResponse source)
    {
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B2:
        CustomProfile.CustomProfileUtility.TryTakeOutDeckDataFrom(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;

    B3:
        if (x8 == 0) goto B32;
        if (x19 == 0) goto B46;

    B6:
        // cmp w27, w8
        if (ArmCondition.GE) goto B47;
        if (x22 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<DeckView.DeckData>(/* … */);
        if (x8 == 0) goto B32;
        // cmp w27, w9
        if (ArmCondition.HS) goto B52;
        if (x21 == 0) goto B32;
        if (x9 == 0) goto B32;
        // cmp w27, w10
        if (ArmCondition.HS) goto B52;
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (x8 == 0) goto B32;
        // cmp w27, w9
        if (ArmCondition.HS) goto B52;
        if (x0 == 0) goto B32;
        DeckCardViewBase.UpdateLeaderDisplay(/* … */);
        if (x8 == 0) goto B32;
        // cmp w27, w9
        if (ArmCondition.HS) goto B52;
        if (x0 == 0) goto B32;
        DeckCardViewBase.set_EnableToutch(/* … */);
        if (x8 != 0) goto B6;
        goto B32;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B23:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.TryTakeOutDeckDataFrom(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B24:
        if (x8 == 0) goto B32;

    B26:
        // cmp w23, w9
        if (ArmCondition.GE) goto B33;
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x21 == 0) goto B32;
        CallIndirect(x9);
        if (x8 == 0) goto B32;
        // cmp w23, w9
        if (ArmCondition.HS) goto B52;
        if (x0 == 0) goto B32;
        DeckCardViewBase.set_EnableToutch(/* … */);
        if (x8 != 0) goto B26;

    B32:
        UnresolvedCall();

    B33:
        if (x19 == 0) goto B32;
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B40:
        if (w8 == 0) goto B50;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CP.LogUtility.LogError(/* … */);
        goto B47;

    B46:
        // cmp w8, #1
        if (ArmCondition.GE) goto B53;

    B47:
        return;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
    }

    public override UniTask StopAnimation()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        TailCall(Sekai.CustomProfile.DeckContentView.StopDeckMoviesAsync);
    }

    private UniTask StopDeckMoviesAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B11;

    B6:
        // cmp w22, w9
        if (ArmCondition.GE) goto B12;
        if (x0 == 0) goto B10;
        DeckCardView.StopMovieAsync(/* … */);
        // cmp w22, w8
        if (ArmCondition.HS) goto B15;
        UnresolvedCall();
        if (x8 != 0) goto B6;

    B10:
        UnresolvedCall();

    B11:
        // cmp w9, #1
        if (ArmCondition.GE) goto B16;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(Cysharp.Threading.Tasks.UniTask.WhenAll);

    B15:
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B10;
        DeckCardView.StopMovieAsync(/* … */);
        UnresolvedCall();
    }

    public override bool get_LongPressableOnViewer()
    {
        if (x9 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B9:
        if (x11 == 0) goto B8;
        if (x11 == 0) goto B8;
        if (ArmCondition.NE) goto B9;
        return Result();

    B12:
        return Result();

    B8:
        UnresolvedCall();
    }

    public override void set_LongPressableOnViewer(bool value)
    {
        if (x9 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x10 == 0) goto B7;
        if (x10 == 0) goto B7;
        if (ArmCondition.NE) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

}
