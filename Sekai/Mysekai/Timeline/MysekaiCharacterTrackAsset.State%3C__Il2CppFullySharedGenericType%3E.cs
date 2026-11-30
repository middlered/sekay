// Sekai.Mysekai.Timeline.MysekaiCharacterTrackAsset.State<__Il2CppFullySharedGenericType>
namespace Sekai.Mysekai.Timeline;

class MysekaiCharacterTrackAsset.State<__Il2CppFullySharedGenericType>
{
    public State()
    {
        TailCall(System.Object..ctor);
    }

    public void BeforeProcessTrack()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B2;
        goto B3;

    B2:
        UnresolvedCall();

    B3:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void OnProcessClip(TClip clip)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w26, #0
        UnresolvedCall();
        if ((w26 & (1UL << 31)) != 0) goto B2;
        goto B3;

    B2:
        UnresolvedCall();

    B3:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public TClip get_Clip()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public bool get_IsProcessClip()
    {
        UnresolvedCall();
        return Result();
    }

    private void set_Clip(TClip value)
    {
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void set_IsProcessClip(bool value)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
