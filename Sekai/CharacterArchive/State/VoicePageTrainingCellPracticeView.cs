// Sekai.CharacterArchive.State.VoicePageTrainingCellPracticeView
namespace Sekai.CharacterArchive.State;

class VoicePageTrainingCellPracticeView
{
    public VoicePageTrainingCellPracticeView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Sekai.CharacterArchive.State.IVoicePageTrainingCellView.Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.State.IVoicePageTrainingCellView.SetViewData(VoicePageTrainingCellViewData viewData)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        UnresolvedCall();
    }

    private void Sekai.CharacterArchive.State.IVoicePageTrainingCellView.Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
