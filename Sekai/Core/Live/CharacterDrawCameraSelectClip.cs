// Sekai.Core.Live.CharacterDrawCameraSelectClip
namespace Sekai.Core.Live;

class CharacterDrawCameraSelectClip
{
    public CharacterDrawCameraSelectClip()
    {
        TailCall(Sekai.Core.Live.CharacterClip..ctor);
    }

    public DisplayCameraLayerKinds get_DisplayCameraLayerKind()
    {
        return Result();
    }

}
