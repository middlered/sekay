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
        if (x1 == 0) goto B4;
        if (w8 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.MobAvatar.ChangeState);

    B3:
        return;

    B4:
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
