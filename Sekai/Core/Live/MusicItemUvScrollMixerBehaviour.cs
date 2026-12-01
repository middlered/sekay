// Sekai.Core.Live.MusicItemUvScrollMixerBehaviour
namespace Sekai.Core.Live;

class MusicItemUvScrollMixerBehaviour
{
    public MusicItemUvScrollMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void Initialize(MusicItemModel musicItemModel, TimelineClip[] clips)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (x20 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B10:
        return;
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B20;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        Timeline.Common.PlayableUtil.GetCurrentClipIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B26;
        if (x8 == 0) goto B21;
        // cmp w0, w9
        if (ArmCondition.HS) goto B22;
        if (x10 == 0) goto B21;
        if (x19 == 0) goto B21;
        goto B28;

    B26:
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B17:
        if (x19 == 0) goto B21;

    B18:

    B28:
        Core.MusicItemModel.SetUVScaleAndOffset(/* … */);

    B20:
        return;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B30:
        UnresolvedCall();
        if (x19 != 0) goto B18;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void SetUVScaleAndOffset(MusicItemUvScrollClip clip)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.MusicItemModel.SetUVScaleAndOffset);

    B3:
        UnresolvedCall();
    }

}
