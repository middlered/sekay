// Sekai.CharacterArchive.Voice.Live.VoicePageLiveCellCutInNormalView
namespace Sekai.CharacterArchive.Voice.Live;

class VoicePageLiveCellCutInNormalView
{
    public VoicePageLiveCellCutInNormalView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Sekai.CharacterArchive.Voice.Live.IVoicePageLiveCellView.Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.Live.IVoicePageLiveCellView.SetViewData(VoicePageLiveCellViewData viewData)
    {
        if (x1 == 0) goto B7;
        if (x21 == 0) goto B7;
        UIPartsCharacterIconConfigurationFactory.Create(/* … */);
        if (x0 == 0) goto B7;
        UIPartsCharacterIcon.Setup(/* … */);
        if (x0 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.Live.IVoicePageLiveCellView.Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
