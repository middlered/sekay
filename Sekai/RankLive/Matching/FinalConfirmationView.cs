// Sekai.RankLive.Matching.FinalConfirmationView
namespace Sekai.RankLive.Matching;

class FinalConfirmationView
{
    public FinalConfirmationView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private CardMemorialImageCoverMoviePlayer CreateMoviePlayer(CustomRawImage rawImage, CriMoviePlayer criMoviePlayer)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (x19 == 0) goto B10;
        CriMoviePlayer.Deactivate(/* … */);

    B10:
        return Result();

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B12:
        UnresolvedCall();
        CallConstructor<CardMemorialImageCoverMoviePlayer>(/* … */);
        if (x21 == 0) goto B14;
        CardMemorialImageCoverMoviePlayer.SetMoviePlayer(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    public UniTask HideAsync()
    {
        // Async MoveNext: 1220 bytes, 77 blocks, 31 conditional branches.
        // Async call: Sekai.Multiplay.MultiLiveUtility.RemoveStampScreen x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnDestroy()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private UniTask PlayMemorialAnimationAsync(CardMemorialImageCoverMoviePlayer player, int cardId, bool shouldPlayMemorialAnimation, CancellationToken ct)
    {
        // Async MoveNext: 1120 bytes, 69 blocks, 29 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.PlayAsync x1
        // Async call: Sekai.CardMemorialMovieDataCreator..ctor x1
        // Async call: Sekai.CardMemorialMovieDataCreator.Create x1
        // Async call: Sekai.MasterDataManager.GetMasterCard x1
        // Generated implementations: 2, 1132 bytes total.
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

    private UniTask PlayMemorialAnimationsAsync()
    {
        // Async MoveNext: 2788 bytes, 152 blocks, 66 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.RankLive.Matching.FinalConfirmationView.CreateMoviePlayer x2
        // Async call: Sekai.UI.UITextureLoader.get_RawImage x2
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 2800 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetInteractiveUiActive(bool active)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetIsReady(PlayerStep playerStep)
    {
        // cmp w1, #3
        return;
    }

    public void SetVocalId(int vocalId)
    {
        return;
    }

    public void SetupLiveMode()
    {
        if (x9 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailCall(Sekai.LiveModeButton.SetupLiveMode);

    B3:
        UnresolvedCall();
    }

    public void SetupTimer(int initSecond)
    {
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B3;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public void Show()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public UniTask ShowAsync(MasterMusicDifficulty masterMusicDifficulty, MasterMusicAll masterMusicAll, MasterMusicVocal masterMusicVocal, RankLivePlayerInfoPayload myInfo, RankLivePlayerInfoPayload opponentInfo, CancellationToken ctx)
    {
        // Async MoveNext: 2168 bytes, 120 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.ApplicationLocalSettings.get_DefaultMusicType x1
        // Async call: Sekai.CardMemorialUtility.CanPlayMemorialAnimation x2
        // Async call: Sekai.LiveModeButton.SetupLiveMode x1
        // Async call: Sekai.MasterMusicAllModel..ctor x1
        // Async call: Sekai.MusicUtility.TryGetMusicVideoCharactersFrom x1
        // Async call: Sekai.OriginalMemberButton.RemoveIcon x1
        // Async call: Sekai.OriginalMemberButton.SetIcon x1
        // Async call: Sekai.RankLive.Matching.FinalConfirmationView.Show x1
        // Async call: Sekai.RankLive.Matching.FinalConfirmationView.UpdatePlayerStatus x2
        // Async call: Sekai.RankLive.Matching.StampOrganizer.SetStampPointData x1
        // Async call: Sekai.RankLive.Matching.StampOrganizer.SetupStampScreen x1
        // Async call: Sekai.RankMatchUtility.GetAssetFileName x2
        // Async call: Sekai.RankMatchUtility.GetCardCutOutAssetBundleName x2
        // Async call: Sekai.UI.CustomTextMesh.SetText x2
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x2
        // Async call: System.Int64.ToString x2
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 2180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask StopMemorialAnimationsAsync()
    {
        // Async MoveNext: 1716 bytes, 107 blocks, 47 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.StopAsync x2
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1728 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateBottomUIAlpha(float alpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public void UpdatePlayerStatus(bool isMine, bool isReady)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        // cmp w19, #0
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        // cmp w19, #0
        if (w21 == 0) goto B14;
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 != 0) goto B18;
        goto B22;

    B14:
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;

    B18:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w19 & (1UL << 0)) != 0) goto B27;
        if (x19 == 0) goto B22;
        CallIndirect(x9);
        TailJumpIndirect(x2);

    B27:
        return;

    B22:
        UnresolvedCall();
    }

    public void UpdateTimer(int second, bool isWarn)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B6:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w20, #0
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x21 == 0) goto B19;
        CallIndirect(x9);
        if (w20 == 0) goto B25;
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.PlaySEOneShot(/* … */);

    B25:
        return;

    B19:
        UnresolvedCall();
    }

    public void UpdateTimerGauge(float ratio)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B5:
        UnresolvedCall();
    }

    public bool get_InteractableOpenStampButton()
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenLayerStamp.get_InteractableOpenButton);

    B13:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool get_IsOriginalMember()
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(Sekai.OriginalMemberButton.get_IsCheckOn);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool get_IsReady()
    {
        return Result();
    }

    public LiveModeButton get_LiveModeButton()
    {
        return Result();
    }

    public int get_SelectedVocalId()
    {
        return Result();
    }

    public void set_InteractableOpenStampButton(bool value)
    {
        if (x21 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w8 == 0) goto B29;

    B26:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B27:
        return;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B7:
        if (x0 == 0) goto B31;
        TailCall(Sekai.ScreenLayerStamp.set_InteractableOpenButton);

    B31:
        UnresolvedCall();
    }

    private void set_IsReady(bool value)
    {
        return;
    }

}
