// Sekai.Editor.Project3D.Importer.Character.CharacterModelV2.Utility.PathUtility
namespace Sekai.Editor.Project3D.Importer.Character.CharacterModelV2.Utility;

class PathUtility
{
    public static string ConvertToAssetPath(string fullPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        System.String.IndexOf(/* … */);
        // cmn w0, #1
        if (ArmCondition.NE) goto B10;
        System.String.IndexOf(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B6;

    B10:
        TailCall(System.String.Substring);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static string GetDirectory(Object obj, bool adjustToUnitySplitFormat = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w20 == 0) goto B10;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B13;
        TailCall(System.String.Replace);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B2;

    B8:
        if (w8 == 0) goto B11;
        System.IO.Path.GetDirectoryName(/* … */);
        if (w20 != 0) goto B3;

    B10:
        return Result();

    B11:
        UnresolvedCall();
        System.IO.Path.GetDirectoryName(/* … */);
        if (w20 != 0) goto B3;
        goto B10;

    B13:
        UnresolvedCall();
    }

    public static string GetPrefabPath(string fbxPath, string prefabName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B13;
        System.String.Split(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.LE) goto B14;

    B6:
        // cmp x21, w8, uxtw
        if (ArmCondition.HS) goto B12;
        System.String.Concat(/* … */);
        // cmp x21, w9, sxtw
        if (ArmCondition.LT) goto B6;
        TailCall(System.String.Concat);

    B14:
        System.String.Concat(/* … */);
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

    public static string GetTextureDirectory(string fbxPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (x19 == 0) goto B15;
        System.String.Split(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, #3
        if (ArmCondition.LT) goto B23;

    B18:
        // cmp x19, w8, uxtw
        if (ArmCondition.HS) goto B14;
        System.String.Concat(/* … */);
        // cmp x19, w9, sxtw
        if (ArmCondition.LT) goto B18;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(System.String.Concat);

    B23:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public static string ReplaceDelimiter(string targetPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B4;
        TailCall(System.String.Replace);

    B4:
        UnresolvedCall();
    }

    public static bool ValidateAssetPath(string assetPath, string validationStr)
    {
        if (x0 == 0) goto B2;
        TailCall(System.String.Contains);

    B2:
        UnresolvedCall();
    }

}
