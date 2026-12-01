// Sekai.CharacterArchive.Voice.VoicePlayWindowCharacterIconText
namespace Sekai.CharacterArchive.Voice;

class VoicePlayWindowCharacterIconText
{
    public VoicePlayWindowCharacterIconText()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(CharacterArchiveVoicePlayDialogVoiceConfiguration configuration)
    {
        if (x1 == 0) goto B15;
        _ = CharacterArchive.Voice.CharacterArchiveVoicePlayDialogVoiceConfiguration.ShouldShowCharacterIcon;
        if (w0 == 0) goto B6;
        UIPartsSmallCharacterIconConfigurationFactory.Create(/* … */);
        if (x0 == 0) goto B15;
        UIPartsCharacterSmallIcon.Setup(/* … */);
        if (x0 == 0) goto B15;
        UIPartsCharacterSmallIcon.Show(/* … */);
        goto B20;

    B6:
        if (x0 == 0) goto B15;
        UIPartsCharacterSmallIcon.Hide(/* … */);

    B20:
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B15;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x20 == 0) goto B15;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private UniTask UpdateContentsSize()
    {
        // Async MoveNext: 744 bytes, 43 blocks, 15 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: UnityEngine.RectTransform.get_rect x1
        // Async call: UnityEngine.RectTransform.set_sizeDelta x1
        // Generated implementations: 2, 756 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public float get_ContentsWidth()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public bool get_IsFinishedInitialize()
    {
        return Result();
    }

    private void set_IsFinishedInitialize(bool value)
    {
        return;
    }

}
