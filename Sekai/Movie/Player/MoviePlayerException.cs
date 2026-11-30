// Sekai.Movie.Player.MoviePlayerException
namespace Sekai.Movie.Player;

class MoviePlayerException
{
    public MoviePlayerException()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B4;
        TailCall(System.Exception..ctor);

    B4:
        UnresolvedCall();
        TailCall(System.Exception..ctor);
    }

    public MoviePlayerException(string message, string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Exception>(/* … */);
        TailCall(Unresolved);
    }

}
