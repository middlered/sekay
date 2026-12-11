// Sekai.Core.Streaming.StreamingCharacterWindVolumeClip
namespace Sekai.Core.Streaming;

class StreamingCharacterWindVolumeClip
{
    public StreamingCharacterWindVolumeClip()
    {
        TailCall(Sekai.Core.Live.CharacterClip..ctor);
    }

    public StreamingCharacterWindVolumeParams get_Params()
    {
        return Result();
    }

    public StreamingSpringWindPreset get_Preset()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

}
