// Sekai.TeamInfoView
namespace Sekai;

class TeamInfoView
{
    public TeamInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Refresh(int eventId, int teamId, string partyName, int winCount)
    {
        EventUtility.GetTeamFlagTexture(/* … */);
        if (x22 == 0) goto B5;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        // cmp w19, #1
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w19, #0x63
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public float get_Alpha()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.get_alpha);

    B2:
        UnresolvedCall();
    }

    public void set_Alpha(float value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

}
