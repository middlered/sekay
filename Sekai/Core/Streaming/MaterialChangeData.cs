// Sekai.Core.Streaming.MaterialChangeData
namespace Sekai.Core.Streaming;

class MaterialChangeData
{
    public MaterialChangeData()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public Material[] get_Materials()
    {
        return Result();
    }

}
