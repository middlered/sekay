// Sekai.UserInformationModel
namespace Sekai;

class UserInformationModel
{
    public UserInformationModel()
    {
        TailCall(System.Object..ctor);
    }

    public void SetBoost(Boost boost)
    {
        TailCall(Unresolved);
    }

    public void SetChargedCurrency(ChargedCurrency chargedCurrency)
    {
        TailCall(Unresolved);
    }

    public void SetUserGamedata(UserGamedata userGamedata)
    {
        TailCall(Unresolved);
    }

    public void SetUserRegistration(UserRegistration userRegistration)
    {
        TailCall(Unresolved);
    }

    public long get_UserId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_UserName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Boost get_boost()
    {
        return Result();
    }

    public ChargedCurrency get_chargedCurrency()
    {
        return Result();
    }

    public UserGamedata get_userGamedata()
    {
        return Result();
    }

    public UserRegistration get_userRegistration()
    {
        return Result();
    }

    private void set_boost(Boost value)
    {
        TailCall(Unresolved);
    }

    private void set_chargedCurrency(ChargedCurrency value)
    {
        TailCall(Unresolved);
    }

    private void set_userGamedata(UserGamedata value)
    {
        TailCall(Unresolved);
    }

    private void set_userRegistration(UserRegistration value)
    {
        TailCall(Unresolved);
    }

}
