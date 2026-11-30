// Sekai.CharacterArchive.Voice.Live.LiveCutInWordsView
namespace Sekai.CharacterArchive.Voice.Live;

class LiveCutInWordsView
{
    public LiveCutInWordsView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Initialize(Character2DModel character2DModel, string words)
    {
        UIPartsCharacterIconConfigurationFactory.Create(/* … */);
        if (x0 == 0) goto B3;
        UIPartsCharacterIcon.Setup(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
