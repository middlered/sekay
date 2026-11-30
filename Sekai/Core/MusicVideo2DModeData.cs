// Sekai.Core.MusicVideo2DModeData
namespace Sekai.Core;

class MusicVideo2DModeData
{
    public MusicVideo2DModeData()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public int get_Id()
    {
        return Result();
    }

    public List<BundleTimeLineMovieData> get_MovieDatas()
    {
        return Result();
    }

    public string get_Name()
    {
        return Result();
    }

    public void set_Id(int value)
    {
        return;
    }

    public void set_MovieDatas(List<BundleTimeLineMovieData> value)
    {
        TailCall(Unresolved);
    }

    public void set_Name(string value)
    {
        TailCall(Unresolved);
    }

}
