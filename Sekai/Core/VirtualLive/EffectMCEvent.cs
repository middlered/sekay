// Sekai.Core.VirtualLive.EffectMCEvent
namespace Sekai.Core.VirtualLive;

class EffectMCEvent
{
    public EffectMCEvent()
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
