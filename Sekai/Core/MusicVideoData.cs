// Sekai.Core.MusicVideoData
namespace Sekai.Core;

class MusicVideoData
{
    public MusicVideoData()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public CameraInfo get_CameraInfo()
    {
        return Result();
    }

    public CharacterInfo[] get_CharacterInfos()
    {
        return Result();
    }

    public CutinInfo get_CutinInfo()
    {
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public string get_Name()
    {
        return Result();
    }

    public PostEffectInfo get_PostEffectInfo()
    {
        return Result();
    }

    public StageInfo get_StageInfo()
    {
        return Result();
    }

    public void set_Name(string value)
    {
        TailCall(Unresolved);
    }

    public void set_StageInfo(StageInfo value)
    {
        TailCall(Unresolved);
    }

}
