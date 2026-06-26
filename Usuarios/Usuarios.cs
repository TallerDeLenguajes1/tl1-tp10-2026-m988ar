namespace Usuarios
{
    public class Usuario
    {
        public int Id { set; get; }
        public string Name { set; get; }
        public string Username { set; get; }
        public string Email { set; get; }
        public Address Address { set; get; }
        public string Phone { set; get; }
        public string Website { set; get; }
        public  Company Company{set; get;}

    }
    public class Address
    {
        public string Street { set; get; }
        public string Suite { set; get; }
        public string City { set; get; }
        public string Zipcode { set; get; }
        public Geo Geo { get; set; }
    }
    public class Geo
    {
        public string Lat { set; get; }
        public string Lng { set; get; }
    }
    public class Company
    {
        public string Name { set; get; }
        public string CatchPhrase { set; get; }
        public string Bs { set; get; }
    }
}