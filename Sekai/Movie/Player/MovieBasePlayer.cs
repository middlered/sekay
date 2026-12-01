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

    protected UniTask<bool> WaitStatus(Player.Status checkStatus, float timeoutSeconds = 0)
    {
        // Async MoveNext: 1176 bytes, 63 blocks, 23 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Generated implementations: 3, 1868 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected bool get_IsCriStatusUpdatable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.get_isActiveAndEnabled);

    B8:
        UnresolvedCall();
    }

}
