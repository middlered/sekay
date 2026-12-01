// Sekai.MusicScoreMaker.OutGame.MusicScoreTagCell
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreTagCell
{
    public MusicScoreTagCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public float GetTextWidth()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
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

    public void Setup(string tagName)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B2:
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

    public float get_OffsetX()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.RectTransform.get_anchoredPosition);

    B2:
        UnresolvedCall();
    }

}
