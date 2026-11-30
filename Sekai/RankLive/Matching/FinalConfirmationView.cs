// Sekai.RankLive.Matching.FinalConfirmationView
namespace Sekai.RankLive.Matching;

class FinalConfirmationView
{
    public FinalConfirmationView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        if (x8 == 0) goto B3;
        Multiplay.MultiLiveUtility.RemoveStampScreen(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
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
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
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

    public UniTask ShowAsync(MasterMusicDifficulty masterMusicDifficulty, MasterMusicAll masterMusicAll, MasterMusicVocal masterMusicVocal, RankLivePlayerInfoPayload myInfo, RankLivePlayerInfoPayload opponentInfo, CancellationToken ctx)
    {
        // Async MoveNext: 1956 bytes, 114 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.ApplicationLocalSettings.get_DefaultMusicType x1
        // Async call: Sekai.LiveModeButton.SetupLiveMode x1
        // Async call: Sekai.MasterMusicAllModel..ctor x1
        // Async call: Sekai.MusicUtility.TryGetMusicVideoCharactersFrom x1
        // Async call: Sekai.OriginalMemberButton.RemoveIcon x1
        // Async call: Sekai.OriginalMemberButton.SetIcon x1
        // Async call: Sekai.RankLive.Matching.FinalConfirmationView.UpdatePlayerStatus x2
        // Async call: Sekai.RankLive.Matching.StampOrganizer.SetStampPointData x1
        // Async call: Sekai.RankLive.Matching.StampOrganizer.SetupStampScreen x1
        // Async call: Sekai.RankMatchUtility.GetAssetFileName x2
        // Async call: Sekai.RankMatchUtility.GetCardCutOutAssetBundleName x2
        // Async call: Sekai.UI.CustomTextMesh.SetText x2
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x2
        // Async call: System.Int64.ToString x2
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.GameObject.SetActive x3
        // Generated implementations: 2, 1968 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 0)) == 0) goto B11;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w21 != 0) goto B14;

    B6:
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 != 0) goto B18;
        goto B22;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w21 == 0) goto B6;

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
        if ((w19 & (1UL << 0)) != 0) goto B21;
        if (x19 == 0) goto B22;
        CallIndirect(x9);
        TailJumpIndirect(x2);

    B21:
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

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B14;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:

    B14:
        if (x21 == 0) goto B19;
        CallIndirect(x9);
        if (w20 == 0) goto B3;
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    public void UpdateTimerGauge(float ratio)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B2:
        UnresolvedCall();
    }

    public bool get_InteractableOpenStampButton()
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B3;
        TailCall(Sekai.ScreenLayerStamp.get_InteractableOpenButton);

    B3:
        return Result();

    B4:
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
        if (x21 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B4:
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenLayerStamp.set_InteractableOpenButton);

    B9:
        UnresolvedCall();
    }

    private void set_IsReady(bool value)
    {
        return;
    }

}
