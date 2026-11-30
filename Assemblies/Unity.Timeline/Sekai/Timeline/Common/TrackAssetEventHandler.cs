// Sekai.Timeline.Common.TrackAssetEventHandler
namespace Sekai.Timeline.Common;

class TrackAssetEventHandler
{
    public TrackAssetEventHandler()
    {
        TailCall(System.Object..ctor);
    }

    public static void OnChangeTrack(TrackAsset track)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (x8 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        return;
    }

    public static void OnCreateTrack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        return;
    }

    public static void OnDestroyClip(PlayableAsset clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        return;
    }

}
