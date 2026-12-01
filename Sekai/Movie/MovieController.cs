// Sekai.Movie.MovieController
namespace Sekai.Movie;

class MovieController
{
    public MovieController(string key, GameObject gameObject, MovieData movieData, Shader shader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<Movie.Player.MoviePlayer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Movie.Player.MoviePlayerState>(/* … */);
        TailCall(Unresolved);
    }

}
