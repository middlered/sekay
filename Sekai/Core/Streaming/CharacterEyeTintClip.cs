// Sekai.Core.Streaming.CharacterEyeTintClip
namespace Sekai.Core.Streaming;

class CharacterEyeTintClip
{
    public CharacterEyeTintClip()
    {
        TailCall(Sekai.Core.Live.CharacterClip..ctor);
    }

    public Color get_TintColor()
    {
        return Result();
    }

}
