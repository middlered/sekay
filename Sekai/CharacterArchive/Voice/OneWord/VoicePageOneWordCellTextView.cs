// Sekai.CharacterArchive.Voice.OneWord.VoicePageOneWordCellTextView
namespace Sekai.CharacterArchive.Voice.OneWord;

class VoicePageOneWordCellTextView
{
    public VoicePageOneWordCellTextView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Sekai.CharacterArchive.Voice.OneWord.IVoicePageOneWordCellView.Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.OneWord.IVoicePageOneWordCellView.SetViewData(VoicePageOneWordCellViewData viewData)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.Voice.OneWord.IVoicePageOneWordCellView.Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
