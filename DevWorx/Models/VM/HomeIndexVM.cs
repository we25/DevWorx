namespace DevWorx.Models.VM
{
    public class HomeIndexVM
    {
        public List<Services> Services { get; set; } = new();
        public List<Packages> Packages { get; set; } = new();
    }
}
