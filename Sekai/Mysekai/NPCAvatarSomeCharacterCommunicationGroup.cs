// Sekai.Mysekai.NPCAvatarSomeCharacterCommunicationGroup
namespace Sekai.Mysekai;

class NPCAvatarSomeCharacterCommunicationGroup
{
    public NPCAvatarSomeCharacterCommunicationGroup(List<NPCAvatarPresenter> npcAvatarPresenters)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Time.time;
        return Result();
    }

    public CancellationTokenSource get_CancellationTokenSource()
    {
        return Result();
    }

    public float get_ExecutedTime()
    {
        return Result();
    }

    public IReadOnlyList<NPCAvatarPresenter> get_NPCAvatarPresenters()
    {
        return Result();
    }

    public void set_ExecutedTime(float value)
    {
        return;
    }

}
