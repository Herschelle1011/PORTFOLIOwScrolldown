namespace MyPortfolio.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string ProjectName { get; set; }
        public string Repository { get; set; }
        public string Link { get; set; }
        public string ImagePath { get; set; }

        public Project() { }
    }
}
