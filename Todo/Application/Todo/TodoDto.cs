using System;

namespace Application.Todo
{
    public record TodoDto(uint todo_id, string name, string text, DateTime created_at);
}
