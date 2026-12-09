namespace Domain
{
    public record User(uint user_id, string username, string password_hash, bool is_admin);
    public record Todo(uint todo_id, string name, string text, DateTime created_at, uint user_id);
}
