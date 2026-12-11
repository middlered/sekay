// Sekai.CharacterArchive.Voice.CharacterArchiveVoicePlayPairTextView
namespace Sekai.CharacterArchive.Voice;

class CharacterArchiveVoicePlayPairTextView
{
    public CharacterArchiveVoicePlayPairTextView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private float GetContentsWidth(RectTransform marqueeTarget)
    {
        if (x0 == 0) goto B5;
        _ = CharacterArchive.Voice.VoicePlayWindowCharacterIconText.ContentsWidth;
        if (x0 == 0) goto B5;
        _ = CharacterArchive.Voice.VoicePlayWindowCharacterIconText.ContentsWidth;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Initialize(CharacterArchiveVoicePlayDialogVoiceConfiguration firstVoiceConfiguration, CharacterArchiveVoicePlayDialogVoiceConfiguration secondVoiceConfiguration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UI.UIPartsMarquee.set_EnableMarquee(/* … */);
        if (x0 == 0) goto B10;
        CharacterArchive.Voice.VoicePlayWindowCharacterIconText.Initialize(/* … */);
        if (x0 == 0) goto B10;
        CharacterArchive.Voice.VoicePlayWindowCharacterIconText.Initialize(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private UniTask InitializeTextPosition()
    {
        // Async MoveNext: 1628 bytes, 110 blocks, 40 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.UI.UIPartsMarquee.Disable x1
        // Async call: Sekai.UI.UIPartsMarquee.Enable x1
        // Async call: Sekai.UI.UIPartsMarquee.NeedsMarqueeMoveWidth x1
        // Async call: Sekai.UI.UIPartsMarquee.SetEnabledMask x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.RectTransform.get_rect x2
        // Async call: UnityEngine.RectTransform.set_anchoredPosition x2
        // Generated implementations: 3, 1712 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void Sekai.CharacterArchive.Voice.ICharacterArchiveVoicePlayTextView.Play()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UI.UIPartsMarquee.NeedsMarqueeMoveWidth(/* … */);
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.UIPartsMarquee.set_EnableMarquee);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private bool Sekai.CharacterArchive.Voice.ICharacterArchiveVoicePlayTextView.get_IsFinishedInitialize()
    {
        return Result();
    }

    private void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
