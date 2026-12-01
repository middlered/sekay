// Sekai.PersistentDataUtility
namespace Sekai;

class PersistentDataUtility
{
    static PersistentDataUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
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

    B7:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = UnityEngine.Application.persistentDataPath;
        System.String.Format(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Application.persistentDataPath;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.FastAESCrypt>(/* … */);
        UnresolvedCall();
        _ = System.Text.Encoding.UTF8;
        TailCall(Unresolved);
    }

    public PersistentDataUtility()
    {
        TailCall(System.Object..ctor);
    }

    private static string BuildFilePath(string fileName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (w8 == 0) goto B6;

    B3:
        TailCall(System.IO.Path.Combine);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        goto B3;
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
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();
        UnresolvedCall();

    B1:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B5;
        if (w8 == 0) goto B8;
        TailCall(UnityEngine.Debug.LogError);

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
        if ((w0 & (1UL << 0)) != 0) goto B111;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.IO.Directory.CreateDirectory(/* … */);

    B111:
        if (x19 == 0) goto B73;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B113;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B113:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B114;
        UnresolvedCall();

    B114:
        PersistentDataUtility.GetFilePathName(/* … */);
        PersistentDataUtility.GetTempFilePathName(/* … */);
        CP.FileUtility.Copy(/* … */);
        goto B14;

    B32:

    B115:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B74;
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
        if ((w0 & (1UL << 0)) != 0) goto B116;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        System.IO.Directory.CreateDirectory(/* … */);

    B116:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if ((w9 & (1UL << 0)) != 0) goto B117;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B117:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B118;
        UnresolvedCall();

    B118:
        PersistentDataUtility.GetTempFilePathName(/* … */);
        PersistentDataUtility.GetFilePathName(/* … */);
        CP.FileUtility.Copy(/* … */);
        goto B45;

    B63:

    B119:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B75;
        // cmp w20, #7
        if (ArmCondition.EQ) goto B67;
        if (w20 != 0) goto B122;

    B67:
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        PersistentDataUtility.DeleteTemporary(/* … */);

    B122:
        return;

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
        goto B125;
        goto B123;
        goto B124;
        goto B123;
        goto B123;
        goto B123;
        goto B124;
        goto B124;
        goto B124;
        goto B123;
        goto B124;

    B123:
        // cmp w21, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        goto B119;

    B96:
        UnresolvedCall();
        goto B125;

    B124:
        // cmp w21, #1
        if (ArmCondition.NE) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        goto B115;

    B101:
        UnresolvedCall();

    B125:
        // cmp w21, #1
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
        goto B122;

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

    public static void DeleteJson<T>(string fileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B5:
        if (w8 == 0) goto B18;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        PersistentDataUtility.CheckDirectory(/* … */);
        PersistentDataUtility.BuildFilePath(/* … */);
        System.IO.File.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        CP.FileUtility.DeleteFile(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B18:
        UnresolvedCall();
        goto B6;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(CP.LogUtility.LogException);

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UniTask<int> DeleteJsonAllAsync<T>(string pattern, CancellationToken ct)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void DeleteOldestJsonFiles<T>(string pattern, int keepCount)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B16;

    B3:
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B57;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B15:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B3;

    B16:
        if ((w20 & (1UL << 31)) != 0) goto B49;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        PersistentDataUtility.CheckDirectory(/* … */);
        System.IO.Directory.GetFiles(/* … */);
        if (x0 == 0) goto B64;
        // cmp w24, #0
        if (ArmCondition.LE) goto B48;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        if (x20 == 0) goto B66;

    B24:
        System.IO.File.GetLastWriteTime(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp x26, x8
        if (ArmCondition.HS) goto B63;
        UnresolvedCall();
        // cmp x26, x8
        if (ArmCondition.LT) goto B24;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x21 != 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();

    B44:
        System.Array.Sort<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B65;

    B46:
        // cmp x19, x8
        if (ArmCondition.HS) goto B62;
        CP.FileUtility.DeleteFile(/* … */);
        // cmp x24, x19
        if (ArmCondition.NE) goto B46;

    B48:
        return;

    B49:
        if (x8 == 0) goto B58;
        if ((w8 & (1UL << 0)) == 0) goto B59;

    B51:
        if (w8 == 0) goto B60;

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B53:
        UnresolvedCall();

    B54:
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:

    B57:
        TailCall(CP.LogUtility.LogError);

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B52;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B53;
        goto B54;

    B62:
        UnresolvedCall();
        goto B89;

    B63:
        UnresolvedCall();
        goto B89;

    B64:
        UnresolvedCall();
        goto B89;

    B65:
        UnresolvedCall();
        goto B89;

    B66:
        System.IO.File.GetLastWriteTime(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B89;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B90;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        CP.LogUtility.LogException(/* … */);
        goto B48;

    B88:
        UnresolvedCall();
        UnresolvedCall();

    B89:
        UnresolvedCall();

    B90:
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
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B6;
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
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        _ = System.Text.Encoding.UTF8;
        CP.TextUtility.StringToByteArray(/* … */);
        CP.Base64Utility.UrlSafeEncode(/* … */);
        TailCall(System.String.Format);

    B4:
        UnresolvedCall();
    }

    public static string[] GetJsonFileNames<T>(string pattern)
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
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B5:
        if (w8 == 0) goto B29;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B12:
        if (w8 == 0) goto B32;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B43;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        PersistentDataUtility.CheckDirectory(/* … */);
        System.IO.Directory.GetFiles(/* … */);
        if (x0 == 0) goto B46;
        if (x1 == 0) goto B34;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B44;
        if (x20 == 0) goto B47;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        System.IO.Path.GetFileName(/* … */);
        // cmp x25, x8
        if (ArmCondition.HS) goto B45;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B22;
        goto B44;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B29:
        UnresolvedCall();
        goto B6;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B33:
        UnresolvedCall();
        goto B43;

    B34:
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:

    B44:
        return Result();

    B45:
        UnresolvedCall();
        goto B65;

    B46:
        UnresolvedCall();
        goto B65;

    B47:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        System.IO.Path.GetFileName(/* … */);
        UnresolvedCall();
        goto B65;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        CP.LogUtility.LogException(/* … */);
        TailCall(Unresolved);

    B64:
        UnresolvedCall();
        UnresolvedCall();

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static string GetTempFilePathName(Type type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B6;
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

    public static string LoadJson<T>(string fileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B5:
        if (w8 == 0) goto B21;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        PersistentDataUtility.CheckDirectory(/* … */);
        PersistentDataUtility.BuildFilePath(/* … */);
        System.IO.File.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        System.IO.File.ReadAllBytes(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B22;
        CP.FastAESCrypt.DecryptBytes(/* … */);
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B21:
        UnresolvedCall();
        goto B6;

    B22:
        UnresolvedCall();
        goto B38;

    B23:
        UnresolvedCall();
        goto B38;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        CP.LogUtility.LogException(/* … */);

    B36:
        return Result();

    B37:
        UnresolvedCall();
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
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
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        PersistentDataUtility.CheckSpecifiedDirectory(/* … */);
        PersistentDataUtility.GetFilePathName(/* … */);
        // cmp w22, #0
        UnresolvedCall();
        if ((w22 & (1UL << 31)) != 0) goto B7;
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

    public static void SaveJson<T>(string json, string fileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B5:
        if (w8 == 0) goto B25;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B14:
        if (w8 == 0) goto B29;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B16:
        if (w8 == 0) goto B31;

    B17:
        TailCall(CP.LogUtility.LogError);

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        PersistentDataUtility.CheckDirectory(/* … */);
        PersistentDataUtility.BuildFilePath(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (x0 == 0) goto B33;
        CP.FastAESCrypt.Encrypt(/* … */);
        System.IO.File.WriteAllBytes(/* … */);
        return;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B31:
        UnresolvedCall();
        goto B17;

    B32:
        UnresolvedCall();
        goto B46;

    B33:
        UnresolvedCall();
        goto B46;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        TailCall(CP.LogUtility.LogException);

    B45:
        UnresolvedCall();
        UnresolvedCall();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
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

    // Generated implementations without a unique parent method: 3.
}
