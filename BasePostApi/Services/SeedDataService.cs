using BasePostApi.Data;
using BasePostApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BasePostApi.Services
{
    public class SeedDataService
    {
        public static void SeedData(IApplicationBuilder applicationBuilder)
        {
            using (var scope = applicationBuilder.ApplicationServices.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                
                if (!context.Authors.Any())
                {
                    var authors = new List<Author>
                    {
                        new Author
                        {
                            Name = "John Smith",
                            Email = "john.smith@example.com",
                            CreatedAt = DateTime.UtcNow.AddDays(-30)
                        },
                        new Author
                        {
                            Name = "Emma Johnson",
                            Email = "emma.johnson@example.com",
                            CreatedAt = DateTime.UtcNow.AddDays(-25)
                        },
                        new Author
                        {
                            Name = "Michael Brown",
                            Email = "michael.brown@example.com",
                            CreatedAt = DateTime.UtcNow.AddDays(-20)
                        },
                        new Author
                        {
                            Name = "Sarah Davis",
                            Email = "sarah.davis@example.com",
                            CreatedAt = DateTime.UtcNow.AddDays(-15)
                        },
                        new Author
                        {
                            Name = "Robert Wilson",
                            Email = "robert.wilson@example.com",
                            CreatedAt = DateTime.UtcNow.AddDays(-10)
                        }
                    };
                    
                    context.Authors.AddRange(authors);
                    context.SaveChanges();
                }
                
                if (!context.Posts.Any())
                {
                    var authors = context.Authors.ToList();
                    var posts = new List<Post>();
                    
                    for (int i = 1; i <= 20; i++)
                    {
                        posts.Add(new Post
                        {
                            Title = $"Post Title {i}",
                            Content = $"This is the content of post {i}. It contains interesting information about topic {i}.",
                            CreatedAt = DateTime.UtcNow.AddDays(-i),
                            AuthorId = authors[i % authors.Count].Id
                        });
                    }
                    
                    context.Posts.AddRange(posts);
                    context.SaveChanges();
                }
                
                if (!context.Comments.Any())
                {
                    var authors = context.Authors.ToList();
                    var posts = context.Posts.ToList();
                    var comments = new List<Comment>();
                    
                    // Add comments to posts
                    for (int i = 1; i <= 15; i++)
                    {
                        comments.Add(new Comment
                        {
                            Content = $"This is comment {i} for post {i}.",
                            CreatedAt = DateTime.UtcNow.AddHours(-i),
                            AuthorId = authors[i % authors.Count].Id,
                            PostId = posts[i - 1].Id,
                            ParentCommentId = null
                        });
                    }
                    
                    // Add some nested comments (comments on comments)
                    for (int i = 16; i <= 20; i++)
                    {
                        var parentCommentId = i - 15; // Reference earlier comments
                        if (parentCommentId > 0 && parentCommentId <= comments.Count)
                        {
                            comments.Add(new Comment
                            {
                                Content = $"This is a reply to comment {parentCommentId}.",
                                CreatedAt = DateTime.UtcNow.AddHours(-i),
                                AuthorId = authors[i % authors.Count].Id,
                                PostId = null, // This is a comment on a comment, not directly on a post
                                ParentCommentId = parentCommentId
                            });
                        }
                    }
                    
                    context.Comments.AddRange(comments);
                    context.SaveChanges();
                }
            }
        }
    }
}