using MovieApp.Models.Entities;

namespace MovieApp.Models.ViewModels
{
    public class NewsIndexViewModel
    {
        public NewsArticle FeaturedArticle { get; set; }
        public List<NewsArticle> Articles { get; set; }
        public List<string> Categories { get; set; }
        public string CurrentCategory { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }

    public class NewsDetailsViewModel
    {
        public NewsArticle Article { get; set; }
        public List<NewsArticle> RelatedArticles { get; set; }
    }
}