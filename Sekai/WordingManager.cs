// Sekai.WordingManager
namespace Sekai;

class WordingManager
{
    static WordingManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public static void AddMasterWording()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B29;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B29;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetWordings(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x19 == 0) goto B30;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B9;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B9;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
        goto B34;

    B31:
        UnresolvedCall();
        goto B34;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B29;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void DisplayLog(bool separate)
    {
        return;
    }

    public static void ForceInit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B73;

    B4:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B73;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B8:
        if (x8 == 0) goto B69;
        if ((w8 & (1UL << 0)) == 0) goto B70;

    B10:
        if (w8 == 0) goto B71;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        goto B66;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B17:
        if (x19 == 0) goto B73;
        _ = UnityEngine.TextAsset.text;
        UnresolvedCall();
        CallConstructor<System.IO.StringReader>(/* … */);
        if (x19 == 0) goto B73;
        CallIndirect(x9);
        if ((w0 & (1UL << 31)) != 0) goto B66;
        goto B23;

    B21:

    B22:
        CP.LogUtility.LogError(/* … */);
        CallIndirect(x9);
        if ((w0 & (1UL << 31)) != 0) goto B66;

    B23:
        CallIndirect(x9);
        if (x0 == 0) goto B73;
        System.String.Split(/* … */);
        if (x0 == 0) goto B73;
        // cmp w8, #2
        if (ArmCondition.NE) goto B36;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B73;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B75;

    B30:
        if (w8 == 0) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B75;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B74;
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        goto B22;

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B73;
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B75;

    B39:
        if (w8 == 0) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B75;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B74;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();
        goto B21;

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        if (w8 == 0) goto B74;
        if (x0 == 0) goto B73;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B73;
        if (x0 == 0) goto B52;
        UnresolvedCall();
        if (x0 == 0) goto B75;

    B52:
        if (w8 == 0) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B75;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B74;
        UnresolvedCall();
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        goto B22;

    B58:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        if (w8 == 0) goto B74;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B74;
        if (x8 == 0) goto B73;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B73;
        System.String.Replace(/* … */);
        if (x20 == 0) goto B73;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallIndirect(x9);
        if ((w0 & (1UL << 31)) == 0) goto B23;

    B66:
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        return;

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B70:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string Get(string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static string GetFormat(string key, object[] args)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        TailCall(System.String.Format);
    }

    public static string[] GetKeyAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B6;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        goto B16;
        goto B10;
        goto B10;
        goto B10;

    B10:
        // cmp w1, #1
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void Init()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B10;

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B3:
        if (w8 == 0) goto B8;
        TailCall(Sekai.WordingManager.ForceInit);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B10:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.ForceInit);
    }

    public static void SetDispKey(bool flag)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w9, w19
        if (ArmCondition.NE) goto B18;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w9, w19
        if (ArmCondition.EQ) goto B16;

    B18:
        if (w9 == 0) goto B10;
        if (w8 == 0) goto B20;

    B19:
        UnityEngine.Object.FindObjectsOfType<object>(/* … */);
        if (x0 != 0) goto B12;
        goto B17;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B20:
        UnresolvedCall();
        UnityEngine.Object.FindObjectsOfType<object>(/* … */);
        if (x0 == 0) goto B17;

    B12:
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B14:
        if (x0 == 0) goto B17;
        UI.CustomText.UpdateWordingText(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B14;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public static bool get_DispKeyFlag()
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

    public static List<string> get_ValueList()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
