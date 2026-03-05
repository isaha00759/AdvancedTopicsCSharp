public class NewsArticle
{
    public string Title { get; set; }
    public string Category { get; set; }

    public NewsArticle(string title, string category)
    {
        this.Title = title;
        this.Category = category;
    }
}

public class NewsArticleCollection
{
    private List<NewsArticle> articles = new List<NewsArticle>();

    public event Action<NewsArticle> articleAddedHandler;

    public event Action<NewsArticle> articleRemovedHandler;

    public event Action<string> articleFilteredHandler;

    public void RegisterArticleFilteredHandler(Action<string> handler)
    {
        articleFilteredHandler += handler;
    }

    public void UnregisterArticleFilteredHandler(Action<string> handler)
    {
        articleFilteredHandler -= handler;
    }

    public void AddArticle(NewsArticle article)
    {
        articles.Add(article);
        articleAddedHandler?.Invoke(article);
        articleFilteredHandler?.Invoke(article.Category);
    }

    public void RemoveArticle(NewsArticle article)
    {
        articles.Remove(article);
        articleRemovedHandler?.Invoke(article);
        articleFilteredHandler?.Invoke(article.Category);
    }

    public List<NewsArticle> FilterArticles(string category)
    {
        var filtered = articles.Where(a => a.Category == category).ToList();

        articleFilteredHandler?.Invoke(category);

        return filtered;
    }
}

class Program2
{
    static void Main2(string[] args)
    {
        // Create a new NewsArticleCollection instance
        NewsArticleCollection newsArticles = new NewsArticleCollection();

        // Register an event handler for the articleFilteredHandler event
        newsArticles.RegisterArticleFilteredHandler(category =>
        {
            Console.WriteLine($"Articles filtered by category '{category}'");
        });

        // Register an event handler for the articleAddedHandler event
        newsArticles.articleAddedHandler += article =>
        {
            Console.WriteLine($"Article added: {article.Title} ({article.Category})");
        };

        // Register an event handler for the articleRemovedHandler event
        newsArticles.articleRemovedHandler += article =>
        {
            Console.WriteLine($"Article removed: {article.Title} ({article.Category})");
        };

        // Add some news articles
        NewsArticle article1 = new NewsArticle("New iPhone release", "Technology");
        NewsArticle article2 = new NewsArticle("Record profits for Apple", "Business");
        NewsArticle article3 = new NewsArticle("New study shows benefits of exercise", "Health");
        newsArticles.AddArticle(article1);
        newsArticles.AddArticle(article2);
        newsArticles.AddArticle(article3);

        // Filter the articles by category
        List<NewsArticle> filteredArticles = newsArticles.FilterArticles("Technology");

        // Remove an article
        newsArticles.RemoveArticle(article2);

        Console.ReadKey();
    }
}