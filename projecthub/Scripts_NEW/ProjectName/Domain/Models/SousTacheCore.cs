namespace GestCom.Core.ApiParamArticle.Domain.Models

{

    public class SocieteCore

    {

        [MaxLength(50)]

        public string id { get; set; }

        [MaxLength(255)]

        public string nom { get; set; }

        [MaxLength(500)]

        public string address { get; set; }

        [MaxLength(100)]

        public string planAbonnement { get; set; }

        public bool actif { get; set; }

    }

}

