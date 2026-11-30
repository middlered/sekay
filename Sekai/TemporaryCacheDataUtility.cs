// Sekai.TemporaryCacheDataUtility
namespace Sekai;

class TemporaryCacheDataUtility
{
    static TemporaryCacheDataUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.temporaryCachePath;
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.FastAESCrypt>(/* … */);
        TailCall(Unresolved);
    }

    public TemporaryCacheDataUtility()
    {
        TailCall(System.Object..ctor);
    }

    private static void CheckDirectory()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B8;
        TailCall(System.IO.Directory.CreateDirectory);

    B8:
        UnresolvedCall();
        TailCall(System.IO.Directory.CreateDirectory);
    }

    public static bool Delete<T>()
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B2:
        if (w8 != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        TemporaryCacheDataUtility.CheckDirectory(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Type.GetTypeFromHandle(/* … */);
        TemporaryCacheDataUtility.GetFilePathName(/* … */);
        System.IO.File.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        CP.FileUtility.DeleteFile(/* … */);

    B8:
        return Result();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        goto B3;
        goto B16;
        goto B16;
        goto B16;
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void DeleteAllData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CP.FileUtility.DeleteDirectoryAll(/* … */);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.IO.Directory.CreateDirectory(/* … */);

    B18:
        return;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        TailCall(CP.LogUtility.LogException);

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool Exists<T>()
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B8;

    B2:
        if (w8 != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        TemporaryCacheDataUtility.CheckDirectory(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Type.GetTypeFromHandle(/* … */);
        TemporaryCacheDataUtility.GetFilePathName(/* … */);
        System.IO.File.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        return Result();

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        goto B3;
        goto B14;
        goto B14;
        goto B14;
        goto B14;

    B14:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogException(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static string GetFileName(Type type)
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        _ = System.Text.Encoding.UTF8;
        CP.TextUtility.StringToByteArray(/* … */);
        TailCall(CP.Base64Utility.Encode);

    B2:
        UnresolvedCall();
    }

    private static string GetFilePathName(Type type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        CallIndirect(x9);
        _ = System.Text.Encoding.UTF8;
        CP.TextUtility.StringToByteArray(/* … */);
        CP.Base64Utility.UrlSafeEncode(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(System.String.Format);

    B6:
        UnresolvedCall();
    }

    public static T Load<T>()
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TemporaryCacheDataUtility.CheckDirectory(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Type.GetTypeFromHandle(/* … */);
        TemporaryCacheDataUtility.GetFilePathName(/* … */);
        System.IO.File.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        CP.FileUtility.ReadAllBytes(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B12;
        CP.FastAESCrypt.DecryptBytes(/* … */);
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B26;

    B12:
        UnresolvedCall();
        goto B30;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogException(/* … */);

    B25:
        UnresolvedCall();

    B26:
        // cmp x9, x8
        if (ArmCondition.NE) goto B28;
        return Result();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B33;
        if (w1 == 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    public static bool Save<T>(T data)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TemporaryCacheDataUtility.CheckDirectory(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Type.GetTypeFromHandle(/* … */);
        TemporaryCacheDataUtility.GetFilePathName(/* … */);
        // cmp w26, #0
        UnresolvedCall();
        if ((w26 & (1UL << 31)) != 0) goto B9;
        goto B10;

    B9:
        UnresolvedCall();

    B10:
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        CP.FastAESCrypt.Encrypt(/* … */);
        CP.FileUtility.WriteAllBytes(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B26;

    B12:
        return Result();

    B13:
        UnresolvedCall();
        goto B28;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogException(/* … */);
        // cmp x9, x8
        if (ArmCondition.EQ) goto B12;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();
        goto B31;
        if (w1 == 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

}
