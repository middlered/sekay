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
        goto B25;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B15:
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<CriWare.CriMana.Player.ShaderDispatchCallback>(/* … */);
        if (x22 == 0) goto B23;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        Movie.Player.MoviePlayer.Initialize(/* … */);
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
        if (x1 == 0) goto B3;
        TailCall(Sekai.Movie.Player.MoviePlayer.SetMovieMemory);

    B3:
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
        // Async MoveNext: 1380 bytes, 75 blocks, 27 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: CriWare.CriMana.Player.Prepare x1
        // Async call: Sekai.Movie.Player.MovieBasePlayer.WaitStatus x1
        // Async call: Sekai.Movie.Player.MoviePlayer.WaitStopCompletionIfStopProcessing x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Behaviour.get_isActiveAndEnabled x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1472 bytes total.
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
        // Async MoveNext: 1380 bytes, 75 blocks, 27 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: CriWare.CriMana.Player.PrepareForRendering x1
        // Async call: Sekai.Movie.Player.MovieBasePlayer.WaitStatus x1
        // Async call: Sekai.Movie.Player.MoviePlayer.WaitStopCompletionIfStopProcessing x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Behaviour.get_isActiveAndEnabled x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1472 bytes total.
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

    public bool ReleaseMemoryBuffer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B10;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B8:
        _ = Movie.Player.MoviePlayer.Status;
        if (w0 == 0) goto B10;
        return Result();

    B10:
        if (x8 == 0) goto B19;
        if (x20 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        System.IntPtr.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.Runtime.InteropServices.Marshal.FreeHGlobal(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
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

    public UniTask<bool> SeekAndPrepareForRendering(int frameNumber)
    {
        // Async MoveNext: 1656 bytes, 98 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.WriteLog x2
        // Async call: CriWare.CriMana.Player.PrepareForRendering x1
        // Async call: CriWare.CriMana.Player.SetSeekPosition x1
        // Async call: CriWare.CriMana.Player.StopForSeek x1
        // Async call: Sekai.Movie.Player.MovieBasePlayer.WaitStatus x2
        // Async call: System.String.Concat x2
        // Async call: UnityEngine.Behaviour.get_isActiveAndEnabled x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1748 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetMovieMemory(MovieMemoryBuffer buffer)
    {
        if (x8 == 0) goto B5;
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B5;
        CriWare.CriMana.Player.SetData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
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

    private void StopForSeek()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(CriWare.CriMana.Player.StopForSeek);

    B3:
        UnresolvedCall();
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

    private UniTask<bool> WaitStopCompletionIfStopProcessing(string callerName)
    {
        // Async MoveNext: 980 bytes, 52 blocks, 19 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: CriWare.CriMana.Player.get_status x1
        // Async call: Sekai.Movie.Player.MovieBasePlayer.WaitStatus x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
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
