// Sekai.Core.Live.TextUpdateClip
namespace Sekai.Core.Live;

class TextUpdateClip
{
    public TextUpdateClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        TailCall(UnityEngine.Playables.ScriptPlayable<object>.op_Implicit);
    }

    public int get_CountLimitNum()
    {
        return Result();
    }

    public int get_CountStartNum()
    {
        return Result();
    }

    public int get_Digit()
    {
        return Result();
    }

    public int get_Duration()
    {
        return Result();
    }

    public bool get_IsLoop()
    {
        return Result();
    }

    public TextUpdateTrack get_ParentTrack()
    {
        return Result();
    }

    public string get_Text()
    {
        return Result();
    }

    public int get_TextOverwriteModeIndex()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public void set_CountLimitNum(int value)
    {
        return;
    }

    public void set_CountStartNum(int value)
    {
        return;
    }

    public void set_Digit(int value)
    {
        return;
    }

    public void set_Duration(int value)
    {
        return;
    }

    public void set_IsLoop(bool value)
    {
        return;
    }

    public void set_ParentTrack(TextUpdateTrack value)
    {
        TailCall(Unresolved);
    }

    public void set_Text(string value)
    {
        TailCall(Unresolved);
    }

    public void set_TextOverwriteModeIndex(int value)
    {
        return;
    }

}
