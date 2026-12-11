// Sekai.CustomProfile.LeaderCardContentView
namespace Sekai.CustomProfile;

class LeaderCardContentView
{
    public LeaderCardContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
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

    private UniTask PlayMemorialAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 1428 bytes, 88 blocks, 37 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.PlayAsync x1
        // Async call: Sekai.UIPartsCardIllustMemorialAnimation.Activate x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1440 bytes total.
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

    public override void Release()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsCardSmallStill.Unload);

    B8:
        UnresolvedCall();
    }

    public override void Setup(GetAnotherProfileResponse source)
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
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B41;
        if (x8 == 0) goto B28;
        UnresolvedCall();
        if (x21 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B29;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CardUtility.IsDefaultImage(/* … */);
        if (x0 == 0) goto B41;
        UIPartsCardSmallStill.Setup(/* … */);
        if ((w22 & (1UL << 0)) != 0) goto B27;
        CardMemorialUtility.CanShowOtherUserMemorialEffect(/* … */);
        if (w0 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterCard(/* … */);
        CustomProfile.LeaderCardContentView.PrepareMovieData(/* … */);

    B27:
        CustomProfile.LeaderCardContentView.SetupCardMemorialImageCoverMoviePlayer(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B31:
        if (w8 == 0) goto B39;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogError(/* … */);
        return;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B41:
        UnresolvedCall();
    }

    public override void Setup(GetUserProfileResponse source)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B19;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x21 == 0) goto B19;
        if (x22 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 != 0) goto B12;
        if (x8 == 0) goto B19;
        if (w9 == 0) goto B20;
        if (x22 == 0) goto B32;

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B33;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        CardUtility.IsDefaultImage(/* … */);
        if (x0 == 0) goto B19;
        UIPartsCardSmallStill.Setup(/* … */);
        CardMemorializationViewData.CreateFromCardId(/* … */);
        if (x0 == 0) goto B19;
        _ = CardMemorializationViewData.IsAnimated;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterCard(/* … */);
        CustomProfile.LeaderCardContentView.PrepareMovieData(/* … */);

    B32:
        CustomProfile.LeaderCardContentView.SetupCardMemorialImageCoverMoviePlayer(/* … */);
        goto B18;

    B33:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B35:
        if (w8 == 0) goto B43;

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        CP.LogUtility.LogError(/* … */);

    B18:
        return;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private void SetupCardMemorialImageCoverMoviePlayer()
    {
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
        if (x0 == 0) goto B23;
        UIPartsCardIllustMemorialAnimation.Setup(/* … */);
        if (x0 == 0) goto B23;
        _ = UIPartsCardSmallStill.ThumbnailImage;
        UnresolvedCall();
        CallConstructor<CardMemorialImageCoverMoviePlayer>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        TailCall(Sekai.CardMemorialImageCoverMoviePlayer.SetMoviePlayer);

    B23:
        UnresolvedCall();
    }

    private static bool ShouldPrepareOtherUserMemorialMovie(bool isIllustNormal, int cardId, UserCardMemorialization[] memorializations)
    {
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        TailCall(Sekai.CardMemorialUtility.CanShowOtherUserMemorialEffect);
    }

    public override UniTask StopAnimation()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        TailCall(Sekai.CustomProfile.LeaderCardContentView.StopMovieAsync);
    }

    private UniTask StopMovieAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CardMemorialImageCoverMoviePlayer.StopAsync(/* … */);
        return Result();

    B4:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B6:
        if (w8 == 0) goto B15;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        if (w8 == 0) goto B17;
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B17:
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 3.
}
