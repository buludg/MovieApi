namespace MovieApi.Dto.Dtos.AdminCast
{
    public class CreateAdminCastDto
    {
        public string Title { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string ImageUrl { get; set; }
        public string? Overwill { get; set; }
        public string? Biography { get; set; }
    }
}
