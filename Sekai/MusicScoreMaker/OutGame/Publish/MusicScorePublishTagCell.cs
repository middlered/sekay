// Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishTagCell
namespace Sekai.MusicScoreMaker.OutGame.Publish;

class MusicScorePublishTagCell
{
    public MusicScorePublishTagCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x8 == 0) goto B2;
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);

    B2:
        TailCall(Unresolved);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x8 == 0) goto B2;
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);

    B2:
        TailCall(Unresolved);
    }

    private void OnRemoveButtonClicked()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void Setup(int tagId, string tagName, Action<int> onRemoveClicked)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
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
