using Entities;
using RepositoryContracts;

namespace CLI.UI;

public class CliApp
{
    private readonly IUserRepository userRepository;
    private readonly ICommentRepository commentRepository;
    private readonly IPostRepository postRepository;

    public CliApp(
        IUserRepository userRepository,
        ICommentRepository commentRepository,
        IPostRepository postRepository)
    {
        this.userRepository = userRepository;
        this.commentRepository = commentRepository;
        this.postRepository = postRepository;
    }

    public async Task StartAsync()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Create user");
            Console.WriteLine("2. Create post");
            Console.WriteLine("3. Add comment");
            Console.WriteLine("4. View posts");
            Console.WriteLine("5. View specific post");
            Console.WriteLine("0. Exit");

            Console.Write("Choose an option: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await CreateUserAsync();
                    break;

                case "2":
                    await CreatePostAsync();
                    break;

                case "3":
                    await CreateCommentAsync();
                    break;

                case "4":
                    ViewPosts();
                    break;

                case "5":
                    await ViewSinglePostAsync();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private async Task CreateUserAsync()
    {
        Console.Write("Username: ");
        string? username = Console.ReadLine();

        Console.Write("Password: ");
        string? password = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Username and password are required.");
            return;
        }

        bool usernameTaken =
            userRepository.GetMany()
                .Any(u => u.UserName == username);

        if (usernameTaken)
        {
            Console.WriteLine("Username is already taken.");
            return;
        }

        User user = new User
        {
            UserName = username,
            Password = password
        };

        User created = await userRepository.AddAsync(user);

        Console.WriteLine(
            $"User created successfully with ID {created.Id}");
    }

    private async Task CreatePostAsync()
    {
        Console.Write("Title: ");
        string? title = Console.ReadLine();

        Console.Write("Body: ");
        string? body = Console.ReadLine();

        Console.Write("User ID: ");
        string? userIdInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(title) ||
            string.IsNullOrWhiteSpace(body) ||
            !int.TryParse(userIdInput, out int userId))
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        bool userExists =
            userRepository.GetMany()
                .Any(u => u.Id == userId);

        if (!userExists)
        {
            Console.WriteLine("User does not exist.");
            return;
        }

        Post post = new Post
        {
            Title = title,
            Body = body,
            UserId = userId
        };

        Post created = await postRepository.AddAsync(post);

        Console.WriteLine(
            $"Post created successfully with ID {created.Id}");
    }

    private async Task CreateCommentAsync()
    {
        Console.Write("Comment body: ");
        string? body = Console.ReadLine();

        Console.Write("User ID: ");
        string? userIdInput = Console.ReadLine();

        Console.Write("Post ID: ");
        string? postIdInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(body) ||
            !int.TryParse(userIdInput, out int userId) ||
            !int.TryParse(postIdInput, out int postId))
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        bool userExists =
            userRepository.GetMany()
                .Any(u => u.Id == userId);

        bool postExists =
            postRepository.GetMany()
                .Any(p => p.Id == postId);

        if (!userExists || !postExists)
        {
            Console.WriteLine("User or post does not exist.");
            return;
        }

        Comment comment = new Comment
        {
            Body = body,
            UserId = userId,
            PostId = postId
        };

        Comment created =
            await commentRepository.AddAsync(comment);

        Console.WriteLine(
            $"Comment created with ID {created.Id}");
    }

    private void ViewPosts()
    {
        foreach (Post post in postRepository.GetMany())
        {
            Console.WriteLine(
                $"ID: {post.Id} | Title: {post.Title}");
        }
    }

    private async Task ViewSinglePostAsync()
    {
        Console.Write("Post ID: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        try
        {
            Post post = await postRepository.GetSingleAsync(id);

            Console.WriteLine();
            Console.WriteLine($"Title: {post.Title}");
            Console.WriteLine($"Body: {post.Body}");
            Console.WriteLine("Comments:");

            List<Comment> comments =
                commentRepository.GetMany()
                    .Where(c => c.PostId == id)
                    .ToList();

            foreach (Comment comment in comments)
            {
                Console.WriteLine(
                    $"- {comment.Body} (User {comment.UserId})");
            }
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("Post not found.");
        }
    }
}