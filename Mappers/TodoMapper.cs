using form_TP.Models;
using form_TP.ViewModels;

namespace form_TP.Mappers
{
    public class TodoMapper
    {
        public static Todo GetTodoFromTodoAddVM(TodoAddVM VM)
        {
            Todo todo = new Todo();

                todo.Libelle = VM.Libelle;
            todo.Description = VM.Description;
            todo.DateLimite = VM.DateLimite;
            todo.Statut = VM.Statut;
            return todo;


        }
    }
}
