// Sekai.Core.BundleTimeLineMovieData
namespace Sekai.Core;

class BundleTimeLineMovieData
{
    public BundleTimeLineMovieData()
    {
        TailCall(System.Object..ctor);
    }

    public string get_MovieName()
    {
        return Result();
    }

    public List<BundleSeekMovieData> get_SeekMovieDatas()
    {
        return Result();
    }

    public void set_MovieName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_SeekMovieDatas(List<BundleSeekMovieData> value)
    {
        TailCall(Unresolved);
    }

}
