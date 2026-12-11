// Sekai.Movie.MovieData
namespace Sekai.Movie;

class MovieData
{
    public MovieData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public List<string> get_FilePathDatas()
    {
        return Result();
    }

    public MovieMemoryBuffer get_MemoryBuffer()
    {
        return Result();
    }

    public void set_FilePathDatas(List<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_MemoryBuffer(MovieMemoryBuffer value)
    {
        TailCall(Unresolved);
    }

}
