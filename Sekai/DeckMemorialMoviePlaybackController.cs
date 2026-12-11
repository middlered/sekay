// Sekai.DeckMemorialMoviePlaybackController
namespace Sekai;

class DeckMemorialMoviePlaybackController
{
    public DeckMemorialMoviePlaybackController(ImageCoverMoviePlayerContainer container, Func<bool> isUpdateSuppressed)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private static string[] BuildPlayerKeys(IReadOnlyList<DeckCardView> cardViews)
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
        if (x19 == 0) goto B52;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B12;

    B10:
        UnresolvedCall();

    B11:

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp x22, w0, sxtw
        if (ArmCondition.LT) goto B19;
        goto B51;

    B18:
        CallIndirect(x8);
        // cmp x22, w0, sxtw
        if (ArmCondition.GE) goto B51;

    B19:
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (w9 == 0) goto B28;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        goto B29;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B29:
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B36;
        goto B52;

    B35:
        CallIndirect(x8);
        if (x0 == 0) goto B52;

    B36:
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B44;
        goto B52;

    B43:
        CallIndirect(x8);
        if (x0 == 0) goto B52;

    B44:
        if (x8 == 0) goto B47;
        System.Int32.ToString(/* … */);
        if (x21 != 0) goto B48;
        goto B52;

    B47:
        if (x21 == 0) goto B52;

    B48:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B52;
        // cmp x22, x8
        if (ArmCondition.LO) goto B10;
        UnresolvedCall();

    B51:
        return Result();

