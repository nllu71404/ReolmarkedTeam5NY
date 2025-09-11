using Reolmarked.Domain.Entities;
using Reolmarked.Domain.Enumerations;

namespace Reolmarked.Application.Interfaces

{
    public interface IFileRackRepository
    {
        IEnumerable<Rack> GetAll();
        Rack GetRack(Rack rack);
        void AddRack(Rack rack);
        void UpdateRack(Rack rack);
        void DeleteRack(Rack rack);

        void SaveAll(IEnumerable<Rack> racks);
    }
}
