[System.Serializable]
public class TargetData
{
    public Profile declaredProfile { get; }
    public Profile actualProfile { get; }

    public TargetData(Profile declaredProfile, Profile actualProfile)
    {
        this.declaredProfile = declaredProfile;
        this.actualProfile = actualProfile;
    }
}
