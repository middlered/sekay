// Sekai.Mysekai.PathUtility
namespace Sekai.Mysekai;

class PathUtility
{
    public static string GetCombinePath(PathUtility.PathCombineType pathCombineType, string path1, string path2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B4;
        if (w21 != 0) goto B13;

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B12;
        if (w8 == 0) goto B11;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B11;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.PathUtility.GetSlashCombinePath);

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public static string GetCombinePath(PathUtility.PathCombineType pathCombineType, string path1, string path2, string path3)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #1
        if (ArmCondition.EQ) goto B4;
        if (w22 != 0) goto B14;

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        if (w8 == 0) goto B12;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B12;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B12;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.PathUtility.GetSlashCombinePath);

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public static string GetCombinePath(PathUtility.PathCombineType pathCombineType, string path1, string path2, string path3, string path4)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w23, #1
        if (ArmCondition.EQ) goto B4;
        if (w23 != 0) goto B15;

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (w8 == 0) goto B13;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B13;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.PathUtility.GetSlashCombinePath);

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public static string GetCombinePath(PathUtility.PathCombineType pathCombineType, string path1, string path2, string path3, string path4, string path5)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w24, #1
        if (ArmCondition.EQ) goto B4;
        if (w24 != 0) goto B16;

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B14;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B14;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B14;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B14;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B14;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.PathUtility.GetSlashCombinePath);

    B16:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public static string GetCombinePath(PathUtility.PathCombineType pathCombineType, string[] paths)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B4;
        if (w20 != 0) goto B8;

    B4:
        TailCall(Sekai.Mysekai.PathUtility.GetSlashCombinePath);

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Debug.LogError(/* … */);
        return Result();
    }

    public static string GetDirectoryName(PathUtility.PathCombineType pathCombineType, string path)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B20;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:

    B19:
        UnityEngine.Debug.LogError(/* … */);

    B8:
        return Result();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        System.IO.Path.GetDirectoryName(/* … */);
        // cmp w19, #1
        if (ArmCondition.EQ) goto B8;
        if (w19 != 0) goto B23;
        if (x0 == 0) goto B14;
        TailCall(System.String.Replace);

    B23:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B19;
        UnresolvedCall();
        goto B19;

    B14:
        UnresolvedCall();
    }

    private static string GetFileCombinePath(string[] paths)
    {
        TailCall(Sekai.Mysekai.PathUtility.GetSlashCombinePath);
    }

    private static string GetSlashCombinePath(string[] paths)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.IO.Path.Combine(/* … */);
        if (x0 == 0) goto B6;

    B3:
        TailCall(System.String.Replace);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.IO.Path.Combine(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static string NormalizePath(string path)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return Result();

    B4:
        if (x19 == 0) goto B9;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B9;

    B7:
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        System.String.Replace(/* … */);
        if (x0 != 0) goto B7;

    B9:
        UnresolvedCall();
    }

}
