using Microsoft.AspNetCore.Mvc;
using PracticeCode.Models;

namespace PracticeCode.Repository
{
    public class UserRepository
    {
        private readonly PracticeCodeDbContext _context;
        public UserRepository(PracticeCodeDbContext context)
        {
            _context = context;
        }

        public void Add(User user) { 
            _context.Users.Add(user);
            _context.SaveChanges();
        }
    }
}
