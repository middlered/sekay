// Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository
namespace Sekai.MusicScoreMaker.Common;

class MusicScoreMakerRepository
{
    static MusicScoreMakerRepository()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.persistentDataPath;
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.IO.Path.Combine(/* … */);
        TailCall(Unresolved);
    }

    public MusicScoreMakerRepository()
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void Delete(string fileName)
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
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B5:
        if (w8 == 0) goto B15;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        if (w8 == 0) goto B16;
        TailCall(Sekai.PersistentDataUtility.DeleteJson<__Il2CppFullySharedGenericType>);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B15:
        UnresolvedCall();
        goto B6;

    B16:
        UnresolvedCall();
        TailCall(Sekai.PersistentDataUtility.DeleteJson<__Il2CppFullySharedGenericType>);
    }

    public static UniTask<int> DeleteAllAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 748 bytes, 27 blocks, 9 conditional branches.
        // Async call: Sekai.PersistentDataUtility.DeleteJsonAllAsync<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 840 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static string GenerateAutoSaveFileName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Now;
        System.DateTime.ToString(/* … */);
        System.String.Concat(/* … */);
        return Result();
    }

    public static ValueTuple<string, DateTime>[] GetFileInfos(string pattern = "*")
    {
        // Generated implementations: 1, 124 bytes total.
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

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B5:
        if (w8 == 0) goto B35;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B12:
        if (w8 == 0) goto B39;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B40;
        goto B55;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        PersistentDataUtility.GetJsonFileNames<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B58;
        if (x1 == 0) goto B41;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        if (x19 == 0) goto B59;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        // cmp x25, w8, uxtw
        if (ArmCondition.HS) goto B62;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        System.IO.Path.Combine(/* … */);
        System.IO.File.GetLastWriteTime(/* … */);
        // cmp x25, x8
        if (ArmCondition.HS) goto B66;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp x25, x8
        if (ArmCondition.HS) goto B57;
        UnresolvedCall();
        // cmp x25, w8, sxtw
        if (ArmCondition.LT) goto B22;

    B30:
        if (w8 == 0) goto B44;
        if (x20 != 0) goto B48;
        goto B45;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B55;

    B40:
        UnresolvedCall();
        goto B55;

    B41:
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B44:
        UnresolvedCall();
        if (x20 != 0) goto B48;

    B45:
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B48:
        System.Array.Sort<__Il2CppFullySharedGenericType>(/* … */);
        goto B56;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:

    B56:
        return Result();

    B57:
        UnresolvedCall();
        goto B96;

    B58:
        UnresolvedCall();
        goto B96;

    B59:
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        if (w8 != 0) goto B63;

    B62:
        UnresolvedCall();
        goto B96;

    B63:
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        System.IO.Path.Combine(/* … */);
        System.IO.File.GetLastWriteTime(/* … */);
        if (w8 != 0) goto B67;

    B66:
        UnresolvedCall();
        goto B96;

    B67:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B96;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;

    B89:
        // cmp w1, #1
        if (ArmCondition.NE) goto B98;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B95;
        UnresolvedCall();
        if (x19 == 0) goto B97;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B94;
        UnresolvedCall();

    B94:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B56;

    B95:
        UnresolvedCall();
        UnresolvedCall();

    B96:

    B97:
        UnresolvedCall();
        UnresolvedCall();

    B98:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MusicScoreMakerRepository LoadFromStorage(string fileName)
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
        goto B18;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        PersistentDataUtility.LoadJson<__Il2CppFullySharedGenericType>(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B18;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        MusicScoreMaker.Ingame.Utilities.DeepCopyHelper.FromJson<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B18;
        return Result();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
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
    }

    public static void SaveToStorage(MusicScoreMakerRepository data, string fileName)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B6:
        if (w8 == 0) goto B41;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        goto B20;

    B12:
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B14:
        if (w8 == 0) goto B37;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:

    B20:
        TailCall(CP.LogUtility.LogError);

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        MusicScoreMaker.Ingame.Utilities.DeepCopyHelper.ToJsonString<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        PersistentDataUtility.SaveJson<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B43;
        System.String.StartsWith(/* … */);
        if (w0 == 0) goto B34;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        TailCall(Sekai.PersistentDataUtility.DeleteOldestJsonFiles<__Il2CppFullySharedGenericType>);

    B34:
        return;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B43:
        UnresolvedCall();
    }

    public int get_BaseMusicDifficultyId()
    {
        return Result();
    }

    public string get_BaseMusicScoreId()
    {
        return Result();
    }

    public MusicScoreMakerData get_MusicScoreMakerData()
    {
        return Result();
    }

    public void set_BaseMusicDifficultyId(int value)
    {
        return;
    }

    public void set_BaseMusicScoreId(string value)
    {
        TailCall(Unresolved);
    }

    public void set_MusicScoreMakerData(MusicScoreMakerData value)
    {
        TailCall(Unresolved);
    }

}
