// Sekai.Streaming.MusicItemPropBoneDatas
namespace Sekai.Streaming;

class MusicItemPropBoneDatas
{
    public MusicItemPropBoneDatas()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public MusicItemPropBoneDatas Copy(BoneDataMusicItemPropOld[] src)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (x19 != 0) goto B6;
        goto B14;

    B5:
        if (x19 == 0) goto B14;

    B6:
        Streaming.MusicItemPropBoneDatas.set_Length(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        if (x20 == 0) goto B14;

    B9:
        // cmp x21, x8
        if (ArmCondition.HS) goto B15;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B14;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B9;

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public MusicItemPropBoneDatas Copy(MusicItemPropBoneData[] src)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        Streaming.MusicItemPropBoneDatas.set_Length(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B5:
        // cmp w21, w8
        if (ArmCondition.HS) goto B12;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B10:
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public MusicItemPropBoneDatas Copy(MusicItemPropBoneDatas src)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        Streaming.MusicItemPropBoneDatas.set_Length(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B5:
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public bool ReadValues(SerializableValueSet valueSet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        if (x20 != 0) goto B6;
        goto B24;

    B5:
        if (x20 == 0) goto B24;

    B6:
        Streaming.MusicItemPropBoneDatas.set_Length(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B8:
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        if (x25 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B24;
        CallIndirect(x9);
        if (w0 != 0) goto B20;
        goto B23;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        CallIndirect(x9);
        if (w0 == 0) goto B23;

    B20:
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;
        goto B23;

    B22:

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    public bool WriteValues(SerializableValueSet valueSet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Streaming.StreamingData.WriteArray<object>);
    }

    public int get_Length()
    {
        return Result();
    }

    public void set_Length(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (ArmCondition.LE) goto B11;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B12;
        UnresolvedCall();
        if (ArmCondition.NE) goto B14;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

}
