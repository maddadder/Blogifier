using Blogifier.Core.Data;
using Blogifier.Core.Extensions;
using Blogifier.Shared;
using Blogifier.Shared.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Threading.Tasks;

namespace Blogifier.Core.Providers
{
	public interface IAuthorProvider
	{
		Task<List<Author>> GetAuthors();
		Task<Author> FindByEmail(string email);
		Task<bool> Verify(LoginModel model);
		Task<bool> Register(RegisterModel model);
		Task<bool> Add(Author author);
		Task<bool> Update(Author author);
		Task<bool> Change[REDACTED-kv_secret](RegisterModel model);
		Task<bool> Remove(int id);
		Task<string> ValidateCurrentToken(string token);
		Task<bool> IsEmailEnabled();
		
	}

	public class AuthorProvider : IAuthorProvider
	{
		private readonly AppDbContext _db;
		private static string _salt;

		public AuthorProvider(AppDbContext db, IConfiguration configuration)
		{
			_db = db;
			_salt = configuration.GetSection("Blogifier").GetValue<string>("Salt");
		}

		public async Task<List<Author>> GetAuthors()
		{
			return await _db.Authors.ToListAsync();
		}
		public async Task<bool> IsEmailEnabled()
		{
			var settings = await _db.MailSettings.AsNoTracking().FirstOrDefaultAsync();
			return settings != null && settings.Enabled;
		}

		public async Task<Author> FindByEmail(string email)
		{
			return await Task.FromResult(_db.Authors.Where(a => a.Email == email).FirstOrDefault());
		}

		public async Task<bool> Verify(LoginModel model)
		{
			Serilog.Log.Warning($"Verifying password for {model.Email}");

			Author existing = await Task.FromResult(_db.Authors.Where(a =>
				a.Email == model.Email).FirstOrDefault());

			if (existing == null)
			{
				Serilog.Log.Warning($"User with email {model.Email} not found");
				return false;
			}

			if(existing.[REDACTED-kv_secret] == model.[REDACTED-kv_secret].Hash(_salt))
			{
				var settings = await _db.MailSettings.AsNoTracking().FirstOrDefaultAsync();
				if(settings != null && settings.Enabled)
				{
					if(existing.Verified != null)
					{
						Serilog.Log.Warning($"Successful login and is verified for {model.Email}");
						return true;
					}
					else
					{
						return false;
					}
				}
				Serilog.Log.Warning($"Successful login for {model.Email}");
				return true;
			}
			else
			{
				Serilog.Log.Warning($"[REDACTED-kv_secret] does not match");
				return false;
			}
		}

		public async Task<bool> Register(RegisterModel model)
		{
			bool isAdmin = false;
			var author = await _db.Authors.Where(a => a.Email == model.Email).FirstOrDefaultAsync();
			if (author != null)
				return false;

			var blog = await _db.Blogs.Include(b => b.Authors).FirstOrDefaultAsync();
			if (blog == null)
			{
				isAdmin = true; // first blog record - set user as admin
				blog = new Blog
				{
					Title = "Blog Title",
					Description = "Short Blog Description",
					Theme = "Standard",
					ItemsPerPage = 10,
					DateCreated = DateTime.UtcNow
				};

				_db.Blogs.Add(blog);
				try
				{
					await _db.SaveChangesAsync();
				}
				catch (Exception ex)
				{
					Serilog.Log.Warning($"Error registering new blog: {ex.Message}");
					return false;
				}
			}

			blog = await _db.Blogs.Include(b => b.Authors).FirstOrDefaultAsync();
			if (blog == null)
				return false;

			author = new Author
			{
				DisplayName = model.Name,
				Email = model.Email,
				[REDACTED-kv_secret](_salt),
				VerificationToken = TokenHandling.GenerateToken(_salt, model.Email),
				IsAdmin = isAdmin,
				Avatar = string.Format(Constants.AvatarDataImage, model.Name.Substring(0, 1).ToUpper()),
				Bio = "The short author bio.",
				DateCreated = DateTime.UtcNow
			};

			blog.Authors.Add(author);

			return await _db.SaveChangesAsync() > 0;
		}

		public async Task<bool> Add(Author author)
		{
			var existing = await _db.Authors.Where(a => a.Email == author.Email).OrderBy(a => a.Id).FirstOrDefaultAsync();
			if (existing != null)
				return false;

			var blog = await _db.Blogs.Include(b => b.Authors).OrderBy(b => b.Id).FirstOrDefaultAsync();
			if (blog == null)
				return false;

            author.IsAdmin = false;
            author.[REDACTED-kv_secret](_salt);
            author.Avatar = string.Format(Constants.AvatarDataImage, author.DisplayName.Substring(0, 1).ToUpper());
            author.DateCreated = DateTime.UtcNow;

			blog.Authors.Add(author);

			return await _db.SaveChangesAsync() > 0;
		}

		public async Task<bool> Update(Author author)
		{
			// Check if the new email address is already associated with another author
			var emailExists = await _db.Authors
				.AnyAsync(a => a.Email == author.Email && a.Id != author.Id);

			if (emailExists)
			{
				return false;
			}

			var existing = await _db.Authors
				.Where(a => a.Id == author.Id) 
				.FirstOrDefaultAsync();

			if (existing == null)
				return false;

			if (existing.IsAdmin && !author.IsAdmin)
			{
				// Do not remove the last admin account
				if (await _db.Authors.CountAsync(a => a.IsAdmin) == 1)
					return false;
			}

			existing.Email = author.Email;
			existing.DisplayName = author.DisplayName;
			existing.Bio = author.Bio;
			existing.Avatar = author.Avatar;
			existing.IsAdmin = author.IsAdmin;

			return await _db.SaveChangesAsync() > 0;
		}

		public async Task<bool> Change[REDACTED-kv_secret](RegisterModel model)
		{
			var existing = await _db.Authors
				.Where(a => a.Email == model.Email)
				.FirstOrDefaultAsync();

			if (existing == null)
				return false;

			existing.[REDACTED-kv_secret](_salt);

			return await _db.SaveChangesAsync() > 0;
		}

		public async Task<bool> Remove(int id)
		{
			var existingAuthor = await _db.Authors.Where(a => a.Id == id).FirstOrDefaultAsync();
			if (existingAuthor == null)
				return false;

			_db.Authors.Remove(existingAuthor);
			await _db.SaveChangesAsync();
			return true;
		}

        public Task<string> ValidateCurrentToken(string token)
        {
            return TokenHandling.ValidateCurrentToken(_salt, token);
        }
    }
}
