// Sekai.PlayerPrefsUtility
namespace Sekai;

class PlayerPrefsUtility
{
    private static T Deserialize<T>(string str)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Runtime.Serialization.Formatters.Binary.BinaryFormatter>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Convert.FromBase64String(/* … */);
        UnresolvedCall();
        CallConstructor<System.IO.MemoryStream>(/* … */);
        if (x24 == 0) goto B10;
        System.Runtime.Serialization.Formatters.Binary.BinaryFormatter.Deserialize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public static Dictionary<Key, Value> LoadDict<Key, Value>(string key)
    {
        if (x8 == 0) goto B3;
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 == 0) goto B4;

    B7:
        UnityEngine.PlayerPrefs.GetString(/* … */);
        PlayerPrefsUtility.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B3:
        UnresolvedCall();
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 != 0) goto B7;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public static List<T> LoadList<T>(string key)
    {
        if (x8 == 0) goto B3;
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 == 0) goto B4;

    B7:
        UnityEngine.PlayerPrefs.GetString(/* … */);
        PlayerPrefsUtility.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B3:
        UnresolvedCall();
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 != 0) goto B7;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public static void SaveDict<Key, Value>(string key, Dictionary<Key, Value> value)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        PlayerPrefsUtility.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(UnityEngine.PlayerPrefs.SetString);
    }

    public static void SaveList<T>(string key, List<T> value)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        PlayerPrefsUtility.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(UnityEngine.PlayerPrefs.SetString);
    }

    private static string Serialize<T>(T obj)
    {
        if (x8 != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Runtime.Serialization.Formatters.Binary.BinaryFormatter>(/* … */);
        UnresolvedCall();
        CallConstructor<System.IO.MemoryStream>(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B9;
        System.Runtime.Serialization.Formatters.Binary.BinaryFormatter.Serialize(/* … */);
        if (x21 == 0) goto B9;
        CallIndirect(x9);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        System.Convert.ToBase64String(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

}
