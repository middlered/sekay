// Sekai.Core.Streaming.MobHideState
namespace Sekai.Core.Streaming;

class MobHideState
{
    public MobHideState()
    {
        TailCall(System.Object..ctor);
    }

    public void Execute(MobAvatar mobAvatar)
    {
        if (x1 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.Core.Streaming.MobAvatar.ChangeState);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Init(MobAvatar mobAvatar)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void Uninit(MobAvatar mobAvatar)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

}
