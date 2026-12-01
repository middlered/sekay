// Sekai.Mysekai.MysekaiPhenomenaSEManager
namespace Sekai.Mysekai;

class MysekaiPhenomenaSEManager
{
    public MysekaiPhenomenaSEManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    private string GetSiteSEName(int siteId, int phenomenaId)
    {
        // Generated implementations: 3, 104 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMysekaiSiteMysekaiPhenomenaSound(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B10;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B26;

    B12:
        if (w8 == 0) goto B22;
        if (x20 != 0) goto B26;
        goto B23;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B16:
        if (w8 == 0) goto B8;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if (x20 != 0) goto B26;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B28;
        return Result();

    B28:
        return Result();

    B29:
        UnresolvedCall();
    }

    public void PlaySitePhenomenaSE(int phenomenaId, int nextSiteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMysekaiPhenomena(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.MysekaiPhenomenaSEManager.GetSiteSEName(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w21 == 0) goto B16;
        if (x0 == 0) goto B23;
        TailCall(Sekai.SoundManager.StopSE);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B9:
        if (w8 == 0) goto B21;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        SoundManager.StopSE(/* … */);
        return;

    B16:
        if (x0 == 0) goto B23;
        SoundManager.StopSE(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        SoundManager.PlaySE(/* … */);
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B23:
        UnresolvedCall();
    }

    public void StopSitePhenomenaSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.StopSE);

    B4:
        UnresolvedCall();
    }

}
