// Sekai.MusicScoreMaker.OutGame.MusicScoreBannedException
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreBannedException
{
    public MusicScoreBannedException()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(System.Exception..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(System.Exception..ctor);
    }

    public MusicScoreBannedException(string message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.Exception..ctor);
    }

    public MusicScoreBannedException(string message, Exception innerException)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.Exception..ctor);
    }

}
