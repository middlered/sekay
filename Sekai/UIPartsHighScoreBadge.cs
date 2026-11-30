// Sekai.UIPartsHighScoreBadge
namespace Sekai;

class UIPartsHighScoreBadge
{
    public UIPartsHighScoreBadge()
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

    public void Setup(int highScore)
    {
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B2;
        UI.CustomTextMesh.SetText(/* … */);
        return;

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

}
