// Sekai.Movie.Player.MovieBasePlayer
namespace Sekai.Movie.Player;

class MovieBasePlayer
{
    protected MovieBasePlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    protected void SetMovieFile(string movieFile, Player.SetMode mode)
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        CriWare.CriMana.Player.SetFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Movie.Player.MoviePlayerException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    protected UniTask WaitStatus(Player.Status checkStatus)
    {
        // Async MoveNext: 1120 bytes, 62 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1464 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
