using System.Data.Common;
using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

string? userChoice = "hi";

while (!(userChoice == "q"))
{
  Console.WriteLine("Enter your selection:");
  Console.WriteLine("1) Display all Blogs");
  Console.WriteLine("2) Add Blog");
  Console.WriteLine("3) Create Post");
  Console.WriteLine("4) Display Posts");
  Console.WriteLine("Enter q to quit.");
  userChoice = Console.ReadLine();

  try
  {
    userChoice = userChoice.ToLower();
  }
  catch (System.Exception)
  { }

  var db = new DataContext();

  if (userChoice == "1")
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
  else if (userChoice == "2")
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
}

logger.Info("Program ended");