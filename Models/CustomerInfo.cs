using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace CustomerRegistrationApi.Models
{
    [Table("CustomerInfo")]
    public class CustomerInfo
    {
        [Key]
        public int Id { get; set; }

        public string name { get; set; }
        public string address { get; set; }
        public string gender { get; set; }

        public long phone { get; set; }  

        public string email { get; set; }
    }
}
