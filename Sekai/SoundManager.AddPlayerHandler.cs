// Sekai.SoundManager.AddPlayerHandler
namespace Sekai;

class SoundManager.AddPlayerHandler
{
    public AddPlayerHandler(object object, IntPtr method)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B3;
        // cmp w22, #2
        if (ArmCondition.NE) goto B6;
        goto B7;

    B3:
        // cmp w22, #1
        if (ArmCondition.NE) goto B5;
        goto B7;

    B5:
        if (x20 == 0) goto B8;

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual IAsyncResult BeginInvoke(string playerName, bool enableAudioSyncedTimer, AsyncCallback callback, object object)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public virtual CriAtomExPlayer EndInvoke(IAsyncResult result)
    {
        TailCall(Unresolved);
    }

    public virtual CriAtomExPlayer Invoke(string playerName, bool enableAudioSyncedTimer)
    {
        TailJumpIndirect(x4);
    }

}
