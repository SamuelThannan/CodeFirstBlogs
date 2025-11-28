using CodeFirstBlogs.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeFirstBlogs
{
    public class BlogService
    {
        private readonly AppDbContext db;

        public void CreateAuthor(string name)
        {
            
            var author = new Author
            {
                Name = name
            };

            db.Authors.Add(author);
            db.SaveChanges();
        }

        public void CreateBlog(int authorId, string title)
        {
            

            var author = db.Authors.FirstOrDefault(a => a.Id == authorId);
            if (author == null)
            {
                Console.WriteLine("Author hittades inte.");
                return;
            }

            var blog = new Blog
            {
                Title = title,
                AuthorId = authorId
            };

            db.Blogs.Add(blog);
            db.SaveChanges();
        }

        public void CreateComment(int blogId, string text)
        {
            
            var blog = db.Blogs.FirstOrDefault(b => b.Id == blogId);
            if (blog == null)
            {
                Console.WriteLine("Blog hittades inte.");
                return;
            }

            var comment = new Comment
            {
                Text = text,
                BlogId = blogId
            };

            db.Comments.Add(comment);
            db.SaveChanges();
        }

        public void GetAllAuthors()
        {
            
            var authors = db.Authors.ToList(); // LINQ

            foreach (var a in authors)
            {
                Console.WriteLine($"{a.Id}: {a.Name}");
            }
        }

        public void GetAuthorsWithBlogs()
        {
            
            var authors = db.Authors
                .Include(a => a.Blogs)
                .ToList();

            foreach (var a in authors)
            {
                Console.WriteLine($"Author: {a.Name}");

                foreach (var blog in a.Blogs)
                {
                    Console.WriteLine($"  Blog: {blog.Title}");
                }
            }
        }

        public void UpdateAuthorName(int authorId, string newName)
        {
            

            var author = db.Authors.FirstOrDefault(a => a.Id == authorId);
            if (author == null)
            {
                Console.WriteLine("Author hittades inte.");
                return;
            }

            author.Name = newName;
            db.SaveChanges();
        }

        public void DeleteComment(int commentId)
        {
            
            var comment = db.Comments.FirstOrDefault(c => c.Id == commentId);
            if (comment == null)
            {
                Console.WriteLine("Comment hittades inte.");
                return;
            }

            db.Comments.Remove(comment);
            db.SaveChanges();
        }



    }
}
