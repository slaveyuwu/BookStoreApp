using BookStore.Data;
using BookStore.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace BookStore.Services
{
    public class PublisherService : IPublisherService
    {
        private readonly ApplicationDbContext _context;

        public PublisherService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<PublisherModel> GetAllPublishers() => _context.Publishers.Include(p => p.Books).ToList();

        public PublisherModel GetPublisherById(int id)
        {
            var publisher = _context.Publishers.Include(p => p.Books)
                                      .FirstOrDefault(p => p.Id == id);

            if (publisher == null) throw new KeyNotFoundException($"Publisher.{id} not found!");

            return publisher;
        }

        public void AddPublisher(PublisherModel publisher)
        {
            _context.Publishers.Add(publisher);
            _context.SaveChanges();
        }

        public void UpdatePublisher(PublisherModel publisher)
        {
            _context.Publishers.Update(publisher);
            _context.SaveChanges();
        }

        public void DeletePublisher(int id)
        {
            var publisher = _context.Publishers.Find(id);
            if (publisher != null)
            {
                _context.Publishers.Remove(publisher);
                _context.SaveChanges();
            }
        }
    }
}