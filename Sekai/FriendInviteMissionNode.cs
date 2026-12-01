// Sekai.FriendInviteMissionNode
namespace Sekai;

class FriendInviteMissionNode
{
    public FriendInviteMissionNode()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetVisible(bool isVisible)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(bool showsCover)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void UpdateView(bool showsCover)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public bool get_HasTargetRequirement()
    {
        // cmp w8, #0
        return Result();
    }

    public int get_TargetRequirement()
    {
        return Result();
    }

}
