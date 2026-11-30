// Sekai.AchivedMissionNoticeCell
namespace Sekai;

class AchivedMissionNoticeCell
{
    public AchivedMissionNoticeCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Refresh(string text, bool isExMission)
    {
        if (x0 == 0) goto B2;
        UI.CustomTextMesh.SetText(/* … */);
        TailCall(Sekai.AchivedMissionNoticeCell.SetupIconObject);

    B2:
        UnresolvedCall();
    }

    private void SetupIconObject(bool isExMission)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

}
