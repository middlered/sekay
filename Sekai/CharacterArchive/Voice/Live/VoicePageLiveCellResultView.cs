// Sekai.CharacterArchive.Voice.Live.VoicePageLiveCellResultView
namespace Sekai.CharacterArchive.Voice.Live;

class VoicePageLiveCellResultView
{
    public VoicePageLiveCellResultView()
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
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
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
