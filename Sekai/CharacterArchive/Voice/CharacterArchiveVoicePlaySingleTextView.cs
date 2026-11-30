// Sekai.CharacterArchive.Voice.CharacterArchiveVoicePlaySingleTextView
namespace Sekai.CharacterArchive.Voice;

class CharacterArchiveVoicePlaySingleTextView
{
    public CharacterArchiveVoicePlaySingleTextView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private float GetMarqueeTargetWidth(RectTransform marqueeTarget)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Initialize(string phrase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UI.UIPartsMarquee.NeedsMarqueeMoveWidth(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.UIPartsMarquee.Init);

    B8:
        if (x0 == 0) goto B12;
        _ = UI.CustomTextMesh.RectTransform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B12;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B12:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.ICharacterArchiveVoicePlayTextView.Play()
    {
        if (x0 == 0) goto B5;
        UI.UIPartsMarquee.NeedsMarqueeMoveWidth(/* … */);
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsMarquee.set_EnableMarquee);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private bool Sekai.CharacterArchive.Voice.ICharacterArchiveVoicePlayTextView.get_IsFinishedInitialize()
    {
        return Result();
    }

}
