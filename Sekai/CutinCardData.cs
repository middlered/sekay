// Sekai.CutinCardData
namespace Sekai;

class CutinCardData
{
    public CutinCardData()
    {
        TailCall(System.Object..ctor);
    }

    public string get_AssetBundle()
    {
        return Result();
    }

    public string get_FileName()
    {
        return Result();
    }

    public int get_SkillLevel()
    {
        return Result();
    }

    public string get_VoiceAsset()
    {
        return Result();
    }

    public void set_AssetBundle(string value)
    {
        TailCall(Unresolved);
    }

    public void set_FileName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_SkillLevel(int value)
    {
        return;
    }

    public void set_VoiceAsset(string value)
    {
        TailCall(Unresolved);
    }

}
