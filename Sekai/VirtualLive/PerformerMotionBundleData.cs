// Sekai.VirtualLive.PerformerMotionBundleData
namespace Sekai.VirtualLive;

class PerformerMotionBundleData
{
    public PerformerMotionBundleData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public string get_AssetName()
    {
        return Result();
    }

    public bool get_IsUseMotionOut()
    {
        return Result();
    }

    public List<MotionBundleData> get_MotionBundleDatas()
    {
        return Result();
    }

    public void set_AssetName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_IsUseMotionOut(bool value)
    {
        return;
    }

    public void set_MotionBundleDatas(List<MotionBundleData> value)
    {
        TailCall(Unresolved);
    }

}
