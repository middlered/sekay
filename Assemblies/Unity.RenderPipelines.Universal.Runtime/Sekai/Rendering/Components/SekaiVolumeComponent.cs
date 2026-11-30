// Sekai.Rendering.Components.SekaiVolumeComponent
namespace Sekai.Rendering.Components;

class SekaiVolumeComponent
{
    public SekaiVolumeComponent()
    {
        TailCall(UnityEngine.Rendering.VolumeComponent..ctor);
    }

    public virtual bool IsActive()
    {
        return Result();
    }

}
