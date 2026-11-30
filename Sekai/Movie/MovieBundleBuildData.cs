// Sekai.Movie.MovieBundleBuildData
namespace Sekai.Movie;

class MovieBundleBuildData
{
    public MovieBundleBuildData()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public List<MovieBundleData> get_MovieBundleDatas()
    {
        return Result();
    }

    public long get_Totalbyte()
    {
        return Result();
    }

    public void set_MovieBundleDatas(List<MovieBundleData> value)
    {
        TailCall(Unresolved);
    }

    public void set_Totalbyte(long value)
    {
        return;
    }

}
