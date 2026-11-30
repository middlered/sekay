// Sekai.ClientConfigMusicCacheNumModel
namespace Sekai;

class ClientConfigMusicCacheNumModel
{
    public ClientConfigMusicCacheNumModel()
    {
        CallConstructor<System.Object>(/* … */);
        ClientConfigMusicCacheNumModel.CreateMusicSaveNum(/* … */);
        UnresolvedCall();
        ClientConfigMusicCacheNumModel.CreateMusicCacheNumTexts(/* … */);
        TailCall(Unresolved);
    }

    private IReadOnlyDictionary<MusicCacheNumType, string> CreateMusicCacheNumTexts()
    {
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B39;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        UnresolvedCall();
        if (x22 == 0) goto B39;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B15:
        if (w8 == 0) goto B40;
        UnresolvedCall();
        CP.TextUtility.FormatText(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B39;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        UnresolvedCall();
        if (x22 == 0) goto B39;
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B26:
        if (w8 == 0) goto B40;
        UnresolvedCall();
        CP.TextUtility.FormatText(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B39;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        UnresolvedCall();
        if (x22 == 0) goto B39;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B41;

    B37:
        if (w8 == 0) goto B40;
        UnresolvedCall();
        CP.TextUtility.FormatText(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    private IReadOnlyDictionary<MusicCacheNumType, int> CreateMusicSaveNum()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = ClientConfig.MusicCacheNum.MusicCacheNum1;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = ClientConfig.MusicCacheNum.MusicCacheNum2;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = ClientConfig.MusicCacheNum.MusicCacheNum3;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public IReadOnlyDictionary<MusicCacheNumType, int> get_MusicCacheNum()
    {
        return Result();
    }

    public IReadOnlyDictionary<MusicCacheNumType, string> get_MusicCacheNumTexts()
    {
        return Result();
    }

}
