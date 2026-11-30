// Sekai.Movie.MovieBundleData
namespace Sekai.Movie;

class MovieBundleData
{
    public MovieBundleData()
    {
        TailCall(System.Object..ctor);
    }

    public int get_Index()
    {
        return Result();
    }

    public string get_UsmFileName()
    {
        return Result();
    }

    public void set_Index(int value)
    {
        return;
    }

    public void set_UsmFileName(string value)
    {
        TailCall(Unresolved);
    }

}
