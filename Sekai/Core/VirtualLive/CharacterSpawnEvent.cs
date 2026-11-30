// Sekai.Core.VirtualLive.CharacterSpawnEvent
namespace Sekai.Core.VirtualLive;

class CharacterSpawnEvent
{
    public CharacterSpawnEvent()
    {
        TailCall(System.Object..ctor);
    }

    public string get_EffectKey()
    {
        return Result();
    }

    public void set_EffectKey(string value)
    {
        TailCall(Unresolved);
    }

}
