// Sekai.Mysekai.NPCAvatarVoiceUtility
namespace Sekai.Mysekai;

class NPCAvatarVoiceUtility
{
    static NPCAvatarVoiceUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public static void LoadTalkVoiceAssetBundle(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Mysekai.NPCAvatarVoiceUtility.LoadVoice);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.NPCAvatarVoiceUtility.LoadVoice);
    }

    private static void LoadVoice(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        SoundManager.LoadSoundBundle(/* … */);
        if (w9 == 0) goto B14;
        TailCall(Sekai.Mysekai.NPCAvatarVoiceUtility.OnLoadAssetBundle);

    B14:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.NPCAvatarVoiceUtility.OnLoadAssetBundle);

    B11:
        UnresolvedCall();
    }

    private static void OnLoadAssetBundle(bool result, string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B8;
        if (w8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B5:
        if (w8 == 0) goto B11;

    B6:
        if (x0 == 0) goto B12;

    B7:
        TailCall(Unresolved);

    B8:
        return;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        if (x0 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    public static void UnLoadVoices()
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B31;

    B29:
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B3:
        if (w8 == 0) goto B19;

    B4:
        if (x0 == 0) goto B20;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        SoundManager.UnloadSoundBundle(/* … */);
        goto B6;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B19:
        UnresolvedCall();
        if (x0 != 0) goto B5;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<string> get_LoadedVoiceAssetNames()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

}
