namespace TaskFlow.Domain.Enums;

/// <summary>
/// Estados posibles de una tarea, simulando un flujo real Kanban.
/// El orden es intencional: no se puede saltar de Todo a Done sin pasar por InProgress.
/// </summary>
public enum TaskStatusEnum
{
    Todo = 1,
    InProgress = 2,
    Review = 3,
    Done = 4,
    Cancelled = 5
}
