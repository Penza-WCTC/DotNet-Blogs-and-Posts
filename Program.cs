using System.Data.Common;
using System.Reflection;
using Microsoft.EntityFrameworkCore; // I used ChatGPT to figure out why my .include was not working by pasting error msg and it said to add this hope thats ok
using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

string? userMenuChoice = "hi";

while (!(userMenuChoice == "q"))
{
  Console.WriteLine("Enter your selection:");
  Console.WriteLine("1) Display all Blogs");
  Console.WriteLine("2) Add Blog");
  Console.WriteLine("3) Create Post");
  Console.WriteLine("4) Display Posts");
  Console.WriteLine("Enter q to quit.");
  userMenuChoice = Console.ReadLine();

  try
  {
    userMenuChoice = userMenuChoice.ToLower();
  }
  catch (System.Exception)
  { }

  var db = new DataContext();

  if (userMenuChoice == "1")
  {
    Console.Clear();
    // Display all Blogs from the database
    var query = db.Blogs.OrderBy(b => b.Name);

    Console.WriteLine(db.Blogs.Count() + " Blogs Returned");

    foreach (var item in query)
    {
      Console.WriteLine(item.Name);
    }
    Console.WriteLine("");
  }
  else if (userMenuChoice == "2")
  {
    Console.Clear();
    Console.Write("Enter a name for a new Blog: ");
    var name = Console.ReadLine();

    if (name != "")
    {
      var blog = new Blog { Name = name };

      db.AddBlog(blog);
      logger.Info("Blog added - {name}", name);
    }
    else
    {
      logger.Error("Blog name cannot be null");
    }

  }
  else if (userMenuChoice == "3")
  {
    Console.Clear();
    Console.WriteLine("Select the Blog you want to post to:");
    var query = db.Blogs.OrderBy(b => b.BlogId);

    int largestId = 0;

    foreach (var item in query)
    {
      Console.WriteLine(item.BlogId + ") " + item.Name);
      largestId = item.BlogId;
    }

    string? userTestBlogChoice = Console.ReadLine();

    if (int.TryParse(userTestBlogChoice, out int userBlogChoice))
    {
      if (userBlogChoice > 0 && userBlogChoice <= largestId)
      {
        Console.WriteLine("Enter the Post title");
        string? userTypedTitle = Console.ReadLine();

        if (userTypedTitle != "")
        {
          Console.WriteLine("Enter Post Content");
          var post = new Post { Title = userTypedTitle, BlogId = userBlogChoice, Content = Console.ReadLine() };
          db.Posts.Add(post);
          db.SaveChanges();
        }
        else
        {
          logger.Error("Post title cannot be null");
        }
      }
      else
      {
        logger.Error("There are no Blogs saved with that Id");
      }
    }
    else
    {
      logger.Error("Invalid Blog Id");
    }
  }
  else if (userMenuChoice == "4")
  {
    Console.Clear();
    Console.WriteLine("Select the Blog's Posts to display:");
    var query = db.Blogs.OrderBy(b => b.BlogId);

    int largestId = 0;

    Console.WriteLine("0) Posts from all Blogs");

    foreach (var item in query)
    {
      Console.WriteLine(item.BlogId + ") Posts from " + item.Name);
      largestId = item.BlogId;
    }

    string? userTestSecondMenuChoice = Console.ReadLine();

    if (int.TryParse(userTestSecondMenuChoice, out int userSecondMenuChoice))
    {
      if (userSecondMenuChoice == 0)
      {
        var blogs = db.Blogs.Where(b => b.Posts.Count() > 0).Include(b => b.Posts).OrderBy(b => b.BlogId).ToList();

        Console.WriteLine(db.Posts.Count() + " Post(s) Returned");

        foreach (var item in blogs)
        {
          Console.WriteLine("Blog: "+ item.Name);

          var posts = db.Posts.Where(p => p.BlogId == item.BlogId).OrderBy(p => p.PostId);

          foreach (var post in posts)
          {
            Console.WriteLine("");
            Console.WriteLine("Title: "+post.Title);
            Console.WriteLine("Content: "+post.Content);
          }

          Console.WriteLine("");
        }
      }
      else if (userSecondMenuChoice > 0 && userSecondMenuChoice <= largestId)
      {
        var blogs = db.Blogs.Where(b => b.Posts.Count() > 0 && b.BlogId == userSecondMenuChoice).Include(b => b.Posts).OrderBy(b => b.BlogId).ToList();

        foreach (var item in blogs)
        {
          Console.WriteLine("Blog: "+ item.Name);

          var posts = db.Posts.Where(p => p.BlogId == item.BlogId).OrderBy(p => p.PostId);

          foreach (var post in posts)
          {
            Console.WriteLine("");
            Console.WriteLine("Title: "+post.Title);
            Console.WriteLine("Content: "+post.Content);
          }

          Console.WriteLine("");
        }
      }
      else
      {
        logger.Error("There are no Options with that number");
      }
    }
    else
    {
      logger.Error("Invalid Blog Id");
    }
  }
}

logger.Info("Program ended");