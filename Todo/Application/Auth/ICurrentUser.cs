namespace Application.Auth
{
    public interface ICurrentUser
    {
        uint Id { get; }
        bool IsAuthorized { get; }
    }
}
