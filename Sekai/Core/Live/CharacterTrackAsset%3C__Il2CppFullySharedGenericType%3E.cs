// Sekai.Core.Live.CharacterTrackAsset<__Il2CppFullySharedGenericType>
namespace Sekai.Core.Live;

class CharacterTrackAsset<__Il2CppFullySharedGenericType>
{
    public CharacterTrackAsset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Core.Live.CharacterTrackAsset.State<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);
    }

    protected CharacterModel GetCharacterModel(GameObject gameObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.HS) goto B8;

    B7:
        return Result();

    B8:
        // cmp x9, x8
        return Result();

    B9:
        UnresolvedCall();
    }

}
