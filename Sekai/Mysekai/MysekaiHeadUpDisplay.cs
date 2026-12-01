// Sekai.Mysekai.MysekaiHeadUpDisplay
namespace Sekai.Mysekai;

class MysekaiHeadUpDisplay
{
    public MysekaiHeadUpDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Clear()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B3:
        UnresolvedCall();
    }

    public void Initialize(MysekaiUniqueID id, Action action)
    {
        UnresolvedCall();
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.Mysekai.HeadUpDisplayBase.Setup);
    }

}
