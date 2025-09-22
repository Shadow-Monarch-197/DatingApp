namespace DatingApp.Entities
{
    public class AppUser
    {
        //Access Modifier DataType  PropertyName {get; set;}
        //Id is primary key by convention
        // int is auto incremented by convention
        public int Id { get; set; }

        public required string UserName { get; set; }
    }
}
