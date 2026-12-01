// Sekai.CharacterArchiveVoicePlayDialog
namespace Sekai;

class CharacterArchiveVoicePlayDialog
{
    public CharacterArchiveVoicePlayDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    protected override void CloseProcess()
    {
        if (x0 == 0) goto B11;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B7:
        if (w8 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        SoundManager.StopVoice(/* … */);

    B10:
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    private IReadOnlyList<string> CreateDownloadAssetBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        _ = CharacterArchive.Voice.CharacterArchiveVoicePlayDialogViewData.IsPair;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x8 != 0) goto B16;
        goto B17;

    B12:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x20 == 0) goto B17;

    B16:
        UnresolvedCall();
        return Result();

    B17:
        UnresolvedCall();
    }

    public void Initialize(CharacterArchiveVoicePlayDialogViewData dialogViewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CharacterArchiveVoicePlayDialog.SetupView(/* … */);
        UnresolvedCall();
        CharacterArchiveVoicePlayDialog.CreateDownloadAssetBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CharacterArchiveVoicePlayDialog.InitializeAsset(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    private UniTask InitializeAsset(IReadOnlyList<string> assetBundleNames, Action onFailed)
    {
        // Async MoveNext: 3180 bytes, 218 blocks, 87 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.CharacterArchive.Voice.CharacterArchiveVoicePlayDialogViewData.get_IsPair x1
        // Async call: Sekai.CharacterArchive.Voice.VoiceAssetInfo.get_ShouldDownloadAssetBundle x2
        // Async call: Sekai.SoundManager.IsLoadedSoundBundle x2
        // Async call: Sekai.SoundManager.LoadSoundBundle x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 5, 3336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnClickPauseButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        SoundManager.PausePlayback(/* … */);
        if (x0 == 0) goto B18;
        // cmp w20, #1
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B18;
        // cmp w20, #1
        TailCall(Sekai.UI.CustomButton.SetActive);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        goto B10;

    B18:
        UnresolvedCall();
    }

    private void OnClickPlayButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        SoundManager.ResumePlayback(/* … */);
        if (x0 == 0) goto B25;
        // cmp w20, #1
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B25;
        // cmp w20, #1
        TailCall(Sekai.UI.CustomButton.SetActive);

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B25;
        // cmp w20, #1
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B25;
        // cmp w20, #1
        UI.CustomButton.SetActive(/* … */);
        return;

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B15:
        if (w8 == 0) goto B23;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        return;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B25:
        UnresolvedCall();
    }

    private void OnFailedInitializeAsset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnFinishVoice()
    {
        if (x0 == 0) goto B3;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B3:
        UnresolvedCall();
    }

    private UniTask PlayPairVoice()
    {
        // Async MoveNext: 2336 bytes, 145 blocks, 57 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.SoundManager.PlayVoice x2
        // Async call: Sekai.UI.CustomButton.SetActive x2
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 6, 2396 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlaySingleVoice()
    {
        // Async MoveNext: 1392 bytes, 85 blocks, 34 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.SoundManager.PlayVoice x1
        // Async call: Sekai.UI.CustomButton.SetActive x2
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 4, 1428 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayVoice()
    {
        // Async MoveNext: 2456 bytes, 147 blocks, 63 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.CharacterArchive.Voice.CharacterArchiveVoicePlayDialogViewData.get_IsPair x1
        // Async call: Sekai.UI.CustomButton.SetActive x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 2484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayVoiceCue(string cueName, Action onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.PlayVoice(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private ICharacterArchiveVoicePlayTextView SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B9;
        if (w9 != 0) goto B12;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        CharacterArchive.Voice.CharacterArchiveVoicePlaySingleTextView.Initialize(/* … */);
        if (x0 == 0) goto B24;
        CharacterArchive.Voice.CharacterArchiveVoicePlayPairTextView.Hide(/* … */);
        return Result();

    B9:
        if (x0 == 0) goto B24;
        CharacterArchive.Voice.CharacterArchiveVoicePlayPairTextView.Initialize(/* … */);
        if (x0 == 0) goto B24;
        CharacterArchive.Voice.CharacterArchiveVoicePlaySingleTextView.Hide(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();
    }

    private void StopVoice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B4:
        if (w8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.SoundManager.StopVoice);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Input.GetMouseButtonDown(/* … */);
        if (w0 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnityEngine.Input.GetTouch(/* … */);
        _ = UnityEngine.Touch.position;
        _ = UnityEngine.Camera.main;
        if (x0 == 0) goto B19;
        UnityEngine.Camera.ScreenPointToRay(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Physics2D.Raycast(/* … */);
        UnityEngine.RaycastHit2D.op_Implicit(/* … */);
        if (w0 == 0) goto B17;
        _ = UnityEngine.RaycastHit2D.collider;
        if (w9 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B17;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B12:
        _ = UnityEngine.RaycastHit2D.collider;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.Object.GetInstanceID(/* … */);
        // cmp w20, w0
        if (ArmCondition.EQ) goto B18;

    B17:
        CallIndirect(x9);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void UpdateDisplay()
    {
        if (x0 == 0) goto B3;
        // cmp w20, #1
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B3;
        // cmp w20, #1
        TailCall(Sekai.UI.CustomButton.SetActive);

    B3:
        UnresolvedCall();
    }

    public void UpdateVoice(CharacterArchiveVoicePlayDialogViewData dialogViewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CharacterArchiveVoicePlayDialog.SetupView(/* … */);
        UnresolvedCall();
        CharacterArchiveVoicePlayDialog.CreateDownloadAssetBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CharacterArchiveVoicePlayDialog.InitializeAsset(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask WaitInitialize(UniTask voicePlayTask)
    {
        // Async MoveNext: 1804 bytes, 109 blocks, 46 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 2012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
