using System.Threading.Tasks;

namespace RoomBuddy.Services
{
    public interface IMatchService
    {
        Task<int> ComputeCompatibilityAsync(string seekerId, int listingId);
    }
}


