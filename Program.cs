using System.Data.Common;
using System.Reflection;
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
      Console.WriteLine(item.BlogId +") "+ item.Name);
      largestId = item.BlogId;
    }

    string? userTestBlogChoice =  Console.ReadLine();

    if (int.TryParse(userTestBlogChoice, out int userBlogChoice))
    {
      if(userBlogChoice > 0 && userBlogChoice <= largestId)
      {
        Console.WriteLine("Enter the Post title");
        string? userTypedTitle = Console.ReadLine();

        if(userTypedTitle != "")
        {
          Console.WriteLine("Enter Post Content");
          var post = new Post{Title = userTypedTitle, BlogId = userBlogChoice, Content = Console.ReadLine()};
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
}

logger.Info("Program ended");