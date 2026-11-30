// Sekai.LivePerformance.CriAtomTimelinePreviewer.PlayerSource
namespace Sekai.LivePerformance;

class CriAtomTimelinePreviewer.PlayerSource
{
    public PlayerSource(CriAtomEx3dListener listener)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomExPlayer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomEx3dSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        CriWare.CriAtomEx3dSource.SetPosition(/* … */);
        if (x0 == 0) goto B8;
        CriWare.CriAtomEx3dSource.Update(/* … */);
        if (x0 == 0) goto B8;
        CriWare.CriAtomExPlayer.Set3dSource(/* … */);
        if (x0 == 0) goto B8;
        CriWare.CriAtomExPlayer.Set3dListener(/* … */);
        if (x0 == 0) goto B8;
        TailCall(CriWare.CriAtomExPlayer.UpdateAll);

    B8:
        UnresolvedCall();
    }

}
