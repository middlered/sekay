// Sekai.CardThumbnailArea
namespace Sekai;

class CardThumbnailArea
{
    public CardThumbnailArea()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyMovieScale()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x8, x1
        if (ArmCondition.NE) goto B17;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        // cmp x8, x1
        if (ArmCondition.NE) goto B16;
        _ = UnityEngine.RectTransform.rect;
        if (x19 == 0) goto B15;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B14;
        // fcmp s9, #0.0
        if (ArmCondition.LS) goto B14;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B14;
        // fcmp s1, #0.0
        if (ArmCondition.LS) goto B14;
        TailCall(UnityEngine.Transform.set_localScale);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private static CardMemorialMoviePlayerData CreateMovieData(CardViewDataBase viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x19 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<CardMemorialMovieDataCreator>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Sekai.CardMemorialMovieDataCreator.Create);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private UniTask EnqueueRun(Func<UniTask> run)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = Cysharp.Threading.Tasks.UniTaskCompletionSource.Task;
        goto B7;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:

    B7:
        UnresolvedCall();
        CallConstructor<Cysharp.Threading.Tasks.UniTaskCompletionSource>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        if (x21 == 0) goto B11;
        _ = Cysharp.Threading.Tasks.UniTaskCompletionSource.Task;
        return Result();

    B11:
        UnresolvedCall();
    }

    private UniTask RestartMovieAsync(CardMemorialMoviePlayerData movieData, CancellationToken ct)
    {
        // Async MoveNext: 1772 bytes, 118 blocks, 49 conditional branches.
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.PlayAsync x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.StopAsync x1
        // Async call: Sekai.UIPartsCardIllustMemorialAnimation.Activate x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 1784 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTaskVoid RunAfterAsync(UniTask previous, Func<UniTask> run, UniTaskCompletionSource completion)
    {
        // Async MoveNext: 1812 bytes, 112 blocks, 46 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.TrySetResult x1
        // Generated implementations: 2, 1824 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void Setup(CardViewDataBase viewData)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UIPartsCardSmallStill.Setup(/* … */);
        CardThumbnailArea.SetupCardMemorialImageCoverMoviePlayer(/* … */);
        if (x8 == 0) goto B21;
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        UnresolvedCall();
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        if (x22 == 0) goto B22;
        if (w8 == 0) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B22;
        _ = CardViewDataBase.IsMemorialized;
        if (w0 == 0) goto B18;
        _ = CardViewDataBase.ShouldPlayMemorialAnimation;
        if (w0 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<CardMemorialMovieDataCreator>(/* … */);
        if (x22 == 0) goto B22;
        CardMemorialMovieDataCreator.Create(/* … */);
        goto B19;

    B18:

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = System.Threading.CancellationTokenSource.Token;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.CardThumbnailArea.EnqueueRun);

    B21:
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    private void SetupCardMemorialImageCoverMoviePlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return;

    B4:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B8:
        if (w8 == 0) goto B23;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B15:
        if (x0 == 0) goto B25;
        UIPartsCardIllustMemorialAnimation.Setup(/* … */);
        CardThumbnailArea.ApplyMovieScale(/* … */);
        if (x0 == 0) goto B25;
        _ = UIPartsCardSmallStill.ThumbnailImage;
        UnresolvedCall();
        CallConstructor<CardMemorialImageCoverMoviePlayer>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        CardMemorialImageCoverMoviePlayer.SetMoviePlayer(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B25;
        TailCall(Unresolved);

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B25:
        UnresolvedCall();
    }

    private static bool ShouldPlayMemorialAnimation(CardViewDataBase viewData)
    {
        if (x0 == 0) goto B5;
        _ = CardViewDataBase.IsMemorialized;
        if (w0 == 0) goto B4;
        _ = CardViewDataBase.ShouldPlayMemorialAnimation;
        if (w0 == 0) goto B4;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public UniTask StopMovieAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.CardThumbnailArea.EnqueueRun);
    }

    private UniTask StopMovieCoreAsync()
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

    public void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.CardThumbnailArea.EnqueueRun);
    }

    private UniTask UnloadCoreAsync()
    {
        // Async MoveNext: 1068 bytes, 71 blocks, 31 conditional branches.
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.StopAsync x1
        // Async call: Sekai.UIPartsCardSmallStill.Unload x1
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateMasterLevel(CardViewDataBase viewData)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsCardSmallStill.UpdateMasterLevel);

    B2:
        UnresolvedCall();
    }

}
