// Sekai.Movie.MovieController
namespace Sekai.Movie;

class MovieController
{
    public MovieController(string key, GameObject gameObject, MovieData movieData, Shader shader, bool ownsAssetBundleRef = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<Movie.Player.MoviePlayer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public bool TryMarkAssetBundleRefReturned()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        if ((w8 & (1UL << 0)) == 0) goto B3;

    B2:
        return Result();

    B3:
        return Result();
    }

    public bool get_IsAssetBundleRefReturned()
    {
        return Result();
    }

    private void set_IsAssetBundleRefReturned(bool value)
    {
        return;
    }

}
