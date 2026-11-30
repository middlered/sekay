// Sekai.SoundBundleBuildData
namespace Sekai;

class SoundBundleBuildData
{
    public SoundBundleBuildData()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public SoundBundleData[] get_AcbFiles()
    {
        return Result();
    }

    public string get_AcfFile()
    {
        return Result();
    }

    public void set_AcbFiles(SoundBundleData[] value)
    {
        TailCall(Unresolved);
    }

    public void set_AcfFile(string value)
    {
        TailCall(Unresolved);
    }

}
