// Sekai.PersistentDataUtility
namespace Sekai;

class PersistentDataUtility
{
    static PersistentDataUtility()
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
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.persistentDataPath;
        System.String.Format(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Application.persistentDataPath;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.FastAESCrypt>(/* … */);
        TailCall(Unresolved);
    }

    public PersistentDataUtility()
    {
        TailCall(System.Object..ctor);
    }

    private static void CheckAndCreateTempDirectory()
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

    private static void CheckDirectory(string path)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B5;

    B2:
        if (w8 == 0) goto B8;
        TailCall(UnityEngine.Debug.LogError);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B2;

    B5:
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        TailCall(System.IO.Directory.CreateDirectory);

    B8:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.LogError);
    }

    private static void CheckSpecifiedDirectory(string dirName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        System.IO.Path.Combine(/* … */);
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        goto B3;

    B8:
        if (w8 == 0) goto B11;
        if (w8 == 0) goto B12;

    B10:
        System.IO.Path.Combine(/* … */);
        TailCall(System.IO.Directory.CreateDirectory);

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B12:
        UnresolvedCall();
        goto B10;
    }

    public static void Delete<T>()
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
        PersistentDataUtility.CheckDirectory(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Type.GetTypeFromHandle(/* … */);
        PersistentDataUtility.GetFilePathName(/* … */);
        System.IO.File.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        CP.FileUtility.DeleteFile(/* … */);

    B8:
        return;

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
        TailCall(CP.LogUtility.LogException);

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

    public static void DeleteAllDataWithIgnore(List<Type> typeList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.IO.Directory.CreateDirectory(/* … */);

    B12:
        if (x21 == 0) goto B73;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if (x22 == 0) goto B71;
        CallIndirect(x9);
        _ = System.Text.Encoding.UTF8;
        CP.TextUtility.StringToByteArray(/* … */);
        CP.Base64Utility.UrlSafeEncode(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        System.String.Format(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();

    B29:
        CallIndirect(x9);
        _ = System.Text.Encoding.UTF8;
        CP.TextUtility.StringToByteArray(/* … */);
        CP.Base64Utility.UrlSafeEncode(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        System.String.Format(/* … */);
        CP.FileUtility.Copy(/* … */);
        goto B14;

    B32:

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B74;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        PersistentDataUtility.DeleteAllData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        System.IO.Directory.CreateDirectory(/* … */);

    B44:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        UnresolvedCall();

    B55:
        if (x21 == 0) goto B72;
        CallIndirect(x9);
        _ = System.Text.Encoding.UTF8;
        CP.TextUtility.StringToByteArray(/* … */);
        CP.Base64Utility.UrlSafeEncode(/* … */);
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        System.String.Format(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();

    B60:
        CallIndirect(x9);
        _ = System.Text.Encoding.UTF8;
        CP.TextUtility.StringToByteArray(/* … */);
        CP.Base64Utility.UrlSafeEncode(/* … */);
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        System.String.Format(/* … */);
        CP.FileUtility.Copy(/* … */);
        goto B45;

    B63:

    B64:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B75;
        // cmp w21, #7
        if (ArmCondition.EQ) goto B67;
        if (w21 != 0) goto B70;

    B67:
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        PersistentDataUtility.DeleteTemporary(/* … */);

    B70:
        return;

    B71:
        UnresolvedCall();
        goto B108;

    B72:
        UnresolvedCall();
        goto B108;

    B73:
        UnresolvedCall();
        goto B108;

    B74:
        UnresolvedCall();
        goto B108;

    B75:
        UnresolvedCall();
        goto B108;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;

    B81:
        goto B102;
        goto B93;
        goto B98;
        goto B93;
        goto B93;
        goto B98;
        goto B98;
        goto B93;
        goto B98;
        goto B93;
        goto B98;
        goto B93;

    B93:
        // cmp w23, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        goto B64;

    B96:
        UnresolvedCall();
        goto B102;
        goto B98;

    B98:
        // cmp w23, #1
        if (ArmCondition.NE) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        goto B33;

    B101:
        UnresolvedCall();

    B102:
        // cmp w23, #1
        if (ArmCondition.NE) goto B109;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B106;
        UnresolvedCall();

    B106:
        CP.LogUtility.LogException(/* … */);
        goto B70;

    B107:
        UnresolvedCall();
        UnresolvedCall();

    B108:
        UnresolvedCall();

    B109:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void DeleteFromCustomPath<T>(string path)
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
        PersistentDataUtility.CheckDirectory(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Type.GetTypeFromHandle(/* … */);
        PersistentDataUtility.GetFilePathNameCustom(/* … */);
        System.IO.File.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        CP.FileUtility.DeleteFile(/* … */);

    B8:
        return;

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
        TailCall(CP.LogUtility.LogException);

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void DeleteSpecifiedFile<T>(string dirName, string fileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        PersistentDataUtility.CheckSpecifiedDirectory(/* … */);
        PersistentDataUtility.GetFilePathName(/* … */);
        System.IO.File.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        CP.FileUtility.DeleteFile(/* … */);

    B6:
        return;
        goto B10;
        goto B10;
        goto B10;

    B10:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogException);

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void DeleteTemporary()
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
        return;
        goto B11;
        goto B11;

    B11:
        // cmp w1, #1
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogException);

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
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

    private static string GetFilePathName(string dirName, string fileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = System.Text.Encoding.UTF8;
        CP.TextUtility.StringToByteArray(/* … */);
        CP.Base64Utility.Encode(/* … */);
        if (w8 == 0) goto B5;
        if (w8 == 0) goto B6;

    B4:
        System.IO.Path.Combine(/* … */);
        TailCall(System.IO.Path.Combine);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B6:
        UnresolvedCall();
        goto B4;
    }

    private static string GetFilePathNameCustom(Type type, string pathName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        CallIndirect(x9);
        _ = System.Text.Encoding.UTF8;
        CP.TextUtility.StringToByteArray(/* … */);
        CP.Base64Utility.UrlSafeEncode(/* … */);
        TailCall(System.String.Format);

    B4:
        UnresolvedCall();
    }

    private static string GetTempFilePathName(Type type)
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
        PersistentDataUtility.CheckDirectory(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Type.GetTypeFromHandle(/* … */);
        PersistentDataUtility.GetFilePathName(/* … */);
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

    public static T LoadFromCustomPath<T>(string path)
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
        PersistentDataUtility.CheckDirectory(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Type.GetTypeFromHandle(/* … */);
        PersistentDataUtility.GetFilePathNameCustom(/* … */);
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

    public static T LoadSpecifiedFile<T>(string dirName, string fileName)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        PersistentDataUtility.CheckSpecifiedDirectory(/* … */);
        PersistentDataUtility.GetFilePathName(/* … */);
        System.IO.File.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        CP.FileUtility.ReadAllBytes(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B10;
        CP.FastAESCrypt.DecryptBytes(/* … */);
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B22;

    B10:
        UnresolvedCall();
        goto B26;
        goto B16;
        goto B16;
        goto B16;
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogException(/* … */);

    B21:
        UnresolvedCall();

    B22:
        // cmp x9, x8
        if (ArmCondition.NE) goto B24;
        return Result();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();
        goto B29;
        if (w1 == 0) goto B29;
        UnresolvedCall();

    B29:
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
        PersistentDataUtility.CheckDirectory(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Type.GetTypeFromHandle(/* … */);
        PersistentDataUtility.GetFilePathName(/* … */);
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

    public static bool SaveIntoNewDirectory<T>(T data, string dirName, string fileName)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        PersistentDataUtility.CheckSpecifiedDirectory(/* … */);
        PersistentDataUtility.GetFilePathName(/* … */);
        // cmp w23, #0
        UnresolvedCall();
        if ((w23 & (1UL << 31)) != 0) goto B7;
        goto B8;

    B7:
        UnresolvedCall();

    B8:
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        CP.FastAESCrypt.Encrypt(/* … */);
        CP.FileUtility.WriteAllBytes(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;

    B10:
        return Result();

    B11:
        UnresolvedCall();
        goto B24;
        goto B17;
        goto B17;
        goto B17;
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogException(/* … */);
        // cmp x9, x8
        if (ArmCondition.EQ) goto B10;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        goto B27;
        if (w1 == 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public static bool SaveToCustomPath<T>(T data, string path)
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
        PersistentDataUtility.CheckDirectory(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Type.GetTypeFromHandle(/* … */);
        PersistentDataUtility.GetFilePathNameCustom(/* … */);
        // cmp w25, #0
        UnresolvedCall();
        if ((w25 & (1UL << 31)) != 0) goto B9;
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
