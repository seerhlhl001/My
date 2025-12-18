namespace Practice01.Models
{
    public class Shippers
    {
        public int ShipperID { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public virtual ICollection<Orders> Orders { get; set; } = [];        
    }
}
