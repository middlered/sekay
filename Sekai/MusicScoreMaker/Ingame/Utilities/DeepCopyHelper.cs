// Sekai.MusicScoreMaker.Ingame.Utilities.DeepCopyHelper
namespace Sekai.MusicScoreMaker.Ingame.Utilities;

class DeepCopyHelper
{
    static DeepCopyHelper()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Newtonsoft.Json.JsonSerializerSettings>(/* … */);
        if (x19 == 0) goto B4;
        Newtonsoft.Json.JsonSerializerSettings.set_PreserveReferencesHandling(/* … */);
        Newtonsoft.Json.JsonSerializerSettings.set_TypeNameHandling(/* … */);
        Newtonsoft.Json.JsonSerializerSettings.set_ReferenceLoopHandling(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public static T DeepCopy<T>(T obj)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Newtonsoft.Json.JsonConvert.SerializeObject(/* … */);
        Newtonsoft.Json.JsonConvert.DeserializeObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        return Result();

    B9:
        UnresolvedCall();
    }

    public static T FromJson<T>(string json)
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
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Newtonsoft.Json.JsonConvert.DeserializeObject<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        return Result();

    B9:
        UnresolvedCall();
    }

    public static bool IsEqual<T>(T a, T b)
    {
        if (x25 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B3;
        UnresolvedCall();

    B3:
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Newtonsoft.Json.JsonConvert.SerializeObject(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        Newtonsoft.Json.JsonConvert.SerializeObject(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B29;
        if (x19 == 0) goto B36;
        System.String.Split(/* … */);
        if (x20 == 0) goto B36;
        System.String.Split(/* … */);
        if (x22 == 0) goto B36;
        // cmp w8, #1
        if (x0 == 0) goto B20;
        if (ArmCondition.LT) goto B21;
        goto B15;

    B14:
        // cmp x24, x8
        if (ArmCondition.GE) goto B21;

    B15:
        // cmp x24, x8
        if (ArmCondition.HS) goto B35;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B14;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.HS) goto B35;
        // cmp x24, x8
        if (ArmCondition.HS) goto B35;
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        goto B14;

    B20:
        if (ArmCondition.GE) goto B36;

    B21:
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B23:
        if (w8 == 0) goto B33;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);

    B29:
        System.String.op_Equality(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B37;
        return Result();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    public static string ToJsonString<T>(T obj)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Newtonsoft.Json.JsonConvert.SerializeObject(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        return Result();

    B9:
        UnresolvedCall();
    }

}
