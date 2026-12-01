// Sekai.Streaming.StreamingLiveData
namespace Sekai.Streaming;

class StreamingLiveData
{
    public StreamingLiveData()
    {
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public StreamingLiveData.AfterEventData get_AfterEvent()
    {
        return Result();
    }

    public StreamingLiveData.CharacterHairSpringBoneGravityData get_CharacterHairSpringBoneGravity()
    {
        return Result();
    }

    public StreamingLiveData.CharacterMonitorData get_CharacterMonitor()
    {
        return Result();
    }

    public StreamingLiveData.CharacterData[] get_Characters()
    {
        return Result();
    }

    public Vector3 get_CheerMessagePositionOffset()
    {
        return Result();
    }

    public float get_CheerMessageWorldPositionScale()
    {
        return Result();
    }

    public StreamingLiveData.PenlightColorMap[] get_ColorMaps()
    {
        return Result();
    }

    public bool get_EnableMoviePreloadInTimeline()
    {
        return Result();
    }

    public int get_FreeLiveSequenceNo()
    {
        return Result();
    }

    public StreamingLiveData.ImageSequenceData[] get_ImageSequences()
    {
        return Result();
    }

    public StreamingLiveData.McPenlightColorMap[] get_McPenlightColorMaps()
    {
        return Result();
    }

    public StreamingLiveData.MusicData[] get_Musics()
    {
        return Result();
    }

    public StreamingLiveData.PlayerAvatarData get_PlayerAvatar()
    {
        return Result();
    }

    public Vector3 get_PlayerCheerMessagePositionOffset()
    {
        return Result();
    }

    public StreamingLiveData.SeData[] get_Ses()
    {
        return Result();
    }

    public StreamingLiveData.StageDecorationData[] get_StageDecorations()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B6;
        if (x21 == 0) goto B7;

    B4:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B10;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        UnresolvedCall();
        CallConstructor<Streaming.StreamingLiveData.StageDecorationDataComparer>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B4;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B11;

    B10:
        UnresolvedCall();
    }

    public string get_StageName()
    {
        return Result();
    }

    public StreamingLiveData.TimelineData[] get_Timelines()
    {
        return Result();
    }

    public StreamingLiveData.VideoData[] get_Videos()
    {
        return Result();
    }

}
