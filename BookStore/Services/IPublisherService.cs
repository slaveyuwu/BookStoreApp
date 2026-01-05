using BookStore.Models;
using System.Collections.Generic;

namespace BookStore.Services
{
    public interface IPublisherService
    {
        IEnumerable<PublisherModel> GetAllPublishers();
        PublisherModel GetPublisherById(int id);
        void AddPublisher(PublisherModel publisher);
        void UpdatePublisher(PublisherModel publisher);
        void DeletePublisher(int id);
    }
}