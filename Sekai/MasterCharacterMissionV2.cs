// Sekai.MasterCharacterMissionV2
namespace Sekai;

class MasterCharacterMissionV2
{
    public MasterCharacterMissionV2()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.String.Intern(/* … */);
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CharacterArchiveMissionUtility.IsExMissionByMissionType(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public CharacterMissionType get_CharacterMissionType()
    {
        return Result();
    }

    public bool get_IsExMission()
    {
        return Result();
    }

    private void set_CharacterMissionType(CharacterMissionType value)
    {
        return;
    }

    private void set_IsExMission(bool value)
    {
        return;
    }

}
