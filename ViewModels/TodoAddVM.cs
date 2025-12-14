using form_TP.Enums;
using System.ComponentModel.DataAnnotations;

namespace form_TP.ViewModels
{
    public class TodoAddVM
    {
        [Required(ErrorMessage ="la libelle est obligatoire")]
        public string Libelle { get; set; }
        public string Description { get; set; }
        public DateTime DateLimite { get; set; }
        public State Statut { get; set; }
    }
}
