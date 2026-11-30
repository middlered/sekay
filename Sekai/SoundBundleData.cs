// Sekai.SoundBundleData
namespace Sekai;

class SoundBundleData
{
    public SoundBundleData()
    {
        TailCall(System.Object..ctor);
    }

    public string get_AssetBundleFileName()
    {
        return Result();
    }

    public string get_CueSheetName()
    {
        return Result();
    }

    public SoundBundleData.FormatType get_Format()
    {
        return Result();
    }

    public int get_SpilitFileNum()
    {
        return Result();
    }

    public void set_AssetBundleFileName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_CueSheetName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_Format(SoundBundleData.FormatType value)
    {
        return;
    }

    public void set_SpilitFileNum(int value)
    {
        return;
    }

}
