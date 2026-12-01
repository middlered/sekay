// Sekai.Movie.Player.MoviePlayer
namespace Sekai.Movie.Player;

class MoviePlayer
{
    public MoviePlayer(string key, GameObject gameObject, MovieData movieData, Shader shader)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B23;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        goto B24;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B10:
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B24:
        UnresolvedCall();
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B18;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B15:
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<CriWare.CriMana.Player.ShaderDispatchCallback>(/* … */);
        if (x22 == 0) goto B23;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Movie.Player.MovieBasePlayer.SetMovieFile(/* … */);
        return Result();

    B23:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    private void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Movie.Player.MovieBasePlayer.SetMovieFile(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void Pause()
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        CriWare.CriMana.Player.IsPaused(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(CriWare.CriManaMovieMaterialBase.Pause);

    B6:
        UnresolvedCall();
    }

    public void Play(bool isLoop)
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        CriWare.CriMana.Player.Loop(/* … */);
        if (x0 == 0) goto B4;
        TailCall(CriWare.CriManaMovieMaterialBase.Play);

    B4:
        UnresolvedCall();
    }

    public UniTask<bool> Prepare()
    {
        // Async MoveNext: 824 bytes, 42 blocks, 15 conditional branches.
        // Async call: CriWare.CriMana.Player.Prepare x1
        // Async call: Sekai.Movie.Player.MovieBasePlayer.WaitStatus x1
        // Async call: UnityEngine.Behaviour.get_isActiveAndEnabled x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 916 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<bool> PrepareForRendering()
    {
        // Async MoveNext: 824 bytes, 42 blocks, 15 conditional branches.
        // Async call: CriWare.CriMana.Player.PrepareForRendering x1
        // Async call: Sekai.Movie.Player.MovieBasePlayer.WaitStatus x1
        // Async call: UnityEngine.Behaviour.get_isActiveAndEnabled x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 916 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Resume()
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        CriWare.CriMana.Player.IsPaused(/* … */);
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(CriWare.CriManaMovieMaterialBase.Pause);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetSeekPosition(int frameNumber)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(CriWare.CriMana.Player.SetSeekPosition);

    B3:
        UnresolvedCall();
    }

    public UniTask<bool> Stop()
    {
        // Async MoveNext: 748 bytes, 36 blocks, 11 conditional branches.
        // Async call: CriWare.CriManaMovieMaterialBase.Stop x1
        // Async call: Sekai.Movie.Player.MovieBasePlayer.WaitStatus x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 840 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask WaitEnd()
    {
        // Async MoveNext: 732 bytes, 35 blocks, 13 conditional branches.
        // Async call: Sekai.Movie.Player.MovieBasePlayer.WaitStatus x1
        // Generated implementations: 2, 744 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public FrameInfo get_FrameInfo()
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
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(CriWare.CriMana.Player.get_frameInfo);

    B9:
        UnresolvedCall();
    }

    public MovieInfo get_MovieInfo()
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
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(CriWare.CriMana.Player.get_movieInfo);

    B9:
        UnresolvedCall();
    }

    public Player.Status get_Status()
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
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(CriWare.CriMana.Player.get_status);

    B9:
        UnresolvedCall();
    }

}
