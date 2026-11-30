// Sekai.SpineBuildData
namespace Sekai;

class SpineBuildData
{
    public SpineBuildData()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public string[] get_AdditionalMotions()
    {
        return Result();
    }

    public string get_SkeletonName()
    {
        return Result();
    }

    public string get_SkinName()
    {
        return Result();
    }

    public string[] get_Textures()
    {
        return Result();
    }

    public void set_AdditionalMotions(string[] value)
    {
        TailCall(Unresolved);
    }

    public void set_SkeletonName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_SkinName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_Textures(string[] value)
    {
        TailCall(Unresolved);
    }

}