    B52:
        UnresolvedCall();
    }

    private static HashSet<string> CollectActiveMovieCardKeys(string[] playerKeys)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B13;
        // cmp w8, #1
        if (x20 == 0) goto B9;
        if (ArmCondition.LT) goto B12;
        goto B7;

    B6:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B12;

    B7:
        if (x1 == 0) goto B6;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B6;

    B9:
        if (ArmCondition.LT) goto B12;

    B10:
        if (x9 != 0) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static void DeactivateInternalMoviePlayers(IReadOnlyList<DeckCardView> cardViews)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B31;
        goto B6;

    B4:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B29;
        goto B32;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.LT) goto B13;
        goto B31;

    B12:
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.GE) goto B31;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if (w9 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;
        goto B30;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B23:
        if (x9 == 0) goto B4;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;
        goto B4;

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B32;

    B29:
        DeckCardView.DeactivateInternalMoviePlayer(/* … */);

    B30:
        goto B6;

    B31:
        return;

    B32:
        UnresolvedCall();
    }

    private static void PlayMovies(IReadOnlyList<DeckCardView> cardViews, string[] playerKeys, CardMemorialImageCoverMoviePlayer[] players, CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B59;
        // cmp w8, #1
        if (ArmCondition.LT) goto B58;
        goto B7;

    B5:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B56;
        goto B59;

    B7:
        if (x8 == 0) goto B14;
        if (x22 == 0) goto B59;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B21;

    B14:
        if (x22 == 0) goto B59;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B25;

    B20:

    B21:
        CallIndirect(x8);
        // cmp x23, x8
        if (ArmCondition.HS) goto B60;
        if (x0 == 0) goto B59;
        DeckCardView.PlayMemorialMovie(/* … */);
        goto B57;

    B24:

    B25:
        CallIndirect(x8);
        if (w9 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B57;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B57;

    B29:
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B36;
        goto B59;

    B35:
        CallIndirect(x8);
        if (x0 == 0) goto B59;

    B36:
        if (x8 == 0) goto B57;
        if (x21 == 0) goto B59;
        // cmp x23, x8
        if (ArmCondition.HS) goto B60;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B52;

    B41:
        if (w8 == 0) goto B53;

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CP.LogUtility.LogError(/* … */);
        if (x9 == 0) goto B5;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B48;
        goto B5;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B52:
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B55:
        CallIndirect(x8);
        if (x0 == 0) goto B59;

    B56:
        DeckCardView.RestoreCoverImage(/* … */);

    B57:
        // cmp x23, x8
        if (ArmCondition.LT) goto B7;

    B58:
        return;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
    }

    private CardMemorialImageCoverMoviePlayer[] RentCoverPlayers(IReadOnlyList<DeckCardView> cardViews, string[] playerKeys)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B49;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        UnresolvedCall();
        if (x20 == 0) goto B42;
        goto B14;

    B11:
        // cmp x23, x8
        if (ArmCondition.HS) goto B50;
        UnresolvedCall();

    B13:

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp x23, w0, sxtw
        if (ArmCondition.LT) goto B21;
        goto B47;

    B20:
        CallIndirect(x8);
        // cmp x23, w0, sxtw
        if (ArmCondition.GE) goto B47;

    B21:
        // cmp x23, x8
        if (ArmCondition.HS) goto B50;
        if (x24 == 0) goto B13;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B30;
        goto B49;

    B29:
        CallIndirect(x8);
        if (x0 == 0) goto B49;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B37;
        goto B49;

    B36:
        CallIndirect(x8);
        if (x0 == 0) goto B49;

    B37:
        if (x25 == 0) goto B49;
        ImageCoverMoviePlayerContainer.RentCoverPlayer(/* … */);
        if (x22 == 0) goto B49;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B42:
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #0
        if (ArmCondition.GT) goto B49;

    B47:
        return Result();

    B48:
        CallIndirect(x8);
        // cmp w0, #0
        if (ArmCondition.LE) goto B47;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

    public void ResetState()
    {
        TailCall(Unresolved);
    }

    private static void RestoreCoverImagesForNonMovieCards(IReadOnlyList<DeckCardView> cardViews)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B39;
        goto B5;

    B4:

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.LT) goto B12;
        goto B38;

    B11:
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.GE) goto B38;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if (w9 == 0) goto B21;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B22;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B22:
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B29;
        goto B39;

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B39;

    B29:
        if (x8 != 0) goto B4;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B37;
        goto B39;

    B36:
        CallIndirect(x8);
        if (x0 == 0) goto B39;

    B37:
        DeckCardView.RestoreCoverImage(/* … */);
        goto B4;

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    private UniTaskVoid RunStopAsync(IReadOnlyList<DeckCardView> cardViews, UniTaskCompletionSource completionSource)
    {
        // Async MoveNext: 1248 bytes, 73 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.TrySetCanceled x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.TrySetException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.TrySetResult x1
        // Generated implementations: 2, 1260 bytes total.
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

    public UniTask StopAsync(IReadOnlyList<DeckCardView> cardViews)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B9;
        TailCall(Cysharp.Threading.Tasks.UniTaskCompletionSource.get_Task);

    B5:
        UnresolvedCall();
        CallConstructor<Cysharp.Threading.Tasks.UniTaskCompletionSource>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        if (x20 == 0) goto B9;
        _ = Cysharp.Threading.Tasks.UniTaskCompletionSource.Task;
        return Result();

    B9:
        UnresolvedCall();
    }

    private UniTask StopCoreAsync(IReadOnlyList<DeckCardView> cardViews)
    {
        // Async MoveNext: 2044 bytes, 151 blocks, 64 conditional branches.
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.Detach x1
        // Async call: Sekai.DeckCardView.RestoreCoverImage x1
        // Async call: Sekai.DeckMemorialMoviePlaybackController.Update x1
        // Async call: Sekai.ImageCoverMoviePlayerContainer.ReturnAll x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 2056 bytes total.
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

    public UniTask StopWithTimeoutAsync(IReadOnlyList<DeckCardView> cardViews)
    {
        // Async MoveNext: 2144 bytes, 125 blocks, 45 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.DeckMemorialMoviePlaybackController.StopAsync x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.String.Format x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 2156 bytes total.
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

    public void Update(IReadOnlyList<DeckCardView> targetCardViews)
    {
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B9;
        if (x21 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B14:
        return;
    }

    private UniTask UpdateAsync(IReadOnlyList<DeckCardView> targetCardViews)
    {
        // Async MoveNext: 2164 bytes, 140 blocks, 50 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.DeckCardView.RestoreCoverImage x1
        // Async call: Sekai.DeckMemorialMoviePlaybackController.BuildPlayerKeys x1
        // Async call: Sekai.DeckMemorialMoviePlaybackController.CollectActiveMovieCardKeys x1
        // Async call: Sekai.DeckMemorialMoviePlaybackController.PlayMovies x1
        // Async call: Sekai.DeckMemorialMoviePlaybackController.RentCoverPlayers x1
        // Async call: Sekai.DeckMemorialMoviePlaybackController.RestoreCoverImagesForNonMovieCards x1
        // Async call: Sekai.ImageCoverMoviePlayerContainer.ReturnInactive x1
        // Async call: Sekai.ImageCoverMoviePlayerContainer.Setup x1
        // Async call: Sekai.ImageCoverMoviePlayerContainer.WaitForPendingDisposesAsync x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Generated implementations: 2, 2176 bytes total.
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

}
